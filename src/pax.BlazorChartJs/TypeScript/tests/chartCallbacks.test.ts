import { expect, test } from "vitest";
import { resolveChartJsFunctions, reviveChartJsFunctions, validateChartJsFunctionName } from "../chartCallbacks";
import { chartJsInterop } from "../chartInteropState";
import { chartJsCallbacks } from "./fixtures/callbackModule";

test.each(["__proto__", "constructor", "prototype", "toString", "valueOf", "hasOwnProperty"])(
    "rejects the reserved callback name %s even though it is a valid identifier",
    name => {
        expect(() => validateChartJsFunctionName(name)).toThrow(`Reserved Chart.js callback name: ${name}`);
    }
);

test("inherited functions are not registered callbacks and the error identifies the array entry", () => {
    const callbacks = Object.create({ inherited: () => "unexpected" });
    const config = {
        data: { datasets: [{}, { borderColor: { __chartJsFunction: "inherited" } }] }
    };

    expect(() => reviveChartJsFunctions(config, callbacks, "$", null, null, null))
        .toThrow("Unknown Chart.js callback 'inherited' at $.data.datasets[1].borderColor");
});

test("an inherited marker does not turn an ordinary options object into a function", () => {
    const style = Object.create({ __chartJsFunction: "color" });
    style.borderWidth = 2;
    const config = { options: { style } };

    reviveChartJsFunctions(config, { color: () => "red" }, "$", null, null, null);

    expect(config.options.style).toBe(style);
});

test("a failed registry load can be retried and a successful registry is a stable snapshot", async () => {
    const chartJsCallbacksModuleLocation = "./tests/fixtures/callbackModule";
    const setup = { chartJsCallbacksModuleLocation };
    const marker = () => ({ options: { callback: { __chartJsFunction: "format" } } });
    const format = (value: number) => `$${value}`;

    try {
        chartJsCallbacks.format = "invalid";
        await expect(resolveChartJsFunctions(setup, marker(), true))
            .rejects.toThrow("Chart.js callback 'format' is not a function");

        chartJsCallbacks.format = format;
        const first = marker();
        await resolveChartJsFunctions(setup, first, true);
        expect(first.options.callback).toBe(format);

        chartJsCallbacks.format = () => "replacement";
        const second = marker();
        await resolveChartJsFunctions(setup, second, true);
        expect(second.options.callback).toBe(format);
    } finally {
        delete chartJsCallbacks.format;
        chartJsInterop.chartJsCallbackRegistryPromises.delete(chartJsCallbacksModuleLocation);
    }
});
