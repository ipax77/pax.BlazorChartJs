import type { Chart, LegendItem, Plugin } from "chart.js";
import { chartJsInterop } from "./chartInteropState";
import type { ChartInstance } from "./types";

function stringStyle(value: unknown) {
    return typeof value === "string" ? value : undefined;
}

// Only forward serializable fields. Canvas gradients, images and custom plugin
// properties can contain DOM objects and circular references.
export function projectItems(chart: ChartInstance | Chart) {
    const keys = new Map<string, number>();
    return (chart.legend?.legendItems ?? []).map(item => {
        const { datasetIndex, index, borderRadius } = item;
        const dataset = datasetIndex == null ? undefined : chart.data.datasets[datasetIndex];
        const datasetId = stringStyle((dataset as { id?: string } | undefined)?.id);
        const id = datasetId ?? datasetIndex ?? "";
        const target = JSON.stringify([id, index, datasetIndex == null && index == null ? item.text : null]);
        const occurrence = keys.get(target) ?? 0;
        keys.set(target, occurrence + 1);
        return {
            key: target + occurrence,
            datasetId, dataCount: Array.isArray(dataset?.data) ? dataset.data.length : undefined,
            text: String(item.text ?? ""),
            hasDatasetIndex: datasetIndex != null, datasetIndex: datasetIndex ?? 0,
            hasIndex: index != null, index: index ?? 0,
            hidden: !!item.hidden,
            fillStyle: stringStyle(item.fillStyle), strokeStyle: stringStyle(item.strokeStyle),
            fontColor: stringStyle(item.fontColor), pointStyle: stringStyle(item.pointStyle),
            borderRadius: borderRadius == null ? undefined : !!borderRadius,
            borderRadiusPixels: typeof borderRadius === "number" ? borderRadius : undefined,
            lineCap: item.lineCap, lineDash: item.lineDash, lineDashOffset: item.lineDashOffset ?? 0,
            lineJoin: item.lineJoin, lineWidth: item.lineWidth ?? 0, rotation: item.rotation,
            textAlign: item.textAlign
        };
    });
}

type Subscription = {
    id: string;
    generation: number;
    highlightFromChart: boolean;
    items: ReturnType<typeof projectItems>;
    snapshot: string;
    chartKey: string | null;
    legendKey: string | null;
};

const subscriptions = new WeakMap<ChartInstance | Chart, Subscription>();

async function publish(state: Subscription, includeItems: boolean) {
    const reference = chartJsInterop.dotnetRefs.get(state.id);
    if (!reference) {
        return;
    }
    await reference.invokeMethodAsync("ReceiveLegendAsync", state.generation,
        includeItems ? state.items : null, state.chartKey);
}

// Plugin hooks run synchronously. An in-flight notification can outlive the
// component, but failures for a still-mounted subscription must be visible.
function reportFailure(chart: Chart, state: Subscription, error: unknown) {
    if (subscriptions.get(chart) === state) {
        state.snapshot = "";
        console.error("Could not deliver the HTML legend update", error);
    }
}

function restoreHighlight(chart: ChartInstance | Chart, state: Subscription) {
    const position = state.items.findIndex(item => item.key === state.legendKey);
    const target = chart.legend?.legendItems?.[position];
    if (!target) {
        state.legendKey = null;
    }
    highlight(chart, target);
}

function syncItems(chart: ChartInstance | Chart, state: Subscription) {
    const items = projectItems(chart);
    const snapshot = JSON.stringify(items);
    state.items = items;
    if (state.legendKey) {
        // A focused dataset may move or gain points even when its label is unchanged.
        restoreHighlight(chart, state);
    }
    if (snapshot === state.snapshot) {
        return;
    }
    state.snapshot = snapshot;
    if (state.chartKey && !items.some(item => item.key === state.chartKey && !item.hidden)) {
        state.chartKey = null;
    }
    return publish(state, true);
}

export const htmlLegendPlugin: Plugin & Record<string, unknown> = {
    id: "paxHtmlLegend",
    afterUpdate(chart) {
        const state = subscriptions.get(chart);
        if (state) {
            void syncItems(chart, state)?.catch(error => reportFailure(chart, state, error));
        }
    },
    afterEvent(chart, args) {
        const state = subscriptions.get(chart);
        if (!state || args.replay) {
            return;
        }
        const leaving = args.event.type === "mouseout";
        if (leaving && state.legendKey) {
            // Chart.js throttles canvas events to the next animation frame. A
            // queued mouseout can arrive after the HTML button's mouseenter.
            restoreHighlight(chart, state);
            args.changed = true;
        }
        if (!state.highlightFromChart) {
            return;
        }
        const active = leaving ? undefined : chart.getActiveElements()[0];
        const key = active ? state.items.find(item => item.hasDatasetIndex
            ? item.datasetIndex === active.datasetIndex
            : item.hasIndex && item.index === active.index)?.key ?? null : null;
        if (state.chartKey !== key) {
            state.chartKey = key;
            void publish(state, false).catch(error => reportFailure(chart, state, error));
        }
    },
    afterDestroy(chart) {
        subscriptions.delete(chart);
    }
};

export async function watchLegend(chartId: string, generation: number, enabled: boolean, highlightFromChart = true) {
    const chart = chartJsInterop.charts.get(chartId);
    if (!chart) {
        return;
    }
    const previous = subscriptions.get(chart);
    if (!enabled) {
        subscriptions.delete(chart);
        if (previous?.legendKey) {
            chart.setActiveElements([]);
            chart.render();
        }
        return;
    }
    const state: Subscription = {
        id: chartId, generation, highlightFromChart, items: [], snapshot: "",
        chartKey: highlightFromChart ? previous?.chartKey ?? null : null,
        legendKey: previous?.legendKey ?? null
    };
    subscriptions.set(chart, state);
    await syncItems(chart, state);
}

function highlight(chart: ChartInstance | Chart, item?: LegendItem) {
    const elements = [];
    if (item?.datasetIndex != null && chart.isDatasetVisible(item.datasetIndex)) {
        const datasetIndex = item.datasetIndex;
        const points = chart.getDatasetMeta(datasetIndex).data;
        for (let index = 0; index < points.length; index++) {
            elements.push({ datasetIndex, index });
        }
    } else if (item?.datasetIndex == null && item?.index != null && chart.getDataVisibility(item.index)) {
        for (const meta of chart.getSortedVisibleDatasetMetas()) {
            if (meta.data[item.index]) {
                elements.push({ datasetIndex: meta.index, index: item.index });
            }
        }
    }
    chart.setActiveElements(elements);
}

export function legendInteraction(chartId: string, key: string, action: "click" | "hover" | "leave" | "highlight" | "clear") {
    const chart = chartJsInterop.charts.get(chartId);
    const state = chart && subscriptions.get(chart);
    const legend = chart?.legend;
    if (!chart || !state || !legend) {
        return;
    }
    const position = state.items.findIndex(item => item.key === key);
    const item = legend.legendItems?.[position];
    if (!item) {
        return;
    }

    // Use the processed Chart.js item and configured callback, including custom
    // multi-series pie handlers. An HTML interaction has no canvas coordinates.
    const options = legend.options;
    const event = { native: null, x: null, y: null };
    if (action === "click") {
        options.onClick?.call(legend, { ...event, type: "click" }, item, legend);
    } else if (action === "hover" || action === "highlight") {
        state.chartKey = null;
        state.legendKey = key;
        if (action === "hover") {
            options.onHover?.call(legend, { ...event, type: "mousemove" }, item, legend);
        }
        highlight(chart, item);
        chart.render();
    } else if (state.legendKey === key) {
        state.legendKey = null;
        if (action === "leave") {
            options.onLeave?.call(legend, { ...event, type: "mouseout" }, item, legend);
        }
        highlight(chart);
        chart.render();
    }
}
