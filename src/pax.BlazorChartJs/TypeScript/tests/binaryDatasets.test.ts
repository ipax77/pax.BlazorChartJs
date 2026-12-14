import { expect, test } from "vitest";
import { decodeBinaryDatasetData } from "../binaryDatasets";

test("decodeBinaryDatasetData correctly decodes strided Float64XY records with explicit offsets", () => {
    const bytes = new Uint8Array(2 * 24);
    const view = new DataView(bytes.buffer);

    // Each record contains an unused double followed by the X and Y coordinates.
    view.setFloat64(0, 999, true);
    view.setFloat64(8, 1.5, true);
    view.setFloat64(16, -12.25, true);
    view.setFloat64(24, 888, true);
    view.setFloat64(32, 2.5, true);
    view.setFloat64(40, 42.75, true);

    const points = decodeBinaryDatasetData(bytes, {
        datasetId: "series-1",
        format: "Float64XY",
        count: 2,
        byteStride: 24,
        xOffset: 8,
        yOffset: 16
    });

    expect(points).toStrictEqual([
        { x: 1.5, y: -12.25 },
        { x: 2.5, y: 42.75 }
    ]);
});
