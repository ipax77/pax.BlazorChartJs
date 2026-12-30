import Chart from "chart.js/auto";
import type { ChartItem, ChartType, LegendItem } from "chart.js";
import { afterEach, expect, test, vi } from "vitest";
import { chartJsInterop } from "../chartInteropState";
import { getLabels } from "../chartCommands";
import { htmlLegendPlugin, legendInteraction, watchLegend } from "../htmlLegend";
import type { ChartInstance } from "../types";

const id = "legend-test";
const notify = vi.fn(async (..._args: unknown[]) => {});

// Run real Chart.js controllers and legend hooks without drawing pixels in Node.
function createChart(type: "line" | "polarArea" | "pie" | "doughnut") {
    const canvas: ChartItem = {
        width: 400, height: 300, getContext: () => context
    } as unknown as HTMLCanvasElement;
    const context = new Proxy({ canvas, measureText: () => ({ width: 10 }) }, {
        get: (target, key) => Reflect.get(target, key) ?? (() => {})
    });
    const chart = new Chart<ChartType>(canvas, {
        type, options: { responsive: false, animation: false, plugins: { legend: { display: false } } },
        data: {
            labels: ["A", "B"],
            datasets: [
                { label: "first", data: [1, 2] },
                { label: "short", data: [3] },
                { label: "last", data: [4, 5] }
            ]
        },
        plugins: [htmlLegendPlugin]
    });
    chartJsInterop.charts.set(id, chart as unknown as ChartInstance);
    chartJsInterop.dotnetRefs.set(id, { invokeMethodAsync: notify });
    return chart;
}

afterEach(() => {
    chartJsInterop.charts.get(id)?.destroy();
    chartJsInterop.charts.delete(id);
    chartJsInterop.dotnetRefs.delete(id);
    notify.mockClear();
});

test.each(["pie", "doughnut", "polarArea"] as const)("%s targets a data index across visible rings", async type => {
    const chart = createChart(type);
    await watchLegend(id, 1, true);
    const item = getLabels(id)[1]!;
    expect(item).toMatchObject({ hasIndex: true, hasDatasetIndex: false, index: 1 });
    expect(item.datasetId).toBeUndefined();
    expect(item.dataCount).toBeUndefined();
    legendInteraction(id, item.key, "hover");
    expect(chart.getActiveElements().map(e => [e.datasetIndex, e.index])).toEqual([[0, 1], [2, 1]]);
    legendInteraction(id, item.key, "click");
    expect(chart.getDataVisibility(1)).toBe(false);
    expect(chart.getActiveElements()).toHaveLength(0);
    chart.setDatasetVisibility(2, false);
    chart.update();
    legendInteraction(id, item.key, "click");
    expect(chart.getActiveElements().map(e => [e.datasetIndex, e.index])).toEqual([[0, 1]]);
    legendInteraction(id, item.key, "leave");
    expect(chart.getActiveElements()).toHaveLength(0);
});

test("only subscribed charts publish, and unchanged items do not cross the bridge", async () => {
    const chart = createChart("line");
    chart.update();
    expect(notify).not.toHaveBeenCalled();
    await watchLegend(id, 5, true);
    expect(notify).toHaveBeenCalledExactlyOnceWith("ReceiveLegendAsync", 5, getLabels(id), null);
    chart.data.datasets[0]!.data[0] = 50;
    chart.update();
    expect(notify).toHaveBeenCalledOnce();
    chart.data.datasets[0]!.label = "renamed";
    chart.update();
    expect(notify).toHaveBeenCalledTimes(2);
    legendInteraction(id, getLabels(id)[0]!.key, "hover");
    await watchLegend(id, 6, false);
    expect(chart.getActiveElements()).toHaveLength(0);
    chart.data.datasets.pop();
    chart.update();
    expect(notify).toHaveBeenCalledTimes(2);
});

test("custom pie labels and handlers retain their original items and dataset targets", async () => {
    const chart = createChart("pie");
    const options = chart.options.plugins!.legend!;
    const custom: LegendItem = { text: "Group", datasetIndex: 2, index: 0 };
    const click = vi.fn();
    const hover = vi.fn();
    const leave = vi.fn();
    options.labels!.generateLabels = () => [custom];
    options.onClick = click;
    options.onHover = hover;
    options.onLeave = leave;
    chart.update();
    await watchLegend(id, 1, true);
    const item = getLabels(id)[0]!;
    legendInteraction(id, item.key, "hover");
    expect(chart.getActiveElements().map(e => e.datasetIndex)).toEqual([2, 2]);
    legendInteraction(id, item.key, "click");
    legendInteraction(id, item.key, "leave");
    expect(click).toHaveBeenCalledWith(expect.objectContaining({ type: "click" }), custom, chart.legend);
    expect(hover).toHaveBeenCalledOnce();
    expect(leave).toHaveBeenCalledOnce();
    expect(chart.isDatasetVisible(2)).toBe(true);
});

test("external highlight follows dataset IDs and count changes without invoking pointer handlers", async () => {
    const chart = createChart("line");
    const first = chart.data.datasets[0]!;
    Object.assign(first, { id: "first-id", label: "short" });
    const options = chart.options.plugins!.legend!;
    options.onHover = vi.fn();
    options.onLeave = vi.fn();
    await watchLegend(id, 1, true);
    const item = getLabels(id)[0]!;
    expect(item).toMatchObject({ datasetId: "first-id", dataCount: 2 });
    legendInteraction(id, item.key, "highlight");
    expect(chart.getActiveElements()).toHaveLength(2);
    first.data.push(6);
    chart.update();
    expect(notify).toHaveBeenCalledTimes(2);
    expect(getLabels(id)[0]!.dataCount).toBe(3);
    chart.data.datasets.reverse();
    chart.update();
    expect(chart.getActiveElements().map(e => e.datasetIndex)).toEqual([2, 2, 2]);
    legendInteraction(id, item.key, "clear");
    expect(chart.getActiveElements()).toHaveLength(0);
    expect(options.onHover).not.toHaveBeenCalled();
    expect(options.onLeave).not.toHaveBeenCalled();
});

test("disabling canvas notifications preserves item updates and legend hover on mouseout", async () => {
    const chart = createChart("line");
    await watchLegend(id, 1, true, false);
    const move = () => {
        chart.setActiveElements([{ datasetIndex: 1, index: 0 }]);
        chart.notifyPlugins("afterEvent", { event: { type: "mousemove", native: null, x: 0, y: 0 } });
    };
    move();
    expect(notify).toHaveBeenCalledOnce();
    legendInteraction(id, getLabels(id)[0]!.key, "hover");
    chart.setActiveElements([]);
    chart.notifyPlugins("afterEvent", { event: { type: "mouseout", native: null, x: null, y: null } });
    expect(chart.getActiveElements()).toHaveLength(2);
    chart.data.datasets[1]!.label = "renamed";
    chart.update();
    expect(notify).toHaveBeenCalledTimes(2);
    await watchLegend(id, 2, true, true);
    move();
    expect(notify).toHaveBeenLastCalledWith("ReceiveLegendAsync", 2, null, getLabels(id)[1]!.key);
});

test("a removed dataset cannot redirect stale interactions to its replacement", async () => {
    const chart = createChart("line");
    Object.assign(chart.data.datasets[0]!, { id: "original" });
    Object.assign(chart.data.datasets[1]!, { id: "replacement" });
    await watchLegend(id, 1, true);
    const key = getLabels(id)[0]!.key;
    chart.data.datasets.shift();
    chart.update();
    legendInteraction(id, key, "click");
    expect(chart.isDatasetVisible(0)).toBe(true);
});
