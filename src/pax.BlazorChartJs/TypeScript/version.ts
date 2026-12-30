// Reimports must use the same URL to share the chart and .NET callback registries.
export const chartJsInteropVersion = new URL(import.meta.url).searchParams.get("v") || "0.9.4";
