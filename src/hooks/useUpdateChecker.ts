import { useCallback, useEffect, useRef, useState } from "react";
import {
  APP_VERSION,
  GITHUB_RELEASES_URL,
  pingGithubReleases,
  type UpdateCheckResult,
} from "../services/githubUpdateService";

const AUTO_PING_INTERVAL_MS = 15 * 60 * 1000;

const INITIAL_UPDATE_STATE: UpdateCheckResult = {
  status: "idle",
  currentVersion: APP_VERSION,
  latestVersion: APP_VERSION,
  releaseUrl: GITHUB_RELEASES_URL,
  publishedAt: null,
  pingLatencyMs: null,
  checkedAtIso: null,
  errorMessage: null,
};

interface UseUpdateCheckerOptions {
  autoCheckOnStartup: boolean;
}

export function useUpdateChecker({ autoCheckOnStartup }: UseUpdateCheckerOptions) {
  const [updateState, setUpdateState] =
    useState<UpdateCheckResult>(INITIAL_UPDATE_STATE);
  const activeAbortRef = useRef<AbortController | null>(null);
  const isMountedRef = useRef<boolean>(true);

  const checkForUpdates = useCallback(async () => {
    activeAbortRef.current?.abort();
    const controller = new AbortController();
    activeAbortRef.current = controller;

    setUpdateState((prev) => ({
      ...prev,
      status: "checking",
      errorMessage: null,
    }));

    const result = await pingGithubReleases(controller.signal);

    if (!isMountedRef.current || controller.signal.aborted) {
      return;
    }

    setUpdateState(result);
  }, []);

  useEffect(() => {
    isMountedRef.current = true;
    if (!autoCheckOnStartup) {
      return () => {
        isMountedRef.current = false;
        activeAbortRef.current?.abort();
      };
    }

    void checkForUpdates();
    const intervalId = window.setInterval(() => {
      void checkForUpdates();
    }, AUTO_PING_INTERVAL_MS);

    return () => {
      isMountedRef.current = false;
      activeAbortRef.current?.abort();
      window.clearInterval(intervalId);
    };
  }, [autoCheckOnStartup, checkForUpdates]);

  return {
    updateState,
    checkForUpdates,
  };
}
