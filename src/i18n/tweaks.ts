import type { TranslationDictionary } from "./types";

export const TWEAKS_TRANSLATIONS: TranslationDictionary = {
  "cat.privacy.label": { pt: "Privacidade & Telemetria", en: "Privacy & Telemetry" },
  "cat.privacy.desc": {
    pt: "Configura diretivas de telemetria e serviços de diagnóstico do Windows 11.",
    en: "Configures Windows 11 telemetry policies and diagnostic services.",
  },
  "cat.ai.label": { pt: "IA, Copilot & Recall", en: "AI, Copilot & Recall" },
  "cat.ai.desc": {
    pt: "Desativa as diretivas de execução do Copilot, o arquivamento de capturas de tela do Recall e overlays contextuais.",
    en: "Disables Copilot execution policies, Recall screenshot archiving, and contextual overlays.",
  },
  "cat.appearance.label": { pt: "Aparência & Interface", en: "Appearance & Interface" },
  "cat.appearance.desc": {
    pt: "Ajusta parâmetros de registro para o tema escuro, restaura o menu de contexto clássico e remove tempos de atraso de janelas.",
    en: "Adjusts registry parameters for dark theme, restores classic context menu, and removes window delay timers.",
  },
  "cat.system.label": { pt: "Sistema & Recursos", en: "System & Resources" },
  "cat.system.desc": {
    pt: "Configura o plano de energia High Performance, define resposta 1:1 no cursor do mouse e ativa rotinas de descarte de temporários.",
    en: "Configures the High Performance power scheme, sets 1:1 mouse cursor response, and activates temp file disposal routines.",
  },
  "cat.update.label": { pt: "Windows Update", en: "Windows Update" },
  "cat.update.desc": {
    pt: "Impede reinicializações automáticas com usuários conectados e bloqueia a substituição de drivers de terceiros pelo Windows Update.",
    en: "Prevents automatic reboots while users are logged in and blocks third-party driver overwrites via Windows Update.",
  },
  "cat.explorer.label": { pt: "Explorador de Arquivos", en: "File Explorer" },
  "cat.explorer.desc": {
    pt: "Torna visíveis as extensões e arquivos ocultos e direciona a inicialização do Explorador para Este Computador.",
    en: "Makes file extensions and hidden files visible and points Explorer startup to This PC.",
  },
  "cat.start.label": { pt: "Menu Iniciar & Pesquisa", en: "Start Menu & Search" },
  "cat.start.desc": {
    pt: "Remove a consulta remota pelo Bing do menu Iniciar e bloqueia a exibição de sugestões de aplicativos patrocinados.",
    en: "Removes remote Bing queries from the Start menu and blocks the display of sponsored application suggestions.",
  },
  "cat.taskbar.label": { pt: "Barra de Tarefas & Widgets", en: "Taskbar & Widgets" },
  "cat.taskbar.desc": {
    pt: "Desativa o feed de widgets, oculta o botão de chat pessoal e compacta a caixa de pesquisa.",
    en: "Disables the widgets feed, hides the personal chat button, and compacts the search box.",
  },
  "cat.batch.label": { pt: "Scripts .BAT", en: "Batch Scripts (.bat)" },
  "cat.batch.desc": {
    pt: "Revise o script em lote consolidado com todos os comandos de registro selecionados, execute diretamente no Windows ou baixe o arquivo .bat.",
    en: "Review the consolidated batch script with all selected registry commands, run directly in Windows, or download the .bat file.",
  },

  "tweaks.btn_recommended": { pt: "Recomendados", en: "Recommended" },
  "tweaks.btn_select_all": { pt: "Marcar Todos", en: "Select All" },
  "tweaks.btn_clear": { pt: "Desmarcar Todos", en: "Uncheck All" },
  "tweaks.btn_undo_bat": { pt: "Reverter (Undo .BAT)", en: "Undo (.BAT)" },
  "tweaks.btn_run_windows": { pt: "Executar no Windows", en: "Run on Windows" },
  "tweaks.btn_run_undo": { pt: "Executar Reversão", en: "Run Restore" },
  "tweaks.btn_applying": { pt: "Aplicando...", en: "Applying..." },
  "tweaks.btn_reverting": { pt: "Revertendo...", en: "Reverting..." },
  "tweaks.mode_apply": { pt: "Aplicar (.BAT)", en: "Apply (.BAT)" },
  "tweaks.mode_undo": { pt: "Reverter / Undo (.BAT)", en: "Revert / Undo (.BAT)" },
  "tweaks.undo_banner_hint": {
    pt: "Modo Undo ativo: este script reverte apenas os ajustes atualmente selecionados para o padrão original do Windows.",
    en: "Undo mode active: this script reverts only the currently selected tweaks back to Windows defaults.",
  },
  "tweaks.undo_modal_title": {
    pt: "Confirmar Reversão de Registro",
    en: "Confirm Registry Restore",
  },
  "tweaks.undo_modal_subtitle": {
    pt: "Restauração via script reverso (.BAT)",
    en: "Restore via reverse (.BAT) script",
  },
  "tweaks.undo_modal_desc": {
    pt: "Esta ação executará os comandos reversos para restaurar chaves de registro e serviços padrão dos ajustes selecionados.",
    en: "This action will execute reverse commands to restore default registry keys and services for the selected tweaks.",
  },
  "tweaks.undo_modal_count": {
    pt: "Ajustes selecionados para reversão:",
    en: "Selected tweaks to restore:",
  },
  "tweaks.undo_modal_confirm": {
    pt: "Sim, Reverter Selecionados",
    en: "Yes, Revert Selected",
  },
  "tweaks.confirm_label_category": {
    pt: "Categoria:",
    en: "Category:",
  },
  "tweaks.confirm_label_count": {
    pt: "Ajustes afetados:",
    en: "Affected tweaks:",
  },
  "tweaks.confirm_label_file": {
    pt: "Arquivo alvo:",
    en: "Target file:",
  },
  "tweaks.confirm_label_selected": {
    pt: "Ajustes selecionados:",
    en: "Selected tweaks:",
  },
  "tweaks.confirm_recommend_title": {
    pt: "Aplicar Seleção Recomendada",
    en: "Apply Recommended Selection",
  },
  "tweaks.confirm_recommend_subtitle": {
    pt: "Ajuste rápido de seleção por categoria",
    en: "Quick per-category selection preset",
  },
  "tweaks.confirm_recommend_desc": {
    pt: "Deseja marcar apenas os ajustes recomendados desta categoria e desmarcar os opcionais?",
    en: "Do you want to select only the recommended tweaks in this category and clear optional ones?",
  },
  "tweaks.confirm_recommend_btn": {
    pt: "Aplicar Recomendados",
    en: "Apply Recommended",
  },
  "tweaks.confirm_select_all_title": {
    pt: "Marcar Todos os Ajustes",
    en: "Select All Tweaks",
  },
  "tweaks.confirm_select_all_subtitle": {
    pt: "Seleção completa da categoria",
    en: "Full category selection",
  },
  "tweaks.confirm_select_all_desc": {
    pt: "Deseja incluir todos os ajustes desta categoria no script de otimização?",
    en: "Do you want to include all tweaks in this category in the optimization script?",
  },
  "tweaks.confirm_select_all_btn": {
    pt: "Marcar Todos",
    en: "Select All",
  },
  "tweaks.confirm_clear_title": {
    pt: "Desmarcar Todos os Ajustes",
    en: "Uncheck All Tweaks",
  },
  "tweaks.confirm_clear_subtitle": {
    pt: "Remoção de toda a seleção atual",
    en: "Clear entire current selection",
  },
  "tweaks.confirm_clear_desc": {
    pt: "Deseja desmarcar todos os ajustes selecionados em todas as categorias?",
    en: "Do you want to uncheck all selected tweaks across every category?",
  },
  "tweaks.confirm_clear_btn": {
    pt: "Sim, Desmarcar Todos",
    en: "Yes, Uncheck All",
  },
  "tweaks.confirm_open_undo_title": {
    pt: "Abrir Script Reverso (Undo .BAT)",
    en: "Open Reverse Script (Undo .BAT)",
  },
  "tweaks.confirm_open_undo_subtitle": {
    pt: "Pré-visualização de restauração do registro",
    en: "Registry restoration preview",
  },
  "tweaks.confirm_open_undo_desc": {
    pt: "Deseja ir para a aba de Scripts .BAT no modo de reversão para revisar ou baixar os comandos originais do Windows?",
    en: "Do you want to open the Batch Scripts tab in undo mode to review or download Windows default restore commands?",
  },
  "tweaks.confirm_open_undo_btn": {
    pt: "Abrir Undo (.BAT)",
    en: "Open Undo (.BAT)",
  },
  "tweaks.confirm_view_bat_title": {
    pt: "Visualizar Código .BAT",
    en: "View .BAT Script",
  },
  "tweaks.confirm_view_bat_subtitle": {
    pt: "Consolidado dos ajustes selecionados",
    en: "Consolidated selected tweaks",
  },
  "tweaks.confirm_view_bat_desc": {
    pt: "Deseja abrir a guia Scripts .BAT para inspecionar os comandos gerados antes de executar ou exportar?",
    en: "Do you want to open the Batch Scripts tab to inspect generated commands before running or exporting?",
  },
  "tweaks.confirm_view_bat_btn": {
    pt: "Ver Código .BAT",
    en: "View .BAT Code",
  },
  "tweaks.confirm_copy_title": {
    pt: "Copiar Script .BAT",
    en: "Copy .BAT Script",
  },
  "tweaks.confirm_copy_subtitle": {
    pt: "Área de transferência do sistema",
    en: "System clipboard",
  },
  "tweaks.confirm_copy_desc": {
    pt: "Deseja copiar o conteúdo completo do script gerado para a área de transferência?",
    en: "Do you want to copy the full generated script content to the clipboard?",
  },
  "tweaks.confirm_copy_btn": {
    pt: "Copiar Script",
    en: "Copy Script",
  },
  "tweaks.confirm_download_title": {
    pt: "Baixar Arquivo .BAT",
    en: "Download .BAT File",
  },
  "tweaks.confirm_download_subtitle": {
    pt: "Exportação standalone para Windows",
    en: "Standalone Windows export",
  },
  "tweaks.confirm_download_desc": {
    pt: "Deseja fazer o download do arquivo .bat contendo os comandos selecionados?",
    en: "Do you want to download the .bat file containing the selected commands?",
  },
  "tweaks.confirm_download_btn": {
    pt: "Baixar Arquivo",
    en: "Download File",
  },
  "tweaks.confirm_run_apply_title": {
    pt: "Confirmar Execução no Windows",
    en: "Confirm Windows Execution",
  },
  "tweaks.confirm_run_apply_subtitle": {
    pt: "Aplicação de diretivas de registro e serviços",
    en: "Apply registry policies and services",
  },
  "tweaks.confirm_run_apply_desc": {
    pt: "Um Ponto de Restauração do Windows será criado automaticamente antes de executar as alterações de registro e serviços selecionadas. Deseja prosseguir?",
    en: "A Windows System Restore Point will be automatically created before executing the selected registry and service changes. Do you want to proceed?",
  },
  "tweaks.confirm_run_apply_btn": {
    pt: "Sim, Executar Agora",
    en: "Yes, Run Now",
  },
  "tweaks.terminal_title": {
    pt: "Prompt de Comando do Bitshift (cmd.exe elevado)",
    en: "Bitshift Command Prompt (Elevated cmd.exe)",
  },
  "tweaks.terminal_done": {
    pt: "Otimizações Concluídas com Sucesso",
    en: "Optimizations Completed Successfully",
  },
  "tweaks.terminal_undo_done": {
    pt: "Reversão de Registro Concluída",
    en: "Registry Restore Completed",
  },
  "tweaks.lines_unit": { pt: "linhas", en: "lines" },

  "tweak.priv_diagtrack.title": {
    pt: "Desativar Serviços de Telemetria e Diagnóstico",
    en: "Disable Telemetry and Diagnostic Services",
  },
  "tweak.priv_diagtrack.desc": {
    pt: "Interrompe os serviços DiagTrack e dmwappushservice e define AllowTelemetry=0 em HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection.",
    en: "Stops DiagTrack and dmwappushservice services and sets AllowTelemetry=0 in HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection.",
  },
  "tweak.priv_ad_id.title": {
    pt: "Desativar ID de Publicidade",
    en: "Disable Advertising ID",
  },
  "tweak.priv_ad_id.desc": {
    pt: "Define Enabled=0 em HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo e DisabledByGroupPolicy=1 em HKLM.",
    en: "Sets Enabled=0 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo and DisabledByGroupPolicy=1 in HKLM.",
  },
  "tweak.priv_typing_speech.title": {
    pt: "Desativar Coleta de Entrada de Texto e Voz",
    en: "Disable Text and Speech Input Collection",
  },
  "tweak.priv_typing_speech.desc": {
    pt: "Ativa RestrictImplicitInkCollection e RestrictImplicitTextCollection em HKCU\\Software\\Microsoft\\InputPersonalization.",
    en: "Enables RestrictImplicitInkCollection and RestrictImplicitTextCollection in HKCU\\Software\\Microsoft\\InputPersonalization.",
  },
  "tweak.priv_edge_telemetry.title": {
    pt: "Desativar Telemetria do Microsoft Edge",
    en: "Disable Microsoft Edge Telemetry",
  },
  "tweak.priv_edge_telemetry.desc": {
    pt: "Define MetricsReportingEnabled=0 e SendSiteInfoToImproveServices=0 nas diretivas do navegador Microsoft Edge.",
    en: "Sets MetricsReportingEnabled=0 and SendSiteInfoToImproveServices=0 in Microsoft Edge browser policies.",
  },
  "tweak.priv_location.title": {
    pt: "Desativar Sensores e Serviço de Localização",
    en: "Disable Location Sensors and Service",
  },
  "tweak.priv_location.desc": {
    pt: "Define DisableLocation=1 nas diretivas de sensores e localização em HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\LocationAndSensors.",
    en: "Sets DisableLocation=1 in sensors and location policies in HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\LocationAndSensors.",
  },
  "tweak.ai_copilot.title": {
    pt: "Desativar Execução do Windows Copilot",
    en: "Disable Windows Copilot Execution",
  },
  "tweak.ai_copilot.desc": {
    pt: "Define TurnOffWindowsCopilot=1 em HKCU e HKLM e ShowCopilotButton=0 na chave Explorer\\Advanced.",
    en: "Sets TurnOffWindowsCopilot=1 in HKCU and HKLM and ShowCopilotButton=0 in Explorer\\Advanced key.",
  },
  "tweak.ai_recall.title": {
    pt: "Desativar Snapshots do Windows Recall",
    en: "Disable Windows Recall Snapshots",
  },
  "tweak.ai_recall.desc": {
    pt: "Define DisableAIDataAnalysis=1 e TurnOffSavingSnapshots=1 em HKLM e HKCU sob Policies\\Microsoft\\Windows\\WindowsAI.",
    en: "Sets DisableAIDataAnalysis=1 and TurnOffSavingSnapshots=1 in HKLM and HKCU under Policies\\Microsoft\\Windows\\WindowsAI.",
  },
  "tweak.ai_click_to_do.title": {
    pt: "Desativar Ações Contextuais Click To Do",
    en: "Disable Click To Do Contextual Actions",
  },
  "tweak.ai_click_to_do.desc": {
    pt: "Define ClickToDoEnabled=0 na chave Explorer\\Advanced para desativar o overlay de ações contextuais sobre imagens.",
    en: "Sets ClickToDoEnabled=0 in Explorer\\Advanced key to disable contextual action overlays over images.",
  },
  "tweak.ai_edge_copilot.title": {
    pt: "Desativar Barra Lateral de IA no Microsoft Edge",
    en: "Disable AI Sidebar in Microsoft Edge",
  },
  "tweak.ai_edge_copilot.desc": {
    pt: "Define StandaloneHubsSidebarEnabled=0 e CopilotCDPPageContext=0 nas diretivas administrativas do Edge.",
    en: "Sets StandaloneHubsSidebarEnabled=0 and CopilotCDPPageContext=0 in Edge administrative policies.",
  },
  "tweak.app_dark_mode.title": {
    pt: "Ativar Tema Escuro no Sistema e Aplicativos",
    en: "Enable Dark Theme for System and Applications",
  },
  "tweak.app_dark_mode.desc": {
    pt: "Define AppsUseLightTheme=0 e SystemUsesLightTheme=0 em HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize.",
    en: "Sets AppsUseLightTheme=0 and SystemUsesLightTheme=0 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize.",
  },
  "tweak.app_classic_context.title": {
    pt: "Restaurar Menu de Contexto Clássico",
    en: "Restore Classic Context Menu",
  },
  "tweak.app_classic_context.desc": {
    pt: "Registra chave InprocServer32 sob HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}.",
    en: "Registers InprocServer32 key under HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}.",
  },
  "tweak.app_anim_speed.title": {
    pt: "Ajustar Atraso de Menus (MenuShowDelay)",
    en: "Adjust Menu Delay (MenuShowDelay)",
  },
  "tweak.app_anim_speed.desc": {
    pt: "Define MenuShowDelay=20 em HKCU\\Control Panel\\Desktop para reduzir o tempo de espera antes da exibição de submenus.",
    en: "Sets MenuShowDelay=20 in HKCU\\Control Panel\\Desktop to reduce the waiting time before displaying submenus.",
  },
  "tweak.app_transparency.title": {
    pt: "Desativar Efeito de Transparência Acrílica",
    en: "Disable Acrylic Transparency Effects",
  },
  "tweak.app_transparency.desc": {
    pt: "Define EnableTransparency=0 em HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize para desativar a composição de desfoque.",
    en: "Sets EnableTransparency=0 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize to disable blur composition.",
  },
  "tweak.sys_ultimate_power.title": {
    pt: "Configurar Plano de Energia de Alto Desempenho",
    en: "Configure High Performance Power Scheme",
  },
  "tweak.sys_ultimate_power.desc": {
    pt: "Duplica e ativa o GUID e9a42b02-d5df-448d-aa00-03f14749eb61 via powercfg, mantendo os estados de frequência do processador em 100%.",
    en: "Duplicates and activates GUID e9a42b02-d5df-448d-aa00-03f14749eb61 via powercfg, maintaining processor frequency states at 100%.",
  },
  "tweak.sys_mouse_accel.title": {
    pt: "Definir Resposta Linear do Cursor (Sem Aceleração)",
    en: "Set Linear Cursor Response (No Acceleration)",
  },
  "tweak.sys_mouse_accel.desc": {
    pt: "Define MouseSpeed=0, MouseThreshold1=0 e MouseThreshold2=0 em HKCU\\Control Panel\\Mouse.",
    en: "Sets MouseSpeed=0, MouseThreshold1=0, and MouseThreshold2=0 in HKCU\\Control Panel\\Mouse.",
  },
  "tweak.sys_fast_startup.title": {
    pt: "Configurar Inicialização Rápida (Hiberboot)",
    en: "Configure Fast Startup (Hiberboot)",
  },
  "tweak.sys_fast_startup.desc": {
    pt: "Define HiberbootEnabled=1 em HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power para salvar a sessão do kernel ao desligar.",
    en: "Sets HiberbootEnabled=1 in HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power to save kernel session state on shutdown.",
  },
  "tweak.sys_game_dvr.title": {
    pt: "Desativar Captura de Fundo do GameDVR",
    en: "Disable GameDVR Background Recording",
  },
  "tweak.sys_game_dvr.desc": {
    pt: "Define AppCaptureEnabled=0 em Windows\\CurrentVersion\\GameDVR e GameDVR_Enabled=0 em System\\GameConfigStore.",
    en: "Sets AppCaptureEnabled=0 in Windows\\CurrentVersion\\GameDVR and GameDVR_Enabled=0 in System\\GameConfigStore.",
  },
  "tweak.sys_disable_sysmain.title": {
    pt: "Desativar Serviço SysMain (Superfetch)",
    en: "Disable SysMain Service (Superfetch)",
  },
  "tweak.sys_disable_sysmain.desc": {
    pt: "Interrompe e desativa o serviço SysMain (sc config SysMain start=disabled). Não recomendado para sistema instalado em HDD mecânico.",
    en: "Stops and disables the SysMain service (sc config SysMain start=disabled). Not recommended when running the OS on a mechanical HDD.",
  },
  "tweak.sys_disable_wsearch.title": {
    pt: "Desativar Indexação do Windows Search (WSearch)",
    en: "Disable Windows Search Indexing (WSearch)",
  },
  "tweak.sys_disable_wsearch.desc": {
    pt: "Interrompe o serviço WSearch e desativa o rastreamento contínuo de conteúdo em segundo plano no disco.",
    en: "Stops the WSearch service and disables continuous background disk content indexing.",
  },
  "tweak.sys_net_throttling.title": {
    pt: "Desativar Limitação de Pacotes de Rede (NetworkThrottlingIndex)",
    en: "Disable Network Packet Throttling (NetworkThrottlingIndex)",
  },
  "tweak.sys_net_throttling.desc": {
    pt: "Define NetworkThrottlingIndex=ffffffff e SystemResponsiveness=0 em HKLM\\...\\Multimedia\\SystemProfile.",
    en: "Sets NetworkThrottlingIndex=ffffffff and SystemResponsiveness=0 in HKLM\\...\\Multimedia\\SystemProfile.",
  },
  "tweak.upd_notify_restart.title": {
    pt: "Bloquear Reinicialização Automática com Sessão Ativa",
    en: "Block Automatic Restart with Active Session",
  },
  "tweak.upd_notify_restart.desc": {
    pt: "Define NoAutoRebootWithLoggedOnUsers=1 e AUOptions=2 em HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU.",
    en: "Sets NoAutoRebootWithLoggedOnUsers=1 and AUOptions=2 in HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU.",
  },
  "tweak.upd_delivery_opt.title": {
    pt: "Desativar Otimização de Entrega P2P",
    en: "Disable Delivery Optimization P2P",
  },
  "tweak.upd_delivery_opt.desc": {
    pt: "Define DODownloadMode=0 em HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization para bloquear uploads para computadores externos.",
    en: "Sets DODownloadMode=0 in HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization to block uploads to external computers.",
  },
  "tweak.upd_driver_exclude.title": {
    pt: "Impedir Substituição de Drivers pelo Windows Update",
    en: "Prevent Driver Overwrite via Windows Update",
  },
  "tweak.upd_driver_exclude.desc": {
    pt: "Define ExcludeWUDriversInQualityUpdate=1 em HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate para preservar drivers oficiais instalados.",
    en: "Sets ExcludeWUDriversInQualityUpdate=1 in HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate to preserve installed vendor drivers.",
  },
  "tweak.exp_show_extensions.title": {
    pt: "Exibir Extensões de Arquivos Conhecidos",
    en: "Show Extensions for Known File Types",
  },
  "tweak.exp_show_extensions.desc": {
    pt: "Define HideFileExt=0 na chave HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced.",
    en: "Sets HideFileExt=0 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced key.",
  },
  "tweak.exp_show_hidden.title": {
    pt: "Exibir Arquivos e Pastas Ocultos",
    en: "Show Hidden Files and Folders",
  },
  "tweak.exp_show_hidden.desc": {
    pt: "Define Hidden=1 na chave HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced.",
    en: "Sets Hidden=1 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced key.",
  },
  "tweak.exp_open_this_pc.title": {
    pt: "Direcionar Inicialização do Explorador para 'Este Computador'",
    en: "Direct Explorer Startup to 'This PC'",
  },
  "tweak.exp_open_this_pc.desc": {
    pt: "Define LaunchTo=1 em HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced.",
    en: "Sets LaunchTo=1 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced.",
  },
  "tweak.exp_clean_nav_pane.title": {
    pt: "Ocultar Galeria e Objetos 3D do Painel de Navegação",
    en: "Hide Gallery and 3D Objects from Navigation Pane",
  },
  "tweak.exp_clean_nav_pane.desc": {
    pt: "Define System.IsPinnedToNameSpaceTree=0 nas chaves de registro CLSID correspondentes aos módulos.",
    en: "Sets System.IsPinnedToNameSpaceTree=0 in CLSID registry keys corresponding to the modules.",
  },
  "tweak.start_no_bing.title": {
    pt: "Desativar Pesquisa Web Bing no Menu Iniciar",
    en: "Disable Bing Web Search in Start Menu",
  },
  "tweak.start_no_bing.desc": {
    pt: "Define DisableSearchBoxSuggestions=1 em Explorer e BingSearchEnabled=0 e ConnectedSearchUseWeb=0 em Search.",
    en: "Sets DisableSearchBoxSuggestions=1 in Explorer and BingSearchEnabled=0 and ConnectedSearchUseWeb=0 in Search.",
  },
  "tweak.start_no_recommendations.title": {
    pt: "Desativar Sugestões e Aplicativos Promocionais",
    en: "Disable Promotional Suggestions and Apps",
  },
  "tweak.start_no_recommendations.desc": {
    pt: "Define SubscribedContent-338388Enabled=0 em ContentDeliveryManager e DisableWindowsConsumerFeatures=1 em CloudContent.",
    en: "Sets SubscribedContent-338388Enabled=0 in ContentDeliveryManager and DisableWindowsConsumerFeatures=1 in CloudContent.",
  },
  "tweak.task_no_widgets.title": {
    pt: "Desativar Ícone e Painel de Widgets (MSN)",
    en: "Disable Widgets Icon and Panel (MSN)",
  },
  "tweak.task_no_widgets.desc": {
    pt: "Define TaskbarDa=0 em Explorer\\Advanced e AllowNewsAndInterests=0 em HKLM\\SOFTWARE\\Policies\\Microsoft\\Dsh.",
    en: "Sets TaskbarDa=0 in Explorer\\Advanced and AllowNewsAndInterests=0 in HKLM\\SOFTWARE\\Policies\\Microsoft\\Dsh.",
  },
  "tweak.task_no_chat.title": {
    pt: "Ocultar Botão de Chat Pessoal da Barra de Tarefas",
    en: "Hide Personal Chat Button from Taskbar",
  },
  "tweak.task_no_chat.desc": {
    pt: "Define TaskbarMn=0 em HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced.",
    en: "Sets TaskbarMn=0 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced.",
  },
  "tweak.task_search_icon_only.title": {
    pt: "Configurar Caixa de Pesquisa para Ícone Compacto",
    en: "Configure Search Box to Compact Icon",
  },
  "tweak.task_search_icon_only.desc": {
    pt: "Define SearchboxTaskbarMode=1 em HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search.",
    en: "Sets SearchboxTaskbarMode=1 in HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search.",
  },
};
