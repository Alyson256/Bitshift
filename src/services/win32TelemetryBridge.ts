import { EMPTY_WIN32_SNAPSHOT } from "../data/hardwareSpecs";
import type {
  AppSettings,
  BatScriptMode,
  PcBoostModeId,
  Win32HardwareSnapshot,
} from "../types/bitshift";

declare global {
  interface Window {
    __BITSHIFT_WIN32__?: Partial<Win32HardwareSnapshot>;
    chrome?: {
      webview?: {
        postMessage: (message: unknown) => void;
        addEventListener?: (
          type: string,
          listener: (event: MessageEvent<unknown>) => void
        ) => void;
        removeEventListener?: (
          type: string,
          listener: (event: MessageEvent<unknown>) => void
        ) => void;
      };
    };
  }
}

export interface HostHealthInfo {
  ok: boolean;
  mode: string;
  version: string;
  isAdmin: boolean;
  activePowerMode?: PcBoostModeId;
  port?: number;
}

export interface CleanerResultPayload {
  success: boolean;
  freedMb?: number;
  deletedFilesCount?: number;
  scannedSizesMb?: Record<string, number>;
  timestamp?: string;
}

export interface BatchExecutionPayload {
  success: boolean;
  exitCode: number;
  output: string;
  error: string;
  mode: BatScriptMode;
}

const DEFAULT_LOCAL_BRIDGE_URL = "http://127.0.0.1:38742";

let resolvedBridgeUrl: string | null = null;
let bridgeAvailable = false;
const batchLogListeners = new Set<(line: string) => void>();

function getCandidateBridgeUrl(): string | null {
  if (typeof window === "undefined") return null;
  if (window.chrome?.webview) return null;

  const configured = import.meta.env.VITE_BRIDGE_URL?.trim();
  if (configured) {
    return configured.replace(/\/+$/, "");
  }

  const host = window.location.hostname;
  if (host === "localhost" || host === "127.0.0.1") {
    return DEFAULT_LOCAL_BRIDGE_URL;
  }

  return null;
}

export function isHostBridgeConnected(): boolean {
  return Boolean(window.chrome?.webview) || bridgeAvailable;
}

export function mergeWin32Snapshot(
  raw?: Partial<Win32HardwareSnapshot> | null
): Win32HardwareSnapshot {
  if (!raw) return EMPTY_WIN32_SNAPSHOT;

  return {
    connected: Boolean(raw.connected ?? true),
    timestamp: raw.timestamp ?? new Date().toISOString(),
    cpu: { ...EMPTY_WIN32_SNAPSHOT.cpu, ...(raw.cpu ?? {}) },
    gpu: { ...EMPTY_WIN32_SNAPSHOT.gpu, ...(raw.gpu ?? {}) },
    ram: { ...EMPTY_WIN32_SNAPSHOT.ram, ...(raw.ram ?? {}) },
    drives: Array.isArray(raw.drives) ? raw.drives : EMPTY_WIN32_SNAPSHOT.drives,
    host: { ...EMPTY_WIN32_SNAPSHOT.host, ...(raw.host ?? {}) },
  };
}

export async function probeLocalHostHealth(): Promise<HostHealthInfo | null> {
  const baseUrl = getCandidateBridgeUrl();
  if (!baseUrl) {
    bridgeAvailable = false;
    resolvedBridgeUrl = null;
    return null;
  }

  try {
    const controller = new AbortController();
    const timeoutId = window.setTimeout(() => controller.abort(), 1200);
    const res = await fetch(`${baseUrl}/api/health`, {
      method: "GET",
      signal: controller.signal,
    });
    window.clearTimeout(timeoutId);

    if (!res.ok) {
      bridgeAvailable = false;
      return null;
    }

    const data = (await res.json()) as HostHealthInfo;
    if (data?.ok) {
      resolvedBridgeUrl = baseUrl;
      bridgeAvailable = true;
      return data;
    }
  } catch {
    // Host not running in local dev; fall back cleanly to UI preview mode
  }

  bridgeAvailable = false;
  return null;
}

export function subscribeWin32Telemetry(
  onUpdate: (snapshot: Win32HardwareSnapshot) => void,
  onHealth?: (health: HostHealthInfo) => void
): () => void {
  if (typeof window === "undefined") {
    return () => undefined;
  }

  if (window.__BITSHIFT_WIN32__) {
    onUpdate(mergeWin32Snapshot(window.__BITSHIFT_WIN32__));
  }

  const handleCustomEvent = (event: Event) => {
    const customEvent = event as CustomEvent<Partial<Win32HardwareSnapshot>>;
    if (customEvent.detail) {
      onUpdate(mergeWin32Snapshot(customEvent.detail));
    }
  };

  const handleWebViewMessage = (event: MessageEvent<unknown>) => {
    const data = event.data as { type?: string; payload?: Partial<Win32HardwareSnapshot> } | null;
    if (data?.type === "win32_snapshot" && data.payload) {
      onUpdate(mergeWin32Snapshot(data.payload));
    }
  };

  window.addEventListener("bitshift:win32-snapshot", handleCustomEvent);
  const webview = window.chrome?.webview;
  webview?.addEventListener?.("message", handleWebViewMessage);
  webview?.postMessage({ type: "request_win32_snapshot" });

  let disposed = false;
  let eventSource: EventSource | null = null;
  let reconnectTimer: number | null = null;

  const connectSse = async () => {
    if (disposed || webview) return;
    const health = await probeLocalHostHealth();
    if (disposed) return;

    if (!health || !resolvedBridgeUrl) {
      reconnectTimer = window.setTimeout(() => {
        void connectSse();
      }, 5000);
      return;
    }

    onHealth?.(health);

    try {
      const snapRes = await fetch(`${resolvedBridgeUrl}/api/snapshot`);
      if (!disposed && snapRes.ok) {
        const snapJson = (await snapRes.json()) as Partial<Win32HardwareSnapshot>;
        onUpdate(mergeWin32Snapshot(snapJson));
      }
    } catch {
      // Ignore transient initial fetch errors; SSE stream follows immediately
    }

    if (disposed) return;

    eventSource = new EventSource(`${resolvedBridgeUrl}/api/events`);
    eventSource.addEventListener("win32_snapshot", (ev: MessageEvent<string>) => {
      try {
        const parsed = JSON.parse(ev.data) as Partial<Win32HardwareSnapshot>;
        onUpdate(mergeWin32Snapshot(parsed));
      } catch {
        // Ignore malformed SSE frame
      }
    });

    eventSource.addEventListener("batch_log", (ev: MessageEvent<string>) => {
      try {
        const parsed = JSON.parse(ev.data) as { line?: string };
        if (parsed?.line) {
          batchLogListeners.forEach((listener) => listener(parsed.line!));
        }
      } catch {
        // Ignore malformed SSE frame
      }
    });

    eventSource.onerror = () => {
      eventSource?.close();
      eventSource = null;
      bridgeAvailable = false;
      if (!disposed) {
        reconnectTimer = window.setTimeout(() => {
          void connectSse();
        }, 4000);
      }
    };
  };

  void connectSse();

  return () => {
    disposed = true;
    if (reconnectTimer !== null) {
      window.clearTimeout(reconnectTimer);
    }
    eventSource?.close();
    window.removeEventListener("bitshift:win32-snapshot", handleCustomEvent);
    webview?.removeEventListener?.("message", handleWebViewMessage);
  };
}

export async function scanCleanerHost(
  unusedDaysThreshold: number
): Promise<Record<string, number> | null> {
  if (!resolvedBridgeUrl || !bridgeAvailable) {
    const health = await probeLocalHostHealth();
    if (!health || !resolvedBridgeUrl) return null;
  }

  try {
    const res = await fetch(
      `${resolvedBridgeUrl}/api/cleaner/scan?unusedDays=${encodeURIComponent(unusedDaysThreshold)}`
    );
    if (!res.ok) return null;
    const data = (await res.json()) as { scannedSizesMb?: Record<string, number> };
    return data?.scannedSizesMb ?? null;
  } catch {
    return null;
  }
}

export async function cleanRamHost(): Promise<{
  handledByHost: boolean;
  success: boolean;
  snapshot?: Win32HardwareSnapshot;
}> {
  if (window.chrome?.webview) {
    window.chrome.webview.postMessage({ type: "clean_ram" });
    return { handledByHost: false, success: true };
  }

  if (!resolvedBridgeUrl || !bridgeAvailable) {
    return { handledByHost: false, success: true };
  }

  try {
    const res = await fetch(`${resolvedBridgeUrl}/api/actions/clean-ram`, {
      method: "POST",
    });
    if (!res.ok) return { handledByHost: true, success: false };
    const data = (await res.json()) as {
      result?: { success?: boolean };
      snapshot?: Partial<Win32HardwareSnapshot>;
    };
    return {
      handledByHost: true,
      success: Boolean(data?.result?.success ?? true),
      snapshot: data?.snapshot ? mergeWin32Snapshot(data.snapshot) : undefined,
    };
  } catch {
    return { handledByHost: false, success: false };
  }
}

export async function applyPowerProfileHost(
  profile: PcBoostModeId,
  powerPlanGuid?: string
): Promise<{ handledByHost: boolean; success: boolean }> {
  if (window.chrome?.webview) {
    window.chrome.webview.postMessage({
      type: "apply_power_profile",
      profile,
      powerPlanGuid,
    });
    return { handledByHost: false, success: true };
  }

  if (!resolvedBridgeUrl || !bridgeAvailable) {
    return { handledByHost: false, success: true };
  }

  try {
    const res = await fetch(`${resolvedBridgeUrl}/api/actions/power-profile`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ profile, powerPlanGuid }),
    });
    return { handledByHost: true, success: res.ok };
  } catch {
    return { handledByHost: false, success: false };
  }
}

export async function cleanSystemHost(
  categories: string[],
  unusedDaysThreshold: number
): Promise<{ handledByHost: boolean; result?: CleanerResultPayload }> {
  if (window.chrome?.webview) {
    window.chrome.webview.postMessage({
      type: "clean_system",
      categories,
      unusedDaysThreshold,
    });
    return { handledByHost: false };
  }

  if (!resolvedBridgeUrl || !bridgeAvailable) {
    return { handledByHost: false };
  }

  try {
    const res = await fetch(`${resolvedBridgeUrl}/api/actions/clean-system`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ categories, unusedDaysThreshold }),
    });
    if (!res.ok) return { handledByHost: true };
    const data = (await res.json()) as CleanerResultPayload;
    return { handledByHost: true, result: data };
  } catch {
    return { handledByHost: false };
  }
}

export async function runBatchHost(
  mode: BatScriptMode,
  script: string,
  runAsAdmin: boolean,
  onLog: (line: string) => void
): Promise<{ handledByHost: boolean; result?: BatchExecutionPayload }> {
  if (window.chrome?.webview) {
    window.chrome.webview.postMessage({
      type: mode === "undo" ? "run_undo_batch" : "run_batch",
      script,
    });
    return { handledByHost: false };
  }

  if (!resolvedBridgeUrl || !bridgeAvailable) {
    return { handledByHost: false };
  }

  batchLogListeners.add(onLog);
  try {
    const res = await fetch(`${resolvedBridgeUrl}/api/actions/run-batch`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ mode, script, runAsAdmin }),
    });
    const data = (await res.json()) as BatchExecutionPayload;
    return { handledByHost: true, result: data };
  } catch (err) {
    return {
      handledByHost: true,
      result: {
        success: false,
        exitCode: -1,
        output: "",
        error: err instanceof Error ? err.message : "Host connection error",
        mode,
      },
    };
  } finally {
    batchLogListeners.delete(onLog);
  }
}

export function syncHostSettings(
  settings: Partial<AppSettings> & { language?: "pt" | "en"; isDarkMode?: boolean }
): void {
  if (window.chrome?.webview) {
    window.chrome.webview.postMessage({ type: "update_settings", settings });
    return;
  }

  if (!resolvedBridgeUrl || !bridgeAvailable) return;

  void fetch(`${resolvedBridgeUrl}/api/settings`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(settings),
  }).catch(() => undefined);
}

export function sendWindowCommand(
  action: "minimize" | "restore" | "exit",
  minimizeToTray?: boolean
): void {
  if (window.chrome?.webview) {
    const webviewType =
      action === "minimize"
        ? "minimize_window"
        : action === "restore"
          ? "restore_window"
          : "exit_app";
    window.chrome.webview.postMessage({ type: webviewType, minimizeToTray });
    return;
  }

  if (!resolvedBridgeUrl || !bridgeAvailable) return;

  void fetch(`${resolvedBridgeUrl}/api/window`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ action, minimizeToTray }),
  }).catch(() => undefined);
}
