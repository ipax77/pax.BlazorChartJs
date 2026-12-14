import { expect, test } from "vitest";
import { decodeBinaryDatasetData } from "../binaryDatasets";
import type { BinaryDatasetPayloadMetadata } from "../types";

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

test("Float32XY uses consecutive X and Y values when both offsets are zero on an unaligned slice", () => {
    const bytes = new Uint8Array(18).subarray(1, 17);
    const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
    view.setFloat32(0, -1.25, true);
    view.setFloat32(4, 3.5, true);
    view.setFloat32(8, 0, true);
    view.setFloat32(12, -8.75, true);

    expect(decodeBinaryDatasetData(bytes, {
        datasetId: "points", format: "Float32XY", count: 2, xOffset: 0, yOffset: 0
    })).toStrictEqual([{ x: -1.25, y: 3.5 }, { x: 0, y: -8.75 }]);
});

test("Float64Y respects the view start and needs no padding after the final value", () => {
    const buffer = new ArrayBuffer(48);
    const view = new DataView(buffer);
    view.setFloat64(0, 999, true);
    view.setFloat64(8, 1.125, true);
    view.setFloat64(24, -2.25, true);

    const bytes = new Uint8Array(buffer, 8, 24);
    expect(decodeBinaryDatasetData(bytes, {
        datasetId: "samples", format: "Float64Y", count: 2, byteStride: 16
    })).toStrictEqual([1.125, -2.25]);
});

test("Int32Y reads signed little-endian values after a one-byte record header", () => {
    const bytes = new Uint8Array([99, 0xfe, 0xff, 0xff, 0xff, 88, 0, 1, 0, 0]);

    expect(decodeBinaryDatasetData(bytes, {
        datasetId: "samples", format: "Int32Y", count: 2, yOffset: 1, byteStride: 5
    })).toStrictEqual([-2, 256]);
});

test("a truncated view cannot read the last value from the rest of the backing buffer", () => {
    const bytes = new Uint8Array(64).subarray(0, 31);
    expect(() => decodeBinaryDatasetData(bytes, {
        datasetId: "truncated", format: "Float64XY", count: 2
    })).toThrow(/'truncated' is too small/);
});

const xy: BinaryDatasetPayloadMetadata = { datasetId: "points", format: "Float64XY", count: 1 };

test("an empty strided dataset does not require bytes for the first record", () => {
    expect(decodeBinaryDatasetData(new Uint8Array(0), {
        ...xy, count: 0, xOffset: 8, yOffset: 16, byteStride: 24
    })).toStrictEqual([]);
});

test.each([
    { layout: { count: -1 }, error: /non-negative integer/ },
    { layout: { count: 1.5 }, error: /non-negative integer/ },
    { layout: { byteStride: 15 }, error: /invalid offsets or byte stride/ },
    { layout: { xOffset: -1 }, error: /invalid offsets or byte stride/ },
    { layout: { yOffset: 0.5 }, error: /invalid offsets or byte stride/ },
    { layout: { xOffset: 9, yOffset: 0 }, error: /fit inside the byte stride/ }
])("rejects an invalid Float64XY layout $layout even with enough backing bytes", ({ layout, error }) => {
    expect(() => decodeBinaryDatasetData(new Uint8Array(64), { ...xy, ...layout })).toThrow(error);
});
