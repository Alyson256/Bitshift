export const APP_VERSION = "2.1.0";
export const GITHUB_OWNER = "Alyson256";
export const GITHUB_REPO = "Bitshift";
export const GITHUB_REPO_URL = `https://github.com/${GITHUB_OWNER}/${GITHUB_REPO}`;
export const GITHUB_RELEASES_URL = `${GITHUB_REPO_URL}/releases`;

export type UpdateStatus =
  | "idle"
  | "checking"
  | "up_to_date"
  | "update_available"
  | "error";

export interface UpdateCheckResult {
  status: UpdateStatus;
  currentVersion: string;
  latestVersion: string;
  releaseUrl: string;
  publishedAt: string | null;
  pingLatencyMs: number | null;
  checkedAtIso: string | null;
  errorMessage: string | null;
}

interface GithubReleaseResponse {
  tag_name?: string;
  html_url?: string;
  published_at?: string;
}

interface GithubTagResponse {
  name?: string;
}

export function normalizeVersion(rawTag: string): string {
  return rawTag.trim().replace(/^v/i, "").split("-")[0];
}

export function compareSemver(a: string, b: string): number {
  const partsA = normalizeVersion(a)
    .split(".")
    .map((part) => Number.parseInt(part, 10) || 0);
  const partsB = normalizeVersion(b)
    .split(".")
    .map((part) => Number.parseInt(part, 10) || 0);

  const length = Math.max(partsA.length, partsB.length, 3);
  for (let i = 0; i < length; i += 1) {
    const valA = partsA[i] ?? 0;
    const valB = partsB[i] ?? 0;
    if (valA > valB) return 1;
    if (valA < valB) return -1;
  }
  return 0;
}

export async function pingGithubReleases(
  externalSignal?: AbortSignal
): Promise<UpdateCheckResult> {
  const controller = new AbortController();
  const timeoutId = window.setTimeout(() => controller.abort(), 8000);

  const onExternalAbort = () => controller.abort();
  if (externalSignal) {
    if (externalSignal.aborted) {
      controller.abort();
    } else {
      externalSignal.addEventListener("abort", onExternalAbort);
    }
  }

  const startedAt = performance.now();
  const headers: HeadersInit = {
    Accept: "application/vnd.github+json",
  };

  try {
    const releaseEndpoint = `https://api.github.com/repos/${GITHUB_OWNER}/${GITHUB_REPO}/releases/latest`;
    const releaseRes = await fetch(releaseEndpoint, {
      method: "GET",
      headers,
      signal: controller.signal,
      cache: "no-store",
    });

    if (releaseRes.ok) {
      const payload = (await releaseRes.json()) as GithubReleaseResponse;
      const latency = Math.max(1, Math.round(performance.now() - startedAt));
      const latestVersion = normalizeVersion(payload.tag_name ?? APP_VERSION);
      const hasNewer = compareSemver(latestVersion, APP_VERSION) > 0;

      return {
        status: hasNewer ? "update_available" : "up_to_date",
        currentVersion: APP_VERSION,
        latestVersion,
        releaseUrl: payload.html_url ?? GITHUB_RELEASES_URL,
        publishedAt: payload.published_at ?? null,
        pingLatencyMs: latency,
        checkedAtIso: new Date().toISOString(),
        errorMessage: null,
      };
    }

    // Fallback to tags when the repository has not published a GitHub Release yet
    if (releaseRes.status === 404) {
      const tagsEndpoint = `https://api.github.com/repos/${GITHUB_OWNER}/${GITHUB_REPO}/tags?per_page=1`;
      const tagsRes = await fetch(tagsEndpoint, {
        method: "GET",
        headers,
        signal: controller.signal,
        cache: "no-store",
      });

      if (tagsRes.ok) {
        const tags = (await tagsRes.json()) as GithubTagResponse[];
        const latency = Math.max(1, Math.round(performance.now() - startedAt));
        const firstTag = tags[0]?.name;

        if (!firstTag) {
          return {
            status: "up_to_date",
            currentVersion: APP_VERSION,
            latestVersion: APP_VERSION,
            releaseUrl: GITHUB_RELEASES_URL,
            publishedAt: null,
            pingLatencyMs: latency,
            checkedAtIso: new Date().toISOString(),
            errorMessage: null,
          };
        }

        const latestVersion = normalizeVersion(firstTag);
        const hasNewer = compareSemver(latestVersion, APP_VERSION) > 0;

        return {
          status: hasNewer ? "update_available" : "up_to_date",
          currentVersion: APP_VERSION,
          latestVersion,
          releaseUrl: `${GITHUB_REPO_URL}/releases/tag/${encodeURIComponent(firstTag)}`,
          publishedAt: null,
          pingLatencyMs: latency,
          checkedAtIso: new Date().toISOString(),
          errorMessage: null,
        };
      }
    }

    throw new Error(`HTTP ${releaseRes.status}`);
  } catch (err) {
    const latency = Math.max(1, Math.round(performance.now() - startedAt));
    const message =
      err instanceof Error ? err.message : "Failed to reach GitHub API";

    return {
      status: "error",
      currentVersion: APP_VERSION,
      latestVersion: APP_VERSION,
      releaseUrl: GITHUB_RELEASES_URL,
      publishedAt: null,
      pingLatencyMs: latency,
      checkedAtIso: new Date().toISOString(),
      errorMessage: message,
    };
  } finally {
    window.clearTimeout(timeoutId);
    if (externalSignal) {
      externalSignal.removeEventListener("abort", onExternalAbort);
    }
  }
}
