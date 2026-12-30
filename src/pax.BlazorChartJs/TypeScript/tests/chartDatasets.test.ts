import { afterEach, expect, test, vi } from "vitest";
import {
    addChartDataset,
    applyDatasetChangesSmooth,
    setData,
    setDatasetBinaryData,
    setDatasetsBinaryData,
    updateDatasetsSmooth
} from "../chartDatasets";
import type { InteropChartDataset } from "../types";

function stubChart(datasets: InteropChartDataset[]) {
    const chart = {
        config: { type: "bar" },
        data: { datasets, labels: ["Jan"] },
        options: { responsive: true },
        update: vi.fn()
    };
    vi.stubGlobal("Chart", { getChart: () => chart });
    return chart;
}

afterEach(() => {
    vi.unstubAllGlobals();
});

test("setData accepts the original object payload and preserves omitted colors", async () => {
    const chart = stubChart([{ id: "sales", data: [1], backgroundColor: "red" }]);
    await setData("chart", ["Feb"], { sales: { data: [4] } });

    expect(chart.data.labels).toEqual(["Feb"]);
    expect(chart.data.datasets[0]).toEqual({ id: "sales", data: [4], backgroundColor: "red" });
    expect(chart.update).toHaveBeenCalledOnce();
});

test("setData leaves point values untouched when resolving color markers", async () => {
    const chart = stubChart([{ id: "sales" }]);
    const update = { data: [{ __chartJsFunction: "point" }], borderColor: ["red", "blue"] };
    await setData("chart", null, JSON.stringify({ sales: update }), null, true);

    expect(chart.data.datasets[0]).toEqual({ id: "sales", ...update });
    expect(chart.update).toHaveBeenCalledOnce();
});

test("a failed setData callback leaves labels and datasets unchanged", async () => {
    const chart = stubChart([{ id: "sales", data: [1] }]);
    const payload = JSON.stringify({ sales: { data: [4], backgroundColor: { __chartJsFunction: "missing" } } });
    await expect(setData("chart", ["Feb"], payload, null, true)).rejects.toThrow(/backgroundColor/);

    expect(chart.data.labels).toEqual(["Jan"]);
    expect(chart.data.datasets[0]?.data).toEqual([1]);
    expect(chart.update).not.toHaveBeenCalled();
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
    expect(chart.data.datasets[0]?.$context).toBe(context);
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

test("a rejected smooth batch preserves the entire live chart, including retained dataset properties", async () => {
    const values = [42];
    const sales = { id: "sales", data: values, borderWidth: 3, type: "line" };
    const cost = { id: "cost", data: [15] };
    const datasets = [sales, cost];
    const chart = stubChart(datasets);
    const { labels } = chart.data;
    const { options } = chart;
    const before = structuredClone(chart.data);

    // The replacement drops the line type, so the proposed chart cannot use its transition.
    await expect(applyDatasetChangesSmooth("chart", null, ["new", "sales"],
        [{ id: "new", data: [99] }], [{ id: "sales", data: [7] }], ["cost"], ["Feb"],
        { responsive: false, datasets: { line: { transitions: { trace: {} } } } }, "trace"))
        .rejects.toThrow(/'trace'.*not found in chart transitions/);

    expect(chart.data).toStrictEqual(before);
    expect(chart.data.datasets).toBe(datasets);
    expect(chart.data.datasets[0]).toBe(sales);
    expect(chart.data.datasets[1]).toBe(cost);
    expect(sales.data).toBe(values);
    expect(chart.data.labels).toBe(labels);
    expect(chart.options).toBe(options);
    expect(chart.options.responsive).toBe(true);
    expect(chart.update).not.toHaveBeenCalled();
});

test("a smooth type change can use the new type's transition and retain the dataset object", async () => {
    const sales = { id: "sales", data: [42] };
    const chart = stubChart([sales]);
    const replacement = { id: "sales", type: "line", data: [7] };
    const options = { datasets: { line: { transitions: { trace: {} } } } };

    await applyDatasetChangesSmooth("chart", null, ["sales"], [], [replacement], [], ["Feb"], options, "trace");

    expect(chart.data.datasets[0]).toBe(sales);
    expect(sales).toStrictEqual(replacement);
    expect(chart.data.labels).toStrictEqual(["Feb"]);
    expect(chart.options).toBe(options);
    expect(chart.update).toHaveBeenCalledExactlyOnceWith("trace");
});

test("a transition inherited from the prototype is not a configured update mode", async () => {
    const chart = stubChart([{ id: "sales" }]);
    const options = { transitions: Object.create({ inherited: {} }) };

    await expect(applyDatasetChangesSmooth("chart", null, ["sales"], [], [], [],
        null, options, "inherited")).rejects.toThrow(/'inherited'.*not found in chart transitions/);

    expect(chart.update).not.toHaveBeenCalled();
});

test("a single binary update uses compact records when the stride is omitted", () => {
    const chart = stubChart([{ id: "sales", data: [] }]);
    const bytes = new Uint8Array([7, 0, 0, 0, 9, 0, 0, 0]);

    setDatasetBinaryData("chart", "sales", bytes, 2, "Int32Y");

    expect(chart.data.datasets[0]?.data).toStrictEqual([7, 9]);
    expect(chart.update).toHaveBeenCalledExactlyOnceWith("none");
});

test("mismatched binary metadata and byte arrays are rejected before changing the first dataset", () => {
    const chart = stubChart([{ id: "sales", data: [42] }, { id: "cost", data: [15] }]);

    expect(() => setDatasetsBinaryData("chart", [
        { datasetId: "sales", format: "Int32Y", count: 1 },
        { datasetId: "cost", format: "Int32Y", count: 1 }
    ], "none", new Uint8Array(4))).toThrow(/metadata count does not match binary payload count/);

    expect(chart.data.datasets[0]?.data).toStrictEqual([42]);
    expect(chart.update).not.toHaveBeenCalled();
});

test.each([
    { datasetId: "cost", bytes: new Uint8Array(3), error: /'cost' is too small/ },
    { datasetId: "missing", bytes: new Uint8Array(4), error: /'missing' was not found/ }
])("a failed second binary payload for $datasetId leaves both datasets untouched", ({ datasetId, bytes, error }) => {
    const sales = [42];
    const cost = [15];
    const chart = stubChart([{ id: "sales", data: sales }, { id: "cost", data: cost }]);
    const before = structuredClone(chart.data);

    expect(() => setDatasetsBinaryData("chart", [
        { datasetId: "sales", format: "Int32Y", count: 1 },
        { datasetId, format: "Int32Y", count: 1 }
    ], "none", new Uint8Array([7, 0, 0, 0]), bytes)).toThrow(error);

    expect(chart.data).toStrictEqual(before);
    expect(chart.data.datasets[0]?.data).toBe(sales);
    expect(chart.data.datasets[1]?.data).toBe(cost);
    expect(chart.update).not.toHaveBeenCalled();
});
