import React, { useCallback, useEffect, useMemo, useState } from "react";
import type {
  BatScriptMode,
  NavTabId,
  PcBoostModeId,
  TweakCategory,
  TweaksPendingAction,
  Win32HardwareSnapshot,
} from "./types/bitshift";
import { SYSTEM_TWEAKS } from "./data/tweaks";
import { EMPTY_WIN32_SNAPSHOT } from "./data/hardwareSpecs";
import { generateHardwareReportText } from "./services/hardwareReportService";
import { KOFI_CONFIG } from "./services/kofiService";
import { subscribeWin32Telemetry, syncHostSettings } from "./services/win32TelemetryBridge";
import { copyToClipboard, downloadTextFile } from "./utils/clipboard";
import { useScheduledTimers } from "./hooks/useScheduledTimers";
import { useAppSettings } from "./hooks/useAppSettings";
import { useUiPreferences } from "./hooks/useUiPreferences";
import { useTweakSelection } from "./hooks/useTweakSelection";
import { usePcBoostActions } from "./hooks/usePcBoostActions";
import { useSystemTray } from "./hooks/useSystemTray";
import { useBatchRunner } from "./hooks/useBatchRunner";
import { useUpdateChecker } from "./hooks/useUpdateChecker";
import { TitleBar } from "./components/layout/TitleBar";
import { Sidebar } from "./components/layout/Sidebar";
import { BottomSummaryBar } from "./components/layout/BottomSummaryBar";
import { SystemTrayOverlay } from "./components/tray/SystemTrayOverlay";
import { AccentColorModal } from "./components/modals/AccentColorModal";
import { UacModal } from "./components/modals/UacModal";
import { KofiSupportModal } from "./components/modals/KofiSupportModal";
import { TweaksActionConfirmModal } from "./components/modals/TweaksActionConfirmModal";
import { OverviewView } from "./features/overview/OverviewView";
import { PcBoostView } from "./features/pcboost/PcBoostView";
import { TweaksView } from "./features/tweaks/TweaksView";
import { SettingsView } from "./features/settings/SettingsView";
import { AboutView } from "./features/about/AboutView";
import { SearchResultsView } from "./features/search/SearchResultsView";

export function App() {
  const [activeNavId, setActiveNavId] = useState<NavTabId>("overview");
  const [currentCategory, setCurrentCategory] = useState<TweakCategory>("privacy");
  const [scriptMode, setScriptMode] = useState<BatScriptMode>("apply");
  const [searchQuery, setSearchQuery] = useState<string>("");

  // Persisted UI Preferences (Language, Theme, Accent Color)
  const {
    language,
    setLanguage,
    isDarkMode,
    toggleDarkMode,
    activeThemeId,
    setActiveThemeId,
    activeTheme,
    resetUiPreferences,
    t,
  } = useUiPreferences();

  // Live Win32 / WMI Telemetry Snapshot & Host Health
  const [hardwareSpecs, setHardwareSpecs] = useState<Win32HardwareSnapshot>(
    () => EMPTY_WIN32_SNAPSHOT
  );
  const [hostPowerMode, setHostPowerMode] = useState<PcBoostModeId | undefined>(undefined);
  const [isAdminMode, setIsAdminMode] = useState<boolean>(true);

  useEffect(() => {
    return subscribeWin32Telemetry(setHardwareSpecs, (health) => {
      setIsAdminMode(health.isAdmin);
      if (health.activePowerMode) {
        setHostPowerMode(health.activePowerMode);
      }
    });
  }, []);

  useEffect(() => {
    syncHostSettings({ language, isDarkMode });
  }, [language, isDarkMode]);

  // Deterministic Timers & Persisted Tray Settings
  const { scheduleTimeout } = useScheduledTimers();
  const { appSettings, updateSettings, resetSettings } = useAppSettings();
  const { updateState, checkForUpdates } = useUpdateChecker({
    autoCheckOnStartup: appSettings.autoCheckUpdatesOnStartup,
  });

  // Modals State
  const [showColorModal, setShowColorModal] = useState<boolean>(false);
  const [showUacModal, setShowUacModal] = useState<boolean>(false);
  const [showKofiModal, setShowKofiModal] = useState<boolean>(false);
  const [pendingTweaksAction, setPendingTweaksAction] =
    useState<TweaksPendingAction | null>(null);

  // Domain Hooks
  const {
    selectedTweakIds,
    selectedTweaks,
    generatedBatScript,
    generatedUndoBatScript,
    toggleTweak,
    selectRecommendedInCategory,
    selectAllInCategory,
    clearAll,
  } = useTweakSelection();

  const pcBoost = usePcBoostActions({
    language,
    hostConnected: hardwareSpecs.connected,
    initialPowerMode: hostPowerMode,
    scheduleTimeout,
  });

  // Feedback Flags
  const [copiedSpecsReport, setCopiedSpecsReport] = useState<boolean>(false);
  const [copiedScript, setCopiedScript] = useState<boolean>(false);
  const [copiedKofi, setCopiedKofi] = useState<boolean>(false);

  // Search Filtering
  const searchResults = useMemo(() => {
    if (!searchQuery.trim()) return [];
    const query = searchQuery.toLowerCase();
    return SYSTEM_TWEAKS.filter((tweak) => {
      const title = (t(`${tweak.key}.title`) || tweak.title).toLowerCase();
      const desc = (t(`${tweak.key}.desc`) || tweak.desc).toLowerCase();
      return (
        title.includes(query) ||
        desc.includes(query) ||
        tweak.commands.join(" ").toLowerCase().includes(query)
      );
    });
  }, [searchQuery, t]);

  // Clipboard & Export Handlers
  const handleCopySpecs = useCallback(async () => {
    const report = generateHardwareReportText(hardwareSpecs, language, t);
    const ok = await copyToClipboard(report);
    if (ok) {
      setCopiedSpecsReport(true);
      scheduleTimeout(() => setCopiedSpecsReport(false), 2000);
    }
  }, [hardwareSpecs, language, t, scheduleTimeout]);

  const handleExportSpecs = useCallback(() => {
    const report = generateHardwareReportText(hardwareSpecs, language, t);
    downloadTextFile(
      `Bitshift_Hardware_Specs_${new Date().toISOString().slice(0, 10)}.txt`,
      report
    );
  }, [hardwareSpecs, language, t]);

  const handleCopyScript = useCallback(
    async (scriptText: string = generatedBatScript) => {
      const ok = await copyToClipboard(scriptText);
      if (ok) {
        setCopiedScript(true);
        scheduleTimeout(() => setCopiedScript(false), 2000);
      }
    },
    [generatedBatScript, scheduleTimeout]
  );

  const handleDownloadBat = useCallback(
    (
      scriptText: string = generatedBatScript,
      fileName: string = "bitshift_win11_debloat.bat"
    ) => {
      downloadTextFile(fileName, scriptText);
    },
    [generatedBatScript]
  );

  const handleCopyKofi = useCallback(async () => {
    const ok = await copyToClipboard(KOFI_CONFIG.url);
    if (ok) {
      setCopiedKofi(true);
      scheduleTimeout(() => setCopiedKofi(false), 2500);
    }
  }, [scheduleTimeout]);

  const handleBeforeBatchExecute = useCallback((mode: BatScriptMode) => {
    setActiveNavId("tweaks");
    setCurrentCategory("batch");
    setScriptMode(mode);
    setSearchQuery("");
  }, []);

  const { isExecuting, execCompleted, lastExecMode, terminalLogs, runOptimization } =
    useBatchRunner({
      isAdminMode,
      generatedBatScript,
      generatedUndoBatScript,
      selectedTweaks,
      onBeforeExecute: handleBeforeBatchExecute,
      t,
    });

  const handleConfirmTweaksAction = useCallback(
    (action: TweaksPendingAction) => {
      setPendingTweaksAction(null);
      switch (action.type) {
        case "recommend_category":
          selectRecommendedInCategory(action.category);
          break;
        case "select_all_category":
          selectAllInCategory(action.category);
          break;
        case "clear_all":
          clearAll();
          break;
        case "open_undo":
          setActiveNavId("tweaks");
          setCurrentCategory("batch");
          setScriptMode("undo");
          setSearchQuery("");
          break;
        case "view_bat":
          setActiveNavId("tweaks");
          setCurrentCategory("batch");
          setScriptMode("apply");
          setSearchQuery("");
          break;
        case "copy_script":
          void handleCopyScript(action.scriptText);
          break;
        case "download_bat":
          handleDownloadBat(action.scriptText, action.fileName);
          break;
        case "run_apply":
          runOptimization("apply");
          break;
        case "run_undo":
          runOptimization("undo");
          break;
      }
    },
    [
      selectRecommendedInCategory,
      selectAllInCategory,
      clearAll,
      handleCopyScript,
      handleDownloadBat,
      runOptimization,
    ]
  );

  const handleResetAllSettings = useCallback(() => {
    resetSettings();
    resetUiPreferences();
  }, [resetSettings, resetUiPreferences]);

  const pendingActionCategory =
    pendingTweaksAction && "category" in pendingTweaksAction
      ? pendingTweaksAction.category
      : currentCategory;
  const pendingCategoryTweaks = useMemo(
    () => SYSTEM_TWEAKS.filter((tw) => tw.category === pendingActionCategory),
    [pendingActionCategory]
  );
  const pendingCategoryRecommendedCount = useMemo(
    () => pendingCategoryTweaks.filter((tw) => tw.recommended).length,
    [pendingCategoryTweaks]
  );

  const {
    windowState,
    showTrayBalloon,
    trayToastMessage,
    minimizeWindow,
    testMinimizeToTray,
    restoreFromTray,
    cleanRamFromTray,
    exitFromTray,
    dismissBalloon,
  } = useSystemTray({
    appSettings,
    updateSettings,
    scheduleTimeout,
    onCleanRam: pcBoost.cleanRam,
    t,
  });

  return (
    <div
      className={`min-h-screen flex flex-col select-none font-sans transition-colors duration-200 ${
        isDarkMode ? "bg-[#0a0a0f] text-zinc-100" : "bg-[#f3f4f6] text-zinc-900"
      }`}
    >
      {windowState === "normal" ? (
        <>
          <TitleBar
            language={language}
            onChangeLanguage={setLanguage}
            isDarkMode={isDarkMode}
            onToggleDarkMode={toggleDarkMode}
            isAdminMode={isAdminMode}
            onOpenUacModal={() => setShowUacModal(true)}
            onOpenColorModal={() => setShowColorModal(true)}
            onMinimize={minimizeWindow}
            onClose={exitFromTray}
            searchQuery={searchQuery}
            onChangeSearch={setSearchQuery}
            activeTheme={activeTheme}
            t={t}
          />

          <div className="flex flex-1 overflow-hidden">
            <Sidebar
              activeNavId={activeNavId}
              isSearchActive={searchQuery.trim().length > 0}
              isDarkMode={isDarkMode}
              activeTheme={activeTheme}
              onSelectNav={(id) => {
                setActiveNavId(id);
                setSearchQuery("");
              }}
              updateState={updateState}
              onCheckUpdates={() => {
                void checkForUpdates();
              }}
              onOpenKofiModal={() => setShowKofiModal(true)}
              t={t}
            />

            <main
              className={`flex-1 overflow-y-auto flex flex-col justify-between ${
                isDarkMode ? "bg-[#0e0e14]" : "bg-[#f6f7f9]"
              }`}
            >
              <div className="p-6 max-w-6xl w-full mx-auto space-y-6">
                {searchQuery.trim().length > 0 ? (
                  <SearchResultsView
                    searchQuery={searchQuery}
                    results={searchResults}
                    selectedTweakIds={selectedTweakIds}
                    onToggleTweak={toggleTweak}
                    onClearSearch={() => setSearchQuery("")}
                    isDarkMode={isDarkMode}
                    activeTheme={activeTheme}
                    t={t}
                  />
                ) : activeNavId === "overview" ? (
                  <OverviewView
                    hardwareSpecs={hardwareSpecs}
                    copiedSpecsReport={copiedSpecsReport}
                    isDarkMode={isDarkMode}
                    onCopySpecs={handleCopySpecs}
                    onExportSpecs={handleExportSpecs}
                    t={t}
                  />
                ) : activeNavId === "pcboost" ? (
                  <PcBoostView
                    isDarkMode={isDarkMode}
                    activeTheme={activeTheme}
                    subTab={pcBoost.pcBoostSubTab}
                    onChangeSubTab={pcBoost.setPcBoostSubTab}
                    activeMode={pcBoost.activeBoostMode}
                    modeResult={pcBoost.boostModeResult}
                    onDismissModeResult={pcBoost.dismissBoostModeResult}
                    onSelectMode={pcBoost.selectBoostMode}
                    cleanerSelection={pcBoost.cleanerSelection}
                    onToggleCleanerItem={pcBoost.toggleCleanerItem}
                    unusedDaysThreshold={pcBoost.unusedDaysThreshold}
                    onChangeUnusedDays={pcBoost.setUnusedDaysThreshold}
                    cleanerScannedSizesMb={pcBoost.cleanerScannedSizesMb}
                    isCleaningSystem={pcBoost.isCleaningSystem}
                    systemCleanResult={pcBoost.systemCleanResult}
                    onDismissSystemCleanResult={pcBoost.dismissSystemCleanResult}
                    onCleanSystem={pcBoost.cleanSystem}
                    ramSnapshot={hardwareSpecs.ram}
                    isCleaningRam={pcBoost.isCleaningRam}
                    ramCleanResult={pcBoost.ramCleanResult}
                    onDismissRamCleanResult={pcBoost.dismissRamCleanResult}
                    onCleanRam={pcBoost.cleanRam}
                    t={t}
                  />
                ) : activeNavId === "tweaks" ? (
                  <TweaksView
                    currentCategory={currentCategory}
                    onSelectCategory={setCurrentCategory}
                    scriptMode={scriptMode}
                    onChangeScriptMode={setScriptMode}
                    selectedTweakIds={selectedTweakIds}
                    onToggleTweak={toggleTweak}
                    generatedBatScript={generatedBatScript}
                    generatedUndoBatScript={generatedUndoBatScript}
                    copiedScript={copiedScript}
                    onRequestAction={setPendingTweaksAction}
                    isExecuting={isExecuting}
                    execCompleted={execCompleted}
                    lastExecMode={lastExecMode}
                    terminalLogs={terminalLogs}
                    isDarkMode={isDarkMode}
                    activeTheme={activeTheme}
                    t={t}
                  />
                ) : activeNavId === "settings" ? (
                  <SettingsView
                    settings={appSettings}
                    onUpdateSettings={updateSettings}
                    onResetSettings={handleResetAllSettings}
                    onTestMinimizeToTray={testMinimizeToTray}
                    language={language}
                    onChangeLanguage={setLanguage}
                    isDarkMode={isDarkMode}
                    onToggleDarkMode={toggleDarkMode}
                    activeTheme={activeTheme}
                    onOpenColorModal={() => setShowColorModal(true)}
                    t={t}
                  />
                ) : (
                  <AboutView
                    osEdition={hardwareSpecs.host.osEdition}
                    isAdminMode={isAdminMode}
                    copiedKofi={copiedKofi}
                    onCopyKofi={handleCopyKofi}
                    isDarkMode={isDarkMode}
                    t={t}
                  />
                )}
              </div>

              {activeNavId === "tweaks" && (
                <BottomSummaryBar
                  totalActiveCount={selectedTweakIds.size}
                  selectedTweaksCount={selectedTweakIds.size}
                  isExecuting={isExecuting}
                  isDarkMode={isDarkMode}
                  activeTheme={activeTheme}
                  onViewBatch={() => setPendingTweaksAction({ type: "view_bat" })}
                  onDownloadBat={() =>
                    setPendingTweaksAction({
                      type: "download_bat",
                      scriptText: generatedBatScript,
                      fileName: "bitshift_win11_debloat.bat",
                      mode: "apply",
                    })
                  }
                  onRunOptimization={() => {
                    if (selectedTweakIds.size > 0) {
                      setPendingTweaksAction({ type: "run_apply" });
                    }
                  }}
                  t={t}
                />
              )}
            </main>
          </div>
        </>
      ) : (
        <SystemTrayOverlay
          windowState={windowState}
          showBalloon={showTrayBalloon}
          trayToastMessage={trayToastMessage}
          isCleaningRam={pcBoost.isCleaningRam}
          isDarkMode={isDarkMode}
          activeTheme={activeTheme}
          onDismissBalloon={dismissBalloon}
          onRestore={restoreFromTray}
          onCleanRam={cleanRamFromTray}
          onExit={exitFromTray}
          onReopenFromExit={restoreFromTray}
          t={t}
        />
      )}

      <AccentColorModal
        isOpen={showColorModal}
        onClose={() => setShowColorModal(false)}
        activeThemeId={activeThemeId}
        onSelectTheme={setActiveThemeId}
        isDarkMode={isDarkMode}
        t={t}
      />

      <UacModal
        isOpen={showUacModal}
        onClose={() => setShowUacModal(false)}
        isAdminMode={isAdminMode}
        onToggleAdminMode={() => setIsAdminMode((prev) => !prev)}
        isDarkMode={isDarkMode}
        activeTheme={activeTheme}
        t={t}
      />

      <KofiSupportModal
        isOpen={showKofiModal}
        onClose={() => setShowKofiModal(false)}
        copiedKofi={copiedKofi}
        onCopyKofi={handleCopyKofi}
        isDarkMode={isDarkMode}
        t={t}
      />

      <TweaksActionConfirmModal
        action={pendingTweaksAction}
        selectedCount={selectedTweakIds.size}
        categoryTotalCount={pendingCategoryTweaks.length}
        categoryRecommendedCount={pendingCategoryRecommendedCount}
        isExecuting={isExecuting}
        onClose={() => setPendingTweaksAction(null)}
        onConfirm={handleConfirmTweaksAction}
        isDarkMode={isDarkMode}
        activeTheme={activeTheme}
        t={t}
      />
    </div>
  );
}

export default App;
