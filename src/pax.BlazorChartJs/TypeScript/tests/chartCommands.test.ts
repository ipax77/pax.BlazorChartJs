import { afterEach, expect, test, vi } from "vitest";
import { getChartImage, setDatasetPointsActive } from "../chartCommands";

afterEach(() => {
    vi.unstubAllGlobals();
});

test("activating a dataset without data clears the old selection without activating missing points", () => {
    const chart = {
        data: { datasets: [{ data: [1] }, { id: "pending" }] },
        getActiveElements: () => [{ datasetIndex: 0, index: 0 }],
        setActiveElements: vi.fn(),
        update: vi.fn()
    };
    vi.stubGlobal("Chart", { getChart: () => chart });

    setDatasetPointsActive("chart", 1);

    expect(chart.setActiveElements).toHaveBeenCalledExactlyOnceWith([]);
    expect(chart.update).toHaveBeenCalledOnce();
});

test("a failed custom-size export restores the canvas and animation before resizing back", () => {
    const canvas = { width: 800, height: 400, parentNode: {} };
    const animation = { duration: 500 };
    const options: { animation: typeof animation | false } = { animation };
    const error = new Error("Image encoding failed");
    const resize = vi.fn((width?: number, height?: number) => {
        if (width !== undefined && height !== undefined) {
            canvas.width = width;
            canvas.height = height;
        } else {
            expect(canvas).toMatchObject({ width: 800, height: 400 });
            expect(options.animation).toBe(animation);
        }
    });
    const chart = {
        data: {}, canvas, options, resize,
        toBase64Image() {
            expect(canvas).toMatchObject({ width: 320, height: 200 });
            expect(options.animation).toBe(false);
            throw error;
        }
    };
    vi.stubGlobal("Chart", { getChart: () => chart });

    expect(() => getChartImage("chart", "image/png", 1, 320, 200)).toThrow(error);
    expect(resize).toHaveBeenLastCalledWith();
});
