// chartInteropState.ts
var ChartJsInteropState = class {
  constructor() {
    this.dotnetRefs = /* @__PURE__ */ new Map();
    this.charts = /* @__PURE__ */ new Map();
    this.chartInitPromises = /* @__PURE__ */ new Map();
    this.chartJsCallbackRegistryPromises = /* @__PURE__ */ new Map();
    this.appliedDefaultsKey = null;
  }
};
var chartJsInterop = new ChartJsInteropState();

// chartCallbacks.ts
var chartJsFunctionMarker = "__chartJsFunction";
var chartJsFunctionNamePattern = /^[A-Za-z_$][A-Za-z0-9_$]*$/;
var reservedChartJsFunctionNames = /* @__PURE__ */ new Set([
  "__proto__",
  "constructor",
  "prototype",
  "toString",
  "valueOf",
  "hasOwnProperty"
]);
function objectHasOwn(value, key) {
  const hasOwn = Object.hasOwn;
  return typeof hasOwn === "function" ? hasOwn(value, key) : Object.prototype.hasOwnProperty.call(value, key);
}
function describeChartJsFunctionName(name) {
  if (typeof name === "string") {
    return name;
  }
  if (name === null) {
    return "null";
  }
  return typeof name;
}
function validateChartJsFunctionName(name) {
  if (typeof name !== "string" || !chartJsFunctionNamePattern.test(name)) {
    throw new Error(`Invalid Chart.js callback name: ${describeChartJsFunctionName(name)}. Names must match ${chartJsFunctionNamePattern}.`);
  }
  if (reservedChartJsFunctionNames.has(name)) {
    throw new Error(`Reserved Chart.js callback name: ${name}`);
  }
}
function createChartJsCallbackRegistry(moduleLocation, callbacks) {
  if (callbacks == void 0 || typeof callbacks !== "object") {
    throw new Error(`Chart.js callback module '${moduleLocation}' must export a chartJsCallbacks object.`);
  }
  const registry = /* @__PURE__ */ Object.create(null);
  for (const callbackName of Object.keys(callbacks)) {
    validateChartJsFunctionName(callbackName);
    const callback = callbacks[callbackName];
    if (typeof callback !== "function") {
      throw new Error(`Chart.js callback '${callbackName}' is not a function.`);
    }
    registry[callbackName] = callback;
  }
  return Object.freeze(registry);
}
async function getChartJsCallbackRegistry(moduleLocation) {
  let registryPromise = chartJsInterop.chartJsCallbackRegistryPromises.get(moduleLocation);
  if (!registryPromise) {
    registryPromise = import(moduleLocation).then((module) => {
      const callbacks = module?.chartJsCallbacks;
      return createChartJsCallbackRegistry(moduleLocation, callbacks);
    }).catch((error) => {
      chartJsInterop.chartJsCallbackRegistryPromises.delete(moduleLocation);
      throw error;
    });
    chartJsInterop.chartJsCallbackRegistryPromises.set(moduleLocation, registryPromise);
  }
  return await registryPromise;
}
async function getChartJsCallbackRegistryIfConfigured(setupOptions) {
  const moduleLocation = setupOptions?.chartJsCallbacksModuleLocation;
  if (typeof moduleLocation !== "string" || moduleLocation.length === 0) {
    return void 0;
  }
  return await getChartJsCallbackRegistry(moduleLocation);
}
async function resolveChartJsFunctions(setupOptions, config, hasChartJsFunctions) {
  if (hasChartJsFunctions !== true) {
    return;
  }
  const callbacks = await getChartJsCallbackRegistryIfConfigured(setupOptions);
  reviveChartJsFunctions(config, callbacks, "$", null, null, null);
}
function shouldSkipChartJsFunctionValue(key, parentKey, grandparentKey) {
  return grandparentKey === "datasets" && key === "data" || parentKey === "data" && key === "labels";
}
function resolveChartJsFunction(reference, callbacks, path) {
  const callbackName = reference[chartJsFunctionMarker];
  if (typeof callbackName !== "string" || callbackName.length === 0) {
    throw new Error(`Invalid Chart.js callback marker at ${path}.`);
  }
  validateChartJsFunctionName(callbackName);
  if (!objectHasOwn(callbacks, callbackName)) {
    throw new Error(`Unknown Chart.js callback '${callbackName}' at ${path}.`);
  }
  const callback = callbacks[callbackName];
  if (typeof callback !== "function") {
    throw new Error(`Chart.js callback '${callbackName}' is not a function.`);
  }
  return callback;
}
function reviveChartJsFunctions(value, callbacks, path, key, parentKey, grandparentKey) {
  if (value == null || typeof value !== "object") {
    return value;
  }
  if (shouldSkipChartJsFunctionValue(key, parentKey, grandparentKey)) {
    return value;
  }
  if (Array.isArray(value)) {
    for (let i = 0; i < value.length; i++) {
      value[i] = reviveChartJsFunctions(value[i], callbacks, `${path}[${i}]`, String(i), key, parentKey);
    }
    return value;
  }
  if (isChartJsFunctionMarker(value, path)) {
    if (callbacks == void 0) {
      throw new Error(`Chart.js callback marker at ${path} requires ChartJsSetupOptions.ChartJsCallbacksModuleLocation.`);
    }
    return resolveChartJsFunction(value, callbacks, path);
  }
  for (const childKey of Object.keys(value)) {
    value[childKey] = reviveChartJsFunctions(value[childKey], callbacks, `${path}.${childKey}`, childKey, key, parentKey);
  }
  return value;
}
function isChartJsFunctionMarker(value, path) {
  if (value == null || typeof value !== "object" || Array.isArray(value) || !objectHasOwn(value, chartJsFunctionMarker)) {
    return false;
  }
  const keys = Object.keys(value);
  if (keys.length !== 1) {
    throw new Error(`Invalid Chart.js callback marker at ${path}: '${chartJsFunctionMarker}' marker must not contain other properties.`);
  }
  return true;
}

// version.ts
var chartJsInteropVersion = new URL(import.meta.url).searchParams.get("v") || "0.9.4";

// htmlLegend.ts
function stringStyle(value) {
  return typeof value === "string" ? value : void 0;
}
function projectItems(chart) {
  const keys = /* @__PURE__ */ new Map();
  return (chart.legend?.legendItems ?? []).map((item) => {
    const { datasetIndex, index, borderRadius } = item;
    const dataset = datasetIndex == null ? void 0 : chart.data.datasets[datasetIndex];
    const datasetId = stringStyle(dataset?.id);
    const id = datasetId ?? datasetIndex ?? "";
    const target = JSON.stringify([id, index, datasetIndex == null && index == null ? item.text : null]);
    const occurrence = keys.get(target) ?? 0;
    keys.set(target, occurrence + 1);
    return {
      key: target + occurrence,
      datasetId,
      dataCount: Array.isArray(dataset?.data) ? dataset.data.length : void 0,
      text: String(item.text ?? ""),
      hasDatasetIndex: datasetIndex != null,
      datasetIndex: datasetIndex ?? 0,
      hasIndex: index != null,
      index: index ?? 0,
      hidden: !!item.hidden,
      fillStyle: stringStyle(item.fillStyle),
      strokeStyle: stringStyle(item.strokeStyle),
      fontColor: stringStyle(item.fontColor),
      pointStyle: stringStyle(item.pointStyle),
      borderRadius: borderRadius == null ? void 0 : !!borderRadius,
      borderRadiusPixels: typeof borderRadius === "number" ? borderRadius : void 0,
      lineCap: item.lineCap,
      lineDash: item.lineDash,
      lineDashOffset: item.lineDashOffset ?? 0,
      lineJoin: item.lineJoin,
      lineWidth: item.lineWidth ?? 0,
      rotation: item.rotation,
      textAlign: item.textAlign
    };
  });
}
var subscriptions = /* @__PURE__ */ new WeakMap();
async function publish(state, includeItems) {
  const reference = chartJsInterop.dotnetRefs.get(state.id);
  if (!reference) {
    return;
  }
  await reference.invokeMethodAsync(
    "ReceiveLegendAsync",
    state.generation,
    includeItems ? state.items : null,
    state.chartKey
  );
}
function reportFailure(chart, state, error) {
  if (subscriptions.get(chart) === state) {
    state.snapshot = "";
    console.error("Could not deliver the HTML legend update", error);
  }
}
function restoreHighlight(chart, state) {
  const position = state.items.findIndex((item) => item.key === state.legendKey);
  const target = chart.legend?.legendItems?.[position];
  if (!target) {
    state.legendKey = null;
  }
  highlight(chart, target);
}
function syncItems(chart, state) {
  const items = projectItems(chart);
  const snapshot = JSON.stringify(items);
  state.items = items;
  if (state.legendKey) {
    restoreHighlight(chart, state);
  }
  if (snapshot === state.snapshot) {
    return;
  }
  state.snapshot = snapshot;
  if (state.chartKey && !items.some((item) => item.key === state.chartKey && !item.hidden)) {
    state.chartKey = null;
  }
  return publish(state, true);
}
var htmlLegendPlugin = {
  id: "paxHtmlLegend",
  afterUpdate(chart) {
    const state = subscriptions.get(chart);
    if (state) {
      void syncItems(chart, state)?.catch((error) => reportFailure(chart, state, error));
    }
  },
  afterEvent(chart, args) {
    const state = subscriptions.get(chart);
    if (!state || args.replay) {
      return;
    }
    const leaving = args.event.type === "mouseout";
    if (leaving && state.legendKey) {
      restoreHighlight(chart, state);
      args.changed = true;
    }
    if (!state.highlightFromChart) {
      return;
    }
    const active = leaving ? void 0 : chart.getActiveElements()[0];
    const key = active ? state.items.find((item) => item.hasDatasetIndex ? item.datasetIndex === active.datasetIndex : item.hasIndex && item.index === active.index)?.key ?? null : null;
    if (state.chartKey !== key) {
      state.chartKey = key;
      void publish(state, false).catch((error) => reportFailure(chart, state, error));
    }
  },
  afterDestroy(chart) {
    subscriptions.delete(chart);
  }
};
async function watchLegend(chartId, generation, enabled, highlightFromChart = true) {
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
  const state = {
    id: chartId,
    generation,
    highlightFromChart,
    items: [],
    snapshot: "",
    chartKey: highlightFromChart ? previous?.chartKey ?? null : null,
    legendKey: previous?.legendKey ?? null
  };
  subscriptions.set(chart, state);
  await syncItems(chart, state);
}
function highlight(chart, item) {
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
function legendInteraction(chartId, key, action) {
  const chart = chartJsInterop.charts.get(chartId);
  const state = chart && subscriptions.get(chart);
  const legend = chart?.legend;
  if (!chart || !state || !legend) {
    return;
  }
  const position = state.items.findIndex((item2) => item2.key === key);
  const item = legend.legendItems?.[position];
  if (!item) {
    return;
  }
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

// chartEvents.ts
async function triggerEvent(chartId, event, source, data) {
  const dotnetRef = chartJsInterop.dotnetRefs.get(chartId);
  if (dotnetRef) {
    await dotnetRef.invokeMethodAsync("EventTriggered", event, source, data);
  }
}
function getChartPointEventArgs(e, chart) {
  const nativeEvent = e.native;
  const points = nativeEvent == void 0 ? [] : chart.getElementsAtEventForMode(nativeEvent, "nearest", { intersect: true }, true);
  let label = "";
  let value = 0;
  let dataX = 0;
  let dataY = 0;
  let datasetLabel = null;
  let datasetIndex = null;
  const canvasPosition = nativeEvent == void 0 ? { x: e.x ?? 0, y: e.y ?? 0 } : Chart.helpers.getRelativePosition(nativeEvent, chart);
  try {
    dataX = chart.scales.x?.getValueForPixel(canvasPosition.x) ?? 0;
  } catch {
  }
  try {
    dataY = chart.scales.y?.getValueForPixel(canvasPosition.y) ?? 0;
  } catch {
  }
  const firstPoint = points[0];
  const currentDataset = firstPoint && chart.data.datasets[firstPoint.datasetIndex];
  if (firstPoint && currentDataset) {
    label = chart.data.labels?.[firstPoint.index] ?? "";
    datasetIndex = firstPoint.datasetIndex;
    value = currentDataset.data?.[firstPoint.index] ?? 0;
    datasetLabel = currentDataset.label ?? null;
  }
  return {
    Label: label,
    Value: value,
    DataX: dataX,
    DataY: dataY,
    DatasetLabel: datasetLabel,
    DatasetIndex: datasetIndex
  };
}
function registerChartPointEvent(chart, chartId, eventName, optionName) {
  const nativeCallback = typeof chart.options[optionName] === "function" ? chart.options[optionName] : void 0;
  chart.options[optionName] = (e, elements, chartInstance) => {
    nativeCallback?.call(chart, e, elements, chartInstance ?? chart);
    triggerEvent(chartId, eventName, "label", getChartPointEventArgs(e, chart));
  };
}
function registerLegendEvent(chart, chartId, eventName, optionName) {
  const legendOptions = chart.options.plugins?.legend;
  if (legendOptions == void 0) {
    return;
  }
  const nativeCallback = typeof legendOptions[optionName] === "function" ? legendOptions[optionName] : void 0;
  legendOptions[optionName] = function(event, legendItem, legend) {
    nativeCallback?.call(this, event, legendItem, legend);
    triggerEvent(chartId, eventName, "legend", { Label: legendItem.text });
  };
}
function registerEvents(dotnetConfigOptions, chartId, chart) {
  if (dotnetConfigOptions.onClickEvent == true) {
    registerChartPointEvent(chart, chartId, "click", "onClick");
  }
  if (dotnetConfigOptions.onHoverEvent == true) {
    registerChartPointEvent(chart, chartId, "hover", "onHover");
  }
  if (dotnetConfigOptions.onResizeEvent == true) {
    const nativeOnResize = typeof chart.options.onResize === "function" ? chart.options.onResize : void 0;
    chart.options.onResize = (_chart, size) => {
      nativeOnResize?.call(chart, _chart, size);
      triggerEvent(chartId, "resize", "chart", {
        Height: size.height,
        Width: size.width,
        WindowHeight: window.innerHeight,
        WindowWidth: window.innerWidth
      });
    };
  }
  if (dotnetConfigOptions.plugins?.legend?.onClickEvent == true) {
    registerLegendEvent(chart, chartId, "click", "onClick");
  }
  if (dotnetConfigOptions.plugins?.legend?.onHoverEvent == true) {
    registerLegendEvent(chart, chartId, "hover", "onHover");
  }
  if (dotnetConfigOptions.plugins?.legend?.onLeaveEvent == true) {
    registerLegendEvent(chart, chartId, "leave", "onLeave");
  }
  if (dotnetConfigOptions.animation?.onProgressEvent == true) {
    const animation = chart.options.animation;
    if (animation && typeof animation === "object") {
      const nativeOnProgress = typeof animation.onProgress === "function" ? animation.onProgress : void 0;
      animation.onProgress = (context) => {
        nativeOnProgress?.call(chart, context);
        triggerEvent(chartId, "progress", "animation", {
          CurrentStep: context.currentStep,
          NumSteps: context.numSteps
        });
      };
    }
  }
  if (dotnetConfigOptions.animation?.onCompleteEvent == true) {
    const animation = chart.options.animation;
    if (animation && typeof animation === "object") {
      const nativeOnComplete = typeof animation.onComplete === "function" ? animation.onComplete : void 0;
      animation.onComplete = (context) => {
        nativeOnComplete?.call(chart, context);
        triggerEvent(chartId, "complete", "animation", {
          Initial: context.initial
        });
      };
    }
  }
}

// chartPlugins.ts
async function loadPlugins(setupOptions, dotnetConfig) {
  const plugins = [];
  if (dotnetConfig["options"] != void 0 && dotnetConfig["options"].plugins != void 0) {
    if (dotnetConfig["options"].plugins.arbitraryLines != void 0) {
      const arbitraryLines = arbitraryLinesPlugin();
      plugins.push(arbitraryLines);
    }
    if (dotnetConfig["options"].plugins.labels != void 0) {
      if (setupOptions?.["chartJsPluginLabelsLocation"]) {
        await import(setupOptions["chartJsPluginLabelsLocation"]);
      }
    }
    if (dotnetConfig["options"].plugins.datalabels != void 0) {
      if (setupOptions?.["chartJsPluginDatalabelsLocation"]) {
        await import(setupOptions["chartJsPluginDatalabelsLocation"]);
      }
      plugins.push(ChartDataLabels);
    }
  }
  return plugins;
}
function arbitraryLinesPlugin() {
  return {
    id: "arbitraryLines",
    // beforeDraw(chart, args, options) {
    afterDraw(chart, _args, options) {
      const { ctx, chartArea: { top, height }, scales: { x } } = chart;
      ctx.save();
      for (let i = 0; i < options.length; i++) {
        const option = options[i];
        ctx.fillStyle = option.arbitraryLineColor;
        const xWidth = option.xWidth;
        const x0 = x.getPixelForValue(option.xPosition) - xWidth / 2;
        const y0 = top;
        const x1 = xWidth;
        const y1 = height;
        ctx.fillRect(x0, y0, x1, y1);
      }
      for (let i = 0; i < options.length; i++) {
        const option = options[i];
        ctx.fillStyle = option.arbitraryLineColor;
        const xWidth = option.xWidth;
        const x0 = x.getPixelForValue(option.xPosition) - xWidth / 2;
        const y0 = top;
        ctx.fillStyle = "white";
        ctx.font = "14px arial";
        ctx.fillText(option.text, x0 + 4, y0 + 10 * (i + 1));
      }
      ctx.restore();
    }
  };
}

// payload.ts
function parsePayload(value) {
  if (value == void 0 || typeof value !== "string") {
    return value;
  }
  return JSON.parse(value);
}
function parseArrayPayload(value) {
  return parsePayload(value);
}
function isSetupOptions(value) {
  return value != void 0 && typeof value === "object" && !Array.isArray(value) && ("chartJsLocation" in value || "chartJsPluginLabelsLocation" in value || "chartJsPluginDatalabelsLocation" in value || "chartJsCallbacksModuleLocation" in value || "defaults" in value);
}

// chartLifecycle.ts
var chartJsLoadPromise = null;
function getLiveChart(chartId) {
  const mappedChart = chartJsInterop.charts.get(chartId);
  if (mappedChart && mappedChart.data) {
    return mappedChart;
  }
  if (typeof Chart === "undefined") {
    return void 0;
  }
  const chart = Chart.getChart(chartId);
  return chart && chart.data ? chart : void 0;
}
async function ensureChartJsLoaded(setupOptions) {
  if (!setupOptions?.chartJsLocation) {
    return;
  }
  if (!chartJsLoadPromise) {
    chartJsLoadPromise = import(setupOptions.chartJsLocation).then(() => {
    });
  }
  await chartJsLoadPromise;
}
async function initChart(setupOptions, chartId, dotnetConfig, hasChartJsFunctions, dotnetRef, defaults, hasDefaultChartJsFunctions, defaultsKey) {
  const runningInit = chartJsInterop.chartInitPromises.get(chartId) ?? Promise.resolve({ success: true });
  const initPromise = runningInit.catch(() => ({ success: true })).then(() => initChartCore(
    setupOptions,
    chartId,
    dotnetConfig,
    hasChartJsFunctions,
    dotnetRef,
    defaults,
    hasDefaultChartJsFunctions,
    defaultsKey
  ));
  chartJsInterop.chartInitPromises.set(chartId, initPromise);
  try {
    return await initPromise;
  } finally {
    if (chartJsInterop.chartInitPromises.get(chartId) === initPromise) {
      chartJsInterop.chartInitPromises.delete(chartId);
    }
  }
}
function buildChartConfig(dotnetConfig) {
  return {
    type: dotnetConfig.type,
    data: dotnetConfig.data,
    options: dotnetConfig.options ?? {},
    plugins: []
  };
}
async function applyDefaults(setupOptions, defaults, hasChartJsFunctions, defaultsKey) {
  if (defaults == void 0) {
    return;
  }
  const resolvedDefaultsKey = typeof defaultsKey === "string" && defaultsKey.length > 0 ? defaultsKey : JSON.stringify(defaults);
  if (chartJsInterop.appliedDefaultsKey === resolvedDefaultsKey) {
    return;
  }
  await resolveChartJsFunctions(setupOptions, defaults, hasChartJsFunctions);
  Chart.defaults.set(defaults);
  chartJsInterop.appliedDefaultsKey = resolvedDefaultsKey;
}
function destroyExistingChart(chartId, element) {
  const mappedChart = chartJsInterop.charts.get(chartId);
  let destroyedChart;
  let destroyedElementChart;
  if (mappedChart != void 0) {
    mappedChart.destroy();
    destroyedChart = mappedChart;
  }
  if (typeof Chart !== "undefined") {
    const elementChart = element ? Chart.getChart(element) : void 0;
    if (elementChart != void 0 && elementChart !== destroyedChart) {
      elementChart.destroy();
      destroyedElementChart = elementChart;
    }
    const idChart = Chart.getChart(chartId);
    if (idChart != void 0 && idChart !== destroyedChart && idChart !== destroyedElementChart) {
      idChart.destroy();
    }
  }
  chartJsInterop.charts.delete(chartId);
  chartJsInterop.dotnetRefs.delete(chartId);
}
async function initChartCore(setupOptions, chartId, dotnetConfig, hasChartJsFunctions, dotnetRef, defaults, hasDefaultChartJsFunctions, defaultsKey) {
  try {
    const resolvedDotnetConfig = parsePayload(dotnetConfig);
    const resolvedDefaults = parsePayload(defaults);
    await ensureChartJsLoaded(setupOptions);
    await applyDefaults(setupOptions, resolvedDefaults, hasDefaultChartJsFunctions === true, defaultsKey);
    const element = document.getElementById(chartId);
    if (!element) {
      return { success: false };
    }
    destroyExistingChart(chartId, element);
    const config = buildChartConfig(resolvedDotnetConfig);
    await resolveChartJsFunctions(setupOptions, config, hasChartJsFunctions);
    config.plugins = await loadPlugins(setupOptions, resolvedDotnetConfig);
    config.plugins.push(htmlLegendPlugin);
    const ctx = element.getContext("2d");
    if (!ctx) {
      return { success: false };
    }
    const chart = new Chart(ctx, config);
    chartJsInterop.charts.set(chartId, chart);
    chartJsInterop.dotnetRefs.set(chartId, dotnetRef);
    if (resolvedDotnetConfig["options"] != void 0) {
      registerEvents(resolvedDotnetConfig.options, chartId, chart);
    }
    const result = {
      success: true,
      height: chart.height,
      width: chart.width,
      windowHeight: window.innerHeight,
      windowWidth: window.innerWidth
    };
    return result;
  } finally {
  }
}
function disposeChart(chartId) {
  destroyExistingChart(chartId);
}

// chartCommands.ts
async function updateChartOptions(chartId, setupOptionsOrOptions, options, hasChartJsFunctions) {
  const hasSetupOptions = arguments.length >= 3 && (arguments.length >= 4 || typeof options !== "boolean");
  const setupOptions = hasSetupOptions ? setupOptionsOrOptions : void 0;
  const resolvedOptions = parsePayload(hasSetupOptions ? options : setupOptionsOrOptions);
  const resolvedHasChartJsFunctions = hasSetupOptions ? hasChartJsFunctions : options;
  await resolveChartJsFunctions(setupOptions, { options: resolvedOptions }, resolvedHasChartJsFunctions === true);
  const chart = getLiveChart(chartId);
  if (chart != void 0) {
    chart.options = resolvedOptions;
    chart.update();
    registerEvents(resolvedOptions, chartId, chart);
  }
}
function setLabels(chartId, labels) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  chart.data.labels = labels;
  chart.update();
}
function resizeChart(chartId, width, height) {
  const chart = getLiveChart(chartId);
  if (chart == void 0) {
    return;
  }
  if (width == void 0 || height == void 0) {
    chart.resize();
  } else {
    chart.resize(width, height);
  }
}
function getChartImage(chartId, type, quality, width, height) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return "";
  }
  const canvas = chart.canvas;
  const shouldResize = width != void 0 && height != void 0 && canvas.parentNode != void 0;
  const currentWidth = canvas.width;
  const currentHeight = canvas.height;
  const currentAnimation = chart.options.animation;
  try {
    if (shouldResize) {
      chart.options.animation = false;
      chart.resize(width, height);
    }
    return type != void 0 && quality != void 0 ? chart.toBase64Image(type, quality) : chart.toBase64Image();
  } finally {
    if (shouldResize) {
      canvas.width = currentWidth;
      canvas.height = currentHeight;
      chart.options.animation = currentAnimation;
      chart.resize();
    }
  }
}
function resetChart(chartId) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  chart.reset();
}
function renderChart(chartId) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  chart.render();
}
function stopChart(chartId) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  chart.stop();
}
function setDatasetVisibility(chartId, datasetIndex, value) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  chart.setDatasetVisibility(datasetIndex, value);
  chart.update();
}
function toggleDataVisibility(chartId, index) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  chart.toggleDataVisibility(index);
  chart.update();
}
function getDataVisibility(chartId, index) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return false;
  }
  return chart.getDataVisibility(index);
}
function hideDataset(chartId, datasetIdOrIndex, dataIndex) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  const datasetIndex = resolveDatasetIndex(chart, datasetIdOrIndex);
  if (!hasDatasetElement(chart, datasetIndex, dataIndex)) {
    return;
  }
  if (dataIndex == void 0) {
    chart.hide(datasetIndex);
  } else {
    chart.hide(datasetIndex, dataIndex);
  }
}
function resolveDatasetIndex(chart, datasetIdOrIndex) {
  if (typeof datasetIdOrIndex === "number") {
    return datasetIdOrIndex;
  }
  return chart.data.datasets.findIndex((dataset) => dataset?.id === datasetIdOrIndex);
}
function hasDatasetElement(chart, datasetIndex, dataIndex) {
  const dataset = chart.data.datasets[datasetIndex];
  if (dataset == void 0) {
    return false;
  }
  if (dataIndex == void 0) {
    return true;
  }
  const datasetData = dataset.data;
  return dataIndex >= 0 && dataIndex < (datasetData?.length ?? 0);
}
function showDataset(chartId, datasetIdOrIndex, dataIndex) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  const datasetIndex = resolveDatasetIndex(chart, datasetIdOrIndex);
  if (!hasDatasetElement(chart, datasetIndex, dataIndex)) {
    return;
  }
  if (dataIndex == void 0) {
    chart.show(datasetIndex);
  } else {
    chart.show(datasetIndex, dataIndex);
  }
}
function getLabels(chartId) {
  const chart = getLiveChart(chartId);
  return chart ? projectItems(chart) : [];
}
function isDatasetVisible(chartId, datasetIndex) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return false;
  }
  const isVisible = chart.isDatasetVisible(datasetIndex);
  return isVisible;
}
function setDatasetPointsActive(chartId, datasetIndex) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  if (chart.getActiveElements().length > 0) {
    chart.setActiveElements([]);
    chart.update();
  }
  const dataset = chart.data.datasets[datasetIndex];
  if (dataset?.data == void 0) {
    return;
  }
  const elements = [];
  const datasetData = dataset.data;
  for (let i = 0; i < datasetData.length; i++) {
    elements.push({ datasetIndex, index: i });
  }
  chart.setActiveElements(elements);
  chart.update();
}

// binaryDatasets.ts
var binaryTypedArraysReadLittleEndian = new Uint8Array(new Uint16Array([1]).buffer)[0] === 1;
function validateBinaryLayout(bytes, payload, compactStride, valueSize, usesX) {
  if (!Number.isInteger(payload.count) || payload.count < 0) {
    throw new Error("Binary dataset payload count must be a non-negative integer.");
  }
  const xOffset = payload.xOffset ?? 0;
  const rawYOffset = payload.yOffset ?? 0;
  const yOffset = usesX && xOffset === 0 && rawYOffset === 0 ? valueSize : rawYOffset;
  const byteStride = payload.byteStride ?? compactStride;
  if (!Number.isInteger(xOffset) || xOffset < 0 || !Number.isInteger(yOffset) || yOffset < 0 || !Number.isInteger(byteStride) || byteStride < compactStride) {
    throw new Error("Binary dataset payload has invalid offsets or byte stride.");
  }
  const maxOffset = usesX ? Math.max(xOffset, yOffset) : yOffset;
  if (maxOffset + valueSize > byteStride) {
    throw new Error("Binary dataset payload offsets must fit inside the byte stride.");
  }
  const requiredBytes = payload.count === 0 ? 0 : (payload.count - 1) * byteStride + maxOffset + valueSize;
  if (bytes.byteLength < requiredBytes) {
    throw new Error(`Binary dataset payload for '${payload.datasetId}' is too small.`);
  }
  return {
    xOffset,
    yOffset,
    byteStride
  };
}
function tryGetBinaryFloatArray(bytes, valueSize, valueKind, byteStride, ...offsets) {
  if (!binaryTypedArraysReadLittleEndian || bytes.byteOffset % valueSize !== 0 || byteStride % valueSize !== 0 || offsets.some((offset) => offset % valueSize !== 0)) {
    return void 0;
  }
  const valueCount = Math.floor(bytes.byteLength / valueSize);
  return valueKind === "float64" ? new Float64Array(bytes.buffer, bytes.byteOffset, valueCount) : new Float32Array(bytes.buffer, bytes.byteOffset, valueCount);
}
function tryGetBinaryInt32Array(bytes, byteStride, yOffset) {
  const valueSize = Int32Array.BYTES_PER_ELEMENT;
  if (!binaryTypedArraysReadLittleEndian || bytes.byteOffset % valueSize !== 0 || byteStride % valueSize !== 0 || yOffset % valueSize !== 0) {
    return void 0;
  }
  const valueCount = Math.floor(bytes.byteLength / valueSize);
  return new Int32Array(bytes.buffer, bytes.byteOffset, valueCount);
}
function readBinaryFloat(view, byteOffset, valueKind) {
  return valueKind === "float64" ? view.getFloat64(byteOffset, true) : view.getFloat32(byteOffset, true);
}
function decodeBinaryDatasetData(bytes, payload) {
  if (!(bytes instanceof Uint8Array)) {
    throw new Error("Binary dataset payload must be a Uint8Array.");
  }
  switch (payload.format) {
    case "Float64XY":
      return decodeBinaryXY(bytes, payload, Float64Array.BYTES_PER_ELEMENT, "float64");
    case "Float32XY":
      return decodeBinaryXY(bytes, payload, Float32Array.BYTES_PER_ELEMENT, "float32");
    case "Float64Y":
      return decodeBinaryY(bytes, payload, Float64Array.BYTES_PER_ELEMENT, "float64");
    case "Float32Y":
      return decodeBinaryY(bytes, payload, Float32Array.BYTES_PER_ELEMENT, "float32");
    case "Int32Y":
      return decodeBinaryInt32Y(bytes, payload);
    default:
      throw new Error(`Unsupported binary dataset format '${payload.format}'.`);
  }
}
function decodeBinaryXY(bytes, payload, valueSize, valueKind) {
  const layout = validateBinaryLayout(bytes, payload, valueSize * 2, valueSize, true);
  const data = new Array(payload.count);
  const typedValues = tryGetBinaryFloatArray(bytes, valueSize, valueKind, layout.byteStride, layout.xOffset, layout.yOffset);
  if (typedValues) {
    const valueStride = layout.byteStride / valueSize;
    const xOffset = layout.xOffset / valueSize;
    const yOffset = layout.yOffset / valueSize;
    for (let i = 0, valueIndex = 0; i < payload.count; i++, valueIndex += valueStride) {
      data[i] = {
        x: typedValues[valueIndex + xOffset],
        y: typedValues[valueIndex + yOffset]
      };
    }
    return data;
  }
  const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  for (let i = 0, recordOffset = 0; i < payload.count; i++, recordOffset += layout.byteStride) {
    data[i] = {
      x: readBinaryFloat(view, recordOffset + layout.xOffset, valueKind),
      y: readBinaryFloat(view, recordOffset + layout.yOffset, valueKind)
    };
  }
  return data;
}
function decodeBinaryY(bytes, payload, compactStride, valueKind) {
  const layout = validateBinaryLayout(bytes, payload, compactStride, compactStride, false);
  const data = new Array(payload.count);
  const typedValues = tryGetBinaryFloatArray(bytes, compactStride, valueKind, layout.byteStride, layout.yOffset);
  if (typedValues) {
    const valueStride = layout.byteStride / compactStride;
    const yOffset = layout.yOffset / compactStride;
    for (let i = 0, valueIndex = 0; i < payload.count; i++, valueIndex += valueStride) {
      data[i] = typedValues[valueIndex + yOffset];
    }
    return data;
  }
  const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  for (let i = 0, recordOffset = 0; i < payload.count; i++, recordOffset += layout.byteStride) {
    data[i] = readBinaryFloat(view, recordOffset + layout.yOffset, valueKind);
  }
  return data;
}
function decodeBinaryInt32Y(bytes, payload) {
  const compactStride = Int32Array.BYTES_PER_ELEMENT;
  const layout = validateBinaryLayout(bytes, payload, compactStride, compactStride, false);
  const data = new Array(payload.count);
  const typedValues = tryGetBinaryInt32Array(bytes, layout.byteStride, layout.yOffset);
  if (typedValues) {
    const valueStride = layout.byteStride / compactStride;
    const yOffset = layout.yOffset / compactStride;
    for (let i = 0, valueIndex = 0; i < payload.count; i++, valueIndex += valueStride) {
      data[i] = typedValues[valueIndex + yOffset];
    }
    return data;
  }
  const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  for (let i = 0, recordOffset = 0; i < payload.count; i++, recordOffset += layout.byteStride) {
    data[i] = view.getInt32(recordOffset + layout.yOffset, true);
  }
  return data;
}

// chartDatasets.ts
var builtInUpdateAnimations = /* @__PURE__ */ new Set(["default", "active", "hide", "show", "reset", "resize", "none"]);
function resolveDatasetListArguments(setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions) {
  if (Array.isArray(setupOptionsOrDatasets) || typeof setupOptionsOrDatasets === "string") {
    return {
      setupOptions: void 0,
      datasets: parseArrayPayload(setupOptionsOrDatasets),
      hasChartJsFunctions: datasetsOrHasChartJsFunctions === true
    };
  }
  const datasetPayload = typeof datasetsOrHasChartJsFunctions === "boolean" ? void 0 : datasetsOrHasChartJsFunctions;
  return {
    setupOptions: setupOptionsOrDatasets,
    datasets: parseArrayPayload(datasetPayload),
    hasChartJsFunctions: hasChartJsFunctions === true
  };
}
function insertLabel(chart, label, pos) {
  const labels = chart.data.labels;
  if (labels == void 0) {
    return;
  }
  if (pos == void 0) {
    labels.push(label);
  } else {
    labels.splice(pos, 0, label);
  }
}
function addLabel(chart, label, pos) {
  if (label != void 0) {
    insertLabel(chart, label, pos);
  }
}
function addDatasetData(dataset, data, pos) {
  const datasetData = dataset.data;
  if (pos == void 0) {
    datasetData.push(data);
  } else {
    datasetData.splice(pos, 0, data);
  }
}
function addBackgroundColor(dataset, backgroundColor, pos) {
  if (Array.isArray(dataset.backgroundColor)) {
    if (pos == void 0) {
      dataset.backgroundColor.push(backgroundColor);
    } else {
      dataset.backgroundColor.splice(pos, 0, backgroundColor);
    }
  }
}
function addBorderColor(dataset, borderColor, pos) {
  if (Array.isArray(dataset.borderColor)) {
    if (pos == void 0) {
      dataset.borderColor.push(borderColor);
    } else {
      dataset.borderColor.splice(pos, 0, borderColor);
    }
  }
}
function addData(chartId, label, pos, datas) {
  const chart = getLiveChart(chartId);
  if (chart == void 0) {
    return;
  }
  addLabel(chart, label, pos);
  for (const dataset of chart.data.datasets) {
    const datasetId = dataset.id;
    if (datasetId == void 0) {
      continue;
    }
    const addData2 = datas[datasetId];
    if (addData2 != void 0) {
      addDatasetData(dataset, addData2.data, addData2.atPosition);
      if (addData2.backgroundColor != void 0) {
        addBackgroundColor(dataset, addData2.backgroundColor, addData2.atPosition);
      }
      if (addData2.borderColor != void 0) {
        addBorderColor(dataset, addData2.borderColor, addData2.atPosition);
      }
    }
  }
  chart.update();
}
function addChartDataToDatasets(chartId, label, data, backgroundColors, borderColors, pos) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  insertLabel(chart, label, pos);
  const datasetCount = Math.min(data.length, chart.data.datasets.length);
  for (let i = 0; i < datasetCount; i++) {
    const dataset = chart.data.datasets[i];
    if (dataset == void 0) {
      continue;
    }
    addDatasetData(dataset, data[i], pos);
    const backgroundColor = backgroundColors?.[i];
    if (backgroundColor != void 0) {
      addBackgroundColor(dataset, backgroundColor, pos);
    }
    const borderColor = borderColors?.[i];
    if (borderColor != void 0) {
      addBorderColor(dataset, borderColor, pos);
    }
  }
  chart.update();
}
function removeDataCore(chart) {
  if (!chart || !chart.data) {
    return;
  }
  const labels = chart.data.labels;
  if (labels != void 0 && !(labels.length == 0)) {
    labels.pop();
  }
  for (const dataset of chart.data.datasets) {
    const datasetData = dataset.data;
    if (!(datasetData.length == 0)) {
      datasetData.pop();
    }
    if (Array.isArray(dataset.backgroundColor) && !(dataset.backgroundColor.length == 0)) {
      dataset.backgroundColor.pop();
    }
    if (Array.isArray(dataset.borderColor) && !(dataset.borderColor.length == 0)) {
      dataset.borderColor.pop();
    }
  }
  chart.update();
}
function removeData(chartId) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  removeDataCore(chart);
}
function setDataCore(chart, labels, datas) {
  if (!chart || !chart.data) {
    return;
  }
  if (labels != void 0) {
    chart.data.labels = labels;
  }
  for (const dataset of chart.data.datasets) {
    const datasetId = dataset.id;
    if (datasetId == void 0) {
      continue;
    }
    const addData2 = datas[datasetId];
    if (addData2 != void 0) {
      dataset.data = addData2.data;
      if (addData2.backgroundColor != void 0) {
        dataset.backgroundColor = addData2.backgroundColor;
      }
      if (addData2.borderColor != void 0) {
        dataset.borderColor = addData2.borderColor;
      }
    }
  }
  chart.update();
}
async function setData(chartId, labels, payload, setupOptions, hasChartJsFunctions) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  const datas = parsePayload(payload);
  if (!datas) {
    return;
  }
  if (hasChartJsFunctions) {
    await resolveChartJsFunctions(setupOptions, { datasets: Object.values(datas) }, true);
    if (getLiveChart(chartId) !== chart) {
      return;
    }
  }
  setDataCore(chart, labels, datas);
}
function setDatasetsData(chartId, data) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  const datasetsById = createDatasetMap(chart.data.datasets);
  for (const payload of data) {
    const dataset = datasetsById.get(payload.datasetId);
    if (dataset != void 0) {
      dataset.data = payload.data;
    }
  }
  chart.update();
}
function createDatasetMap(datasets) {
  const datasetsById = /* @__PURE__ */ new Map();
  for (const dataset of datasets) {
    if (dataset.id != void 0) {
      datasetsById.set(dataset.id, dataset);
    }
  }
  return datasetsById;
}
function hasOwnProperty(value, propertyName) {
  return value != void 0 && typeof value === "object" && Object.prototype.hasOwnProperty.call(value, propertyName);
}
function getStringProperty(value, propertyName) {
  if (value == void 0 || typeof value !== "object") {
    return void 0;
  }
  const propertyValue = value[propertyName];
  return typeof propertyValue === "string" ? propertyValue : void 0;
}
function validateUpdateAnimation(chart, updateAnimation, options, finalDatasets, updates) {
  if (updateAnimation == void 0) {
    return void 0;
  }
  if (typeof updateAnimation !== "string" || updateAnimation.length === 0) {
    throw new Error("Dataset smooth update animation must be a non-empty string.");
  }
  const effectiveOptions = options ?? chart.options;
  if (builtInUpdateAnimations.has(updateAnimation) || hasOwnProperty(effectiveOptions?.transitions, updateAnimation)) {
    return updateAnimation;
  }
  const datasetOptions = effectiveOptions?.datasets;
  if (datasetOptions != void 0 && typeof datasetOptions === "object") {
    const hasTransition = (source) => {
      const type = getStringProperty(source, "type");
      if (type == void 0) {
        return false;
      }
      const typedOptions = datasetOptions[type];
      return hasOwnProperty(typedOptions?.transitions, updateAnimation);
    };
    if (hasTransition(chart.config)) {
      return updateAnimation;
    }
    const updatesById = updates.length > 0 ? createDatasetMap(updates) : void 0;
    for (const dataset of finalDatasets) {
      const replacement = dataset.id != void 0 ? updatesById?.get(dataset.id) : void 0;
      if (hasTransition(replacement ?? dataset)) {
        return updateAnimation;
      }
    }
  }
  throw new Error(`Dataset smooth update animation '${updateAnimation}' is not a built-in update mode and was not found in chart transitions.`);
}
function setDatasetBinaryData(chartId, datasetId, bytes, pointCount, format, xOffset = 0, yOffset = 0, byteStride = null, updateMode = "none") {
  setDatasetsBinaryData(
    chartId,
    [{
      datasetId,
      count: pointCount,
      format,
      xOffset,
      yOffset,
      byteStride
    }],
    updateMode,
    bytes
  );
}
function setDatasetsBinaryData(chartId, payloads, updateMode, ...binaryPayloads) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  setDatasetsBinaryDataCore(chart, payloads, updateMode, binaryPayloads);
}
function setDatasetsBinaryDataCore(chart, payloads, updateMode, binaryPayloads) {
  if (!chart || !chart.data) {
    return;
  }
  if (payloads.length !== binaryPayloads.length) {
    throw new Error("Binary dataset metadata count does not match binary payload count.");
  }
  const datasetsById = createDatasetMap(chart.data.datasets);
  const pending = payloads.map((payload, i) => {
    const dataset = datasetsById.get(payload.datasetId);
    if (dataset == void 0) {
      throw new Error(`Dataset '${payload.datasetId}' was not found.`);
    }
    const bytes = binaryPayloads[i];
    if (bytes == void 0) {
      throw new Error(`Missing binary payload for dataset '${payload.datasetId}'.`);
    }
    return { dataset, data: decodeBinaryDatasetData(bytes, payload) };
  });
  for (const { dataset, data } of pending) {
    dataset.data = data;
  }
  chart.update(updateMode ?? "none");
}
function addDatasetsCore(chart, datasets) {
  if (!chart || !chart.data) {
    return;
  }
  for (const dataset of datasets) {
    chart.data.datasets.push(dataset);
  }
  chart.update();
}
async function addDatasets(chartId, setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions) {
  const resolvedArguments = resolveDatasetListArguments(setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions);
  await resolveChartJsFunctions(
    resolvedArguments.setupOptions,
    { data: { datasets: resolvedArguments.datasets } },
    resolvedArguments.hasChartJsFunctions
  );
  const chart = getLiveChart(chartId);
  if (!chart || !resolvedArguments.datasets) {
    return;
  }
  addDatasetsCore(chart, resolvedArguments.datasets);
}
function addDatasetCore(chart, dataset, afterDatasetId) {
  if (!chart || !chart.data) {
    return;
  }
  if (afterDatasetId == void 0) {
    chart.data.datasets.push(dataset);
  } else {
    const datasetIndex = chart.data.datasets.findIndex((existingDataset) => existingDataset.id === afterDatasetId);
    if (datasetIndex >= 0) {
      chart.data.datasets.splice(datasetIndex + 1, 0, dataset);
    } else {
      chart.data.datasets.push(dataset);
    }
  }
  chart.update();
}
function removeDatasetsCore(chart, datasetIds) {
  if (!chart || !chart.data) {
    return;
  }
  const datasetIdSet = new Set(datasetIds);
  for (let index = chart.data.datasets.length - 1; index >= 0; index--) {
    const datasetId = chart.data.datasets[index]?.id;
    if (datasetId != void 0 && datasetIdSet.has(datasetId)) {
      chart.data.datasets.splice(index, 1);
    }
  }
  chart.update();
}
function removeDatasets(chartId, datasetIds) {
  const chart = getLiveChart(chartId);
  if (!chart) {
    return;
  }
  removeDatasetsCore(chart, datasetIds);
}
function removeDataset(chartId, datasetId) {
  removeDatasets(chartId, [datasetId]);
}
function updateDatasetsSmoothCore(chart, datasets) {
  if (!chart || !chart.data) {
    return;
  }
  const existingDatasetsById = createDatasetMap(chart.data.datasets);
  for (const newDataset of datasets) {
    const existingDataset = existingDatasetsById.get(newDataset.id);
    if (existingDataset != void 0) {
      assignDatasetSmooth(existingDataset, newDataset);
    }
  }
  chart.update();
}
async function updateDatasetsSmooth(chartId, setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions) {
  const resolvedArguments = resolveDatasetListArguments(setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions);
  await resolveChartJsFunctions(
    resolvedArguments.setupOptions,
    { data: { datasets: resolvedArguments.datasets } },
    resolvedArguments.hasChartJsFunctions
  );
  const chart = getLiveChart(chartId);
  if (!chart || !resolvedArguments.datasets) {
    return;
  }
  updateDatasetsSmoothCore(chart, resolvedArguments.datasets);
}
function updateDatasetsCore(chart, datasets) {
  if (!chart || !chart.data) {
    return;
  }
  const datasetIndexesById = /* @__PURE__ */ new Map();
  for (let i = 0; i < chart.data.datasets.length; i++) {
    const datasetId = chart.data.datasets[i]?.id;
    if (datasetId != void 0) {
      datasetIndexesById.set(datasetId, i);
    }
  }
  for (const dataset of datasets) {
    const datasetIndex = datasetIndexesById.get(dataset.id);
    if (datasetIndex != void 0) {
      chart.data.datasets[datasetIndex] = dataset;
    }
  }
  chart.update();
}
async function updateDatasets(chartId, setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions) {
  const resolvedArguments = resolveDatasetListArguments(setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions);
  await resolveChartJsFunctions(
    resolvedArguments.setupOptions,
    { data: { datasets: resolvedArguments.datasets } },
    resolvedArguments.hasChartJsFunctions
  );
  const chart = getLiveChart(chartId);
  if (!chart || !resolvedArguments.datasets) {
    return;
  }
  updateDatasetsCore(chart, resolvedArguments.datasets);
}
function setDatasetsCore(chart, datasets) {
  if (!chart || !chart.data) {
    return;
  }
  chart.data.datasets = datasets;
  chart.update();
}
async function setDatasets(chartId, setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions) {
  const resolvedArguments = resolveDatasetListArguments(setupOptionsOrDatasets, datasetsOrHasChartJsFunctions, hasChartJsFunctions);
  await resolveChartJsFunctions(
    resolvedArguments.setupOptions,
    { data: { datasets: resolvedArguments.datasets } },
    resolvedArguments.hasChartJsFunctions
  );
  const chart = getLiveChart(chartId);
  if (!chart || !resolvedArguments.datasets) {
    return;
  }
  setDatasetsCore(chart, resolvedArguments.datasets);
}
function applyDatasetChangesSmoothCore(chart, desiredDatasetIds, datasetsToAdd, datasetsToUpdateSmooth, datasetIdsToRemove, labels, options, updateAnimation, afterUpdate) {
  if (!chart || !chart.data) {
    return;
  }
  const removeDatasetIdSet = new Set(datasetIdsToRemove ?? []);
  const candidateDatasetsById = createDatasetMap(chart.data.datasets);
  for (const dataset of datasetsToAdd) {
    const datasetId = dataset.id;
    if (!removeDatasetIdSet.has(datasetId)) {
      candidateDatasetsById.set(datasetId, dataset);
    }
  }
  const finalDatasets = [];
  for (const datasetId of desiredDatasetIds) {
    const dataset = candidateDatasetsById.get(datasetId);
    if (!removeDatasetIdSet.has(datasetId) && dataset != void 0) {
      finalDatasets.push(dataset);
    }
  }
  const validatedUpdateAnimation = validateUpdateAnimation(chart, updateAnimation, options, finalDatasets, datasetsToUpdateSmooth);
  if (labels != void 0) {
    chart.data.labels = labels;
  }
  if (options != void 0) {
    chart.options = options;
  }
  for (const newDataset of datasetsToUpdateSmooth) {
    const datasetId = newDataset.id;
    const existingDataset = candidateDatasetsById.get(datasetId);
    if (!removeDatasetIdSet.has(datasetId) && existingDataset != void 0) {
      assignDatasetSmooth(existingDataset, newDataset);
    }
  }
  chart.data.datasets = finalDatasets;
  chart.update(validatedUpdateAnimation);
  afterUpdate?.();
}
async function applyDatasetChangesSmooth(chartId, setupOptions, desiredDatasetIds, datasetsToAdd, datasetsToUpdateSmooth, datasetIdsToRemove, labels, options, updateAnimationOrHasChartJsFunctions, hasChartJsFunctions) {
  const updateAnimation = typeof updateAnimationOrHasChartJsFunctions === "boolean" ? void 0 : updateAnimationOrHasChartJsFunctions;
  const resolvedHasChartJsFunctions = typeof updateAnimationOrHasChartJsFunctions === "boolean" ? updateAnimationOrHasChartJsFunctions : hasChartJsFunctions;
  const resolvedDatasetsToAdd = parseArrayPayload(datasetsToAdd) ?? [];
  const resolvedDatasetsToUpdateSmooth = parseArrayPayload(datasetsToUpdateSmooth) ?? [];
  const resolvedDatasetIdsToRemove = datasetIdsToRemove ?? [];
  const resolvedOptions = parsePayload(options);
  if (resolvedHasChartJsFunctions === true) {
    if (resolvedDatasetsToAdd.length > 0) {
      await resolveChartJsFunctions(setupOptions, { data: { datasets: resolvedDatasetsToAdd } }, true);
    }
    if (resolvedDatasetsToUpdateSmooth.length > 0) {
      await resolveChartJsFunctions(setupOptions, { data: { datasets: resolvedDatasetsToUpdateSmooth } }, true);
    }
    if (resolvedOptions != void 0) {
      await resolveChartJsFunctions(setupOptions, { options: resolvedOptions }, true);
    }
  }
  const chart = getLiveChart(chartId);
  if (!chart || !desiredDatasetIds) {
    return;
  }
  applyDatasetChangesSmoothCore(
    chart,
    desiredDatasetIds,
    resolvedDatasetsToAdd,
    resolvedDatasetsToUpdateSmooth,
    resolvedDatasetIdsToRemove,
    labels,
    resolvedOptions,
    updateAnimation,
    () => {
      if (resolvedOptions != void 0) {
        registerEvents(resolvedOptions, chartId, chart);
      }
    }
  );
}
function assignDatasetSmooth(existingDataset, newDataset) {
  Object.assign(existingDataset, newDataset);
  for (const prop in existingDataset) {
    if (Object.prototype.hasOwnProperty.call(existingDataset, prop) && !Object.prototype.hasOwnProperty.call(newDataset, prop)) {
      delete existingDataset[prop];
    }
  }
}
async function addChartDataset(chartId, setupOptionsOrDataset, datasetOrHasChartJsFunctions, hasChartJsFunctionsOrAfterDatasetId, afterDatasetId) {
  const hasSetupOptions = arguments.length >= 5 || isSetupOptions(setupOptionsOrDataset);
  const setupOptions = hasSetupOptions ? setupOptionsOrDataset : void 0;
  const datasetPayload = hasSetupOptions && typeof datasetOrHasChartJsFunctions !== "boolean" ? datasetOrHasChartJsFunctions : setupOptionsOrDataset;
  const dataset = parsePayload(datasetPayload);
  const resolvedHasChartJsFunctions = hasSetupOptions ? hasChartJsFunctionsOrAfterDatasetId : datasetOrHasChartJsFunctions;
  const resolvedAfterDatasetId = hasSetupOptions ? afterDatasetId : typeof hasChartJsFunctionsOrAfterDatasetId === "string" || hasChartJsFunctionsOrAfterDatasetId === null ? hasChartJsFunctionsOrAfterDatasetId : void 0;
  await resolveChartJsFunctions(setupOptions, { data: { datasets: [dataset] } }, resolvedHasChartJsFunctions === true);
  const chart = getLiveChart(chartId);
  if (!chart || !dataset) {
    return;
  }
  addDatasetCore(chart, dataset, resolvedAfterDatasetId);
}

// index.ts
var chartJsInteropGlobal = Object.assign(chartJsInterop, { resolveChartJsFunctions });
window.ChartJsInterop = chartJsInteropGlobal;
window.chartJsInteropVersion = chartJsInteropVersion;
export {
  addChartDataToDatasets,
  addChartDataset,
  addData,
  addDatasets,
  applyDatasetChangesSmooth,
  chartJsInteropVersion,
  disposeChart,
  getChartImage,
  getDataVisibility,
  getLabels,
  hideDataset,
  initChart,
  isDatasetVisible,
  legendInteraction,
  removeData,
  removeDataset,
  removeDatasets,
  renderChart,
  resetChart,
  resizeChart,
  setData,
  setDatasetBinaryData,
  setDatasetPointsActive,
  setDatasetVisibility,
  setDatasets,
  setDatasetsBinaryData,
  setDatasetsData,
  setLabels,
  showDataset,
  stopChart,
  toggleDataVisibility,
  updateChartOptions,
  updateDatasets,
  updateDatasetsSmooth,
  watchLegend
};
