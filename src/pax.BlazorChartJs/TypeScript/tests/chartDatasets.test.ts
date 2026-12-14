import { afterEach, expect, test, vi } from "vitest";
import {
    addChartDataset,
    applyDatasetChangesSmooth,
    setDatasetsBinaryData,
    updateDatasetsSmooth
} from "../chartDatasets";
import type { InteropChartDataset } from "../types";

function stubChart(datasets: InteropChartDataset[]) {
    const chart = { config: { type: "bar" }, data: { datasets }, update: vi.fn() };
    vi.stubGlobal("Chart", { getChart: () => chart });
    return chart;
}

afterEach(() => {
    vi.unstubAllGlobals();
});

test("smooth updates retain the dataset reference and private state while removing omitted options", async () => {
    const dataset = { id: "sales", data: [1], borderWidth: 3, hidden: true };
    const context = {};
    Object.defineProperty(dataset, "$context", { value: context, enumerable: false });
    const chart = stubChart([dataset]);
    const replacement = { id: "sales", data: [2], hidden: false };

    await updateDatasetsSmooth("chart", null, JSON.stringify([replacement]), false);

    expect(chart.data.datasets[0]).toBe(dataset);
    expect(dataset).toStrictEqual(replacement);
    expect(chart.data.datasets[0].$context).toBe(context);
});

test("the legacy four-argument addChartDataset signature preserves the insertion anchor", async () => {
    const chart = stubChart([{ id: "first" }, { id: "last" }]);
    const middle = { id: "middle", data: [0] };

    await addChartDataset("chart", JSON.stringify(middle), false, "first");

    expect(chart.data.datasets).toStrictEqual([{ id: "first" }, middle, { id: "last" }]);
});

test("a newly added line dataset makes its own transition available on a bar chart", async () => {
    const chart = stubChart([{ id: "sales" }]);
    const line = { id: "trend", type: "line", data: [5] };
    const options = { datasets: { line: { transitions: { trace: {} } } } };

    await applyDatasetChangesSmooth("chart", null, ["sales", "trend"], [line], [], [],
        null, JSON.stringify(options), "trace");

    expect(chart.update).toHaveBeenCalledExactlyOnceWith("trace");
});

test("a removed dataset type cannot authorize a transition for the remaining datasets", async () => {
    const chart = stubChart([{ id: "sales" }, { id: "trend", type: "line" }]);
    const options = { datasets: { line: { transitions: { trace: {} } } } };

    await expect(applyDatasetChangesSmooth("chart", null, ["sales"], [], [], ["trend"],
        null, options, "trace")).rejects.toThrow(/'trace'.*not found in chart transitions/);

    expect(chart.update).not.toHaveBeenCalled();
});

test("a transition inherited from the prototype is not a configured update mode", async () => {
    const chart = stubChart([{ id: "sales" }]);
    const options = { transitions: Object.create({ inherited: {} }) };

    await expect(applyDatasetChangesSmooth("chart", null, ["sales"], [], [], [],
        null, options, "inherited")).rejects.toThrow(/'inherited'.*not found in chart transitions/);

    expect(chart.update).not.toHaveBeenCalled();
});

test("mismatched binary metadata and byte arrays are rejected before changing the first dataset", () => {
    const chart = stubChart([{ id: "sales", data: [42] }, { id: "cost", data: [15] }]);

    expect(() => setDatasetsBinaryData("chart", [
        { datasetId: "sales", format: "Int32Y", count: 1 },
        { datasetId: "cost", format: "Int32Y", count: 1 }
    ], "none", new Uint8Array(4))).toThrow(/metadata count does not match binary payload count/);

    expect(chart.data.datasets[0].data).toStrictEqual([42]);
    expect(chart.update).not.toHaveBeenCalled();
});
