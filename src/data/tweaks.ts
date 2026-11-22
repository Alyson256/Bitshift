import {
  Cpu,
  FileCode,
  FolderOpen,
  Lock,
  Palette,
  RefreshCw,
  Search,
  Sliders,
  Sparkles,
} from "lucide-react";
import type { CategoryMetadata, SystemTweak, TweakCategory } from "../types/bitshift";

export const SYSTEM_TWEAKS: SystemTweak[] = [
  // 1. Privacy & Telemetry
  {
    id: "priv_diagtrack",
    key: "tweak.priv_diagtrack",
    category: "privacy",
    title: "Desativar Serviços de Telemetria e Diagnóstico",
    desc: "Desliga completamente os serviços DiagTrack e dmwappushservice de telemetria em segundo plano.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection",
    recommended: true,
    commands: [
      `echo [>>] Desativando servicos de diagnostico e telemetria...`,
      `sc stop "DiagTrack" >nul 2>&1`,
      `sc config "DiagTrack" start=disabled >nul 2>&1`,
      `sc stop "dmwappushservice" >nul 2>&1`,
      `sc config "dmwappushservice" start=disabled >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection" /v "AllowTelemetry" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando servicos de diagnostico e telemetria...`,
      `sc config "DiagTrack" start=auto >nul 2>&1`,
      `sc start "DiagTrack" >nul 2>&1`,
      `sc config "dmwappushservice" start=demand >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection" /v "AllowTelemetry" /f >nul 2>&1`,
    ],
  },
  {
    id: "priv_ad_id",
    key: "tweak.priv_ad_id",
    category: "privacy",
    title: "Desativar ID de Publicidade e Anúncios do Windows",
    desc: "Bloqueia o identificador exclusivo usado por aplicativos para rastreamento de anúncios direcionados.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo" /v "Enabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\AdvertisingInfo" /v "DisabledByGroupPolicy" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo" /v "Enabled" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\AdvertisingInfo" /v "DisabledByGroupPolicy" /f >nul 2>&1`,
    ],
  },
  {
    id: "priv_typing_speech",
    key: "tweak.priv_typing_speech",
    category: "privacy",
    title: "Desativar Rastreamento de Digitação, Fala e Escrita",
    desc: "Impede o envio de amostras de teclado e voz para os servidores em nuvem da Microsoft.",
    registryKey: "HKCU\\Software\\Microsoft\\InputPersonalization",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\InputPersonalization" /v "RestrictImplicitInkCollection" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\InputPersonalization" /v "RestrictImplicitTextCollection" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Personalization\\Settings" /v "AcceptedPrivacyPolicy" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\InputPersonalization" /v "RestrictImplicitInkCollection" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\InputPersonalization" /v "RestrictImplicitTextCollection" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg delete "HKCU\\Software\\Microsoft\\Personalization\\Settings" /v "AcceptedPrivacyPolicy" /f >nul 2>&1`,
    ],
  },
  {
    id: "priv_edge_telemetry",
    key: "tweak.priv_edge_telemetry",
    category: "privacy",
    title: "Desativar Telemetria do Microsoft Edge",
    desc: "Bloqueia o envio de métricas de navegação e relatórios de falhas do Edge.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge",
    recommended: true,
    commands: [
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "MetricsReportingEnabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "SendSiteInfoToImproveServices" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "MetricsReportingEnabled" /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "SendSiteInfoToImproveServices" /f >nul 2>&1`,
    ],
  },
  {
    id: "priv_location",
    key: "tweak.priv_location",
    category: "privacy",
    title: "Desativar Sensor e Serviço de Localização do Windows",
    desc: "Impede que o sistema e apps UWP rastreiem as coordenadas geográficas do computador.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\LocationAndSensors",
    recommended: false,
    commands: [
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\LocationAndSensors" /v "DisableLocation" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\LocationAndSensors" /v "DisableLocation" /f >nul 2>&1`,
    ],
  },

  // 2. AI & Copilot
  {
    id: "ai_copilot",
    key: "tweak.ai_copilot",
    category: "ai",
    title: "Desativar Totalmente o Windows Copilot",
    desc: "Remove o botão do Copilot da barra de tarefas e desativa as diretivas de IA do Windows.",
    registryKey: "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsCopilot",
    recommended: true,
    commands: [
      `echo [>>] Desativando Windows Copilot...`,
      `reg add "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsCopilot" /v "TurnOffWindowsCopilot" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsCopilot" /v "TurnOffWindowsCopilot" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "ShowCopilotButton" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando configuracoes padrao do Windows Copilot...`,
      `reg delete "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsCopilot" /v "TurnOffWindowsCopilot" /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsCopilot" /v "TurnOffWindowsCopilot" /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "ShowCopilotButton" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
  },
  {
    id: "ai_recall",
    key: "tweak.ai_recall",
    category: "ai",
    title: "Bloquear Windows Recall e Capturas Automáticas de Tela",
    desc: "Desabilita a indexação de histórico visual por IA e impede a gravação contínua de snapshots no disco.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI",
    recommended: true,
    commands: [
      `echo [>>] Bloqueando Windows Recall...`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI" /v "DisableAIDataAnalysis" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsAI" /v "DisableAIDataAnalysis" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI" /v "TurnOffSavingSnapshots" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsAI" /v "TurnOffSavingSnapshots" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando politicas do Windows Recall...`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI" /v "DisableAIDataAnalysis" /f >nul 2>&1`,
      `reg delete "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsAI" /v "DisableAIDataAnalysis" /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsAI" /v "TurnOffSavingSnapshots" /f >nul 2>&1`,
      `reg delete "HKCU\\Software\\Policies\\Microsoft\\Windows\\WindowsAI" /v "TurnOffSavingSnapshots" /f >nul 2>&1`,
    ],
  },
  {
    id: "ai_click_to_do",
    key: "tweak.ai_click_to_do",
    category: "ai",
    title: "Desativar Ações Contextuais 'Click To Do'",
    desc: "Remove os menus flutuantes de sugestão preditiva acionados pelo reconhecimento de imagem do Windows 11.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "ClickToDoEnabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg delete "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "ClickToDoEnabled" /f >nul 2>&1`,
    ],
  },
  {
    id: "ai_edge_copilot",
    key: "tweak.ai_edge_copilot",
    category: "ai",
    title: "Desativar Painel Lateral de IA no Microsoft Edge",
    desc: "Oculta a barra lateral com assistente Copilot e gerador de resumos no navegador Edge.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge",
    recommended: false,
    commands: [
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "StandaloneHubsSidebarEnabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "CopilotCDPPageContext" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "StandaloneHubsSidebarEnabled" /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge" /v "CopilotCDPPageContext" /f >nul 2>&1`,
    ],
  },

  // 3. Appearance & Interface
  {
    id: "app_dark_mode",
    key: "tweak.app_dark_mode",
    category: "appearance",
    title: "Forçar Modo Escuro Nativo no Sistema e Aplicativos",
    desc: "Aplica o tema escuro em toda a interface do Windows 11, caixas de diálogo e programas Win32/UWP.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
    recommended: true,
    commands: [
      `echo [>>] Aplicando tema escuro nativo...`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize" /v "AppsUseLightTheme" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize" /v "SystemUsesLightTheme" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando tema claro padrao do Windows...`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize" /v "AppsUseLightTheme" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize" /v "SystemUsesLightTheme" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
  },
  {
    id: "app_classic_context",
    key: "tweak.app_classic_context",
    category: "appearance",
    title: "Restaurar Menu de Contexto Clássico do Windows 10",
    desc: "Restaura o menu com botão direito tradicional sem precisar clicar em 'Mostrar mais opções' (Shift+F10).",
    registryKey: "HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}",
    recommended: true,
    commands: [
      `echo [>>] Habilitando Menu de Contexto classico...`,
      `reg add "HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32" /f /ve >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando Menu de Contexto moderno do Windows 11...`,
      `reg delete "HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}" /f >nul 2>&1`,
    ],
  },
  {
    id: "app_anim_speed",
    key: "tweak.app_anim_speed",
    category: "appearance",
    title: "Otimizar Latência de Animações do Sistema",
    desc: "Reduz o atraso padrão de abertura de menus e janelas de 400ms para 20ms, tornando a navegação instantânea.",
    registryKey: "HKCU\\Control Panel\\Desktop",
    recommended: true,
    commands: [
      `reg add "HKCU\\Control Panel\\Desktop" /v "MenuShowDelay" /t REG_SZ /d "20" /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Control Panel\\Desktop" /v "MenuShowDelay" /t REG_SZ /d "400" /f >nul 2>&1`,
    ],
  },
  {
    id: "app_transparency",
    key: "tweak.app_transparency",
    category: "appearance",
    title: "Desativar Efeitos de Transparência Excessiva (Acrílico)",
    desc: "Reduz a carga de renderização contínua na GPU desativando os efeitos de desfoque por trás das janelas.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
    recommended: false,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize" /v "EnableTransparency" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize" /v "EnableTransparency" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
  },

  // 4. System & Performance
  {
    id: "sys_ultimate_power",
    key: "tweak.sys_ultimate_power",
    category: "system",
    title: "Ativar Plano de Energia Alto Desempenho",
    desc: "Desbloqueia e ativa o esquema 'Ultimate Performance' que elimina micro-travamentos e throttling de CPU.",
    registryKey: "powercfg /duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61",
    recommended: true,
    commands: [
      `echo [>>] Ativando Plano de Energia Desempenho Maximo...`,
      `powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61 >nul 2>&1`,
      `powercfg -setactive e9a42b02-d5df-448d-aa00-03f14749eb61 >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando Plano de Energia Equilibrado padrao...`,
      `powercfg -setactive 381b4222-f694-41f0-9685-ff5bb260df2e >nul 2>&1`,
    ],
  },
  {
    id: "sys_mouse_accel",
    key: "tweak.sys_mouse_accel",
    category: "system",
    title: "Desativar Aceleração do Mouse (Mira Precisa 1:1)",
    desc: "Remove a aceleração artificial do ponteiro (Enhance Pointer Precision), garantindo controle linear absoluto para jogos.",
    registryKey: "HKCU\\Control Panel\\Mouse",
    recommended: true,
    commands: [
      `reg add "HKCU\\Control Panel\\Mouse" /v "MouseSpeed" /t REG_SZ /d "0" /f >nul 2>&1`,
      `reg add "HKCU\\Control Panel\\Mouse" /v "MouseThreshold1" /t REG_SZ /d "0" /f >nul 2>&1`,
      `reg add "HKCU\\Control Panel\\Mouse" /v "MouseThreshold2" /t REG_SZ /d "0" /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Control Panel\\Mouse" /v "MouseSpeed" /t REG_SZ /d "1" /f >nul 2>&1`,
      `reg add "HKCU\\Control Panel\\Mouse" /v "MouseThreshold1" /t REG_SZ /d "6" /f >nul 2>&1`,
      `reg add "HKCU\\Control Panel\\Mouse" /v "MouseThreshold2" /t REG_SZ /d "10" /f >nul 2>&1`,
    ],
  },
  {
    id: "sys_fast_startup",
    key: "tweak.sys_fast_startup",
    category: "system",
    title: "Inicialização Rápida Estável e Segura",
    desc: "Configura a transição limpa de desligamento evitando corrupção de memória e congelamentos no boot.",
    registryKey: "HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power",
    recommended: true,
    commands: [
      `reg add "HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power" /v "HiberbootEnabled" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power" /v "HiberbootEnabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
  },
  {
    id: "sys_game_dvr",
    key: "tweak.sys_game_dvr",
    category: "system",
    title: "Desativar Gravação em Segundo Plano do Game DVR",
    desc: "Evita que o Windows grave continuamente a tela em segundo plano com uso desnecessário de GPU e disco.",
    registryKey: "HKCU\\System\\GameConfigStore",
    recommended: true,
    commands: [
      `reg add "HKCU\\System\\GameConfigStore" /v "GameDVR_Enabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\GameDVR" /v "AllowGameDVR" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\System\\GameConfigStore" /v "GameDVR_Enabled" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\GameDVR" /v "AllowGameDVR" /f >nul 2>&1`,
    ],
  },
  {
    id: "sys_disable_sysmain",
    key: "tweak.sys_disable_sysmain",
    category: "system",
    title: "Desativar Serviço SysMain (Superfetch)",
    desc: "Interrompe e desativa o serviço SysMain, reduzindo leituras em disco e pré-carregamento em segundo plano (não recomendado para HDDs).",
    registryKey: "SERVICE: SysMain",
    recommended: false,
    commands: [
      `echo [>>] Desativando servico SysMain (Superfetch)...`,
      `sc stop "SysMain" >nul 2>&1`,
      `sc config "SysMain" start=disabled >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando servico SysMain (Superfetch)...`,
      `sc config "SysMain" start=auto >nul 2>&1`,
      `sc start "SysMain" >nul 2>&1`,
    ],
  },
  {
    id: "sys_disable_wsearch",
    key: "tweak.sys_disable_wsearch",
    category: "system",
    title: "Desativar Indexação do Windows Search (WSearch)",
    desc: "Desativa o serviço de indexação contínua de arquivos no disco (mantém pesquisa por nome, mas reduz busca por conteúdo interno).",
    registryKey: "SERVICE: WSearch",
    recommended: false,
    commands: [
      `echo [>>] Desativando servico Windows Search (WSearch)...`,
      `sc stop "WSearch" >nul 2>&1`,
      `sc config "WSearch" start=disabled >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando servico Windows Search (WSearch)...`,
      `sc config "WSearch" start=delayed-auto >nul 2>&1`,
      `sc start "WSearch" >nul 2>&1`,
    ],
  },
  {
    id: "sys_net_throttling",
    key: "tweak.sys_net_throttling",
    category: "system",
    title: "Desativar Limitação de Pacotes de Rede (NetworkThrottlingIndex)",
    desc: "Define NetworkThrottlingIndex=ffffffff e SystemResponsiveness=0 no perfil multimídia do Windows para reduzir jitter de rede.",
    registryKey: "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile",
    recommended: true,
    commands: [
      `reg add "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile" /v "NetworkThrottlingIndex" /t REG_DWORD /d 4294967295 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile" /v "SystemResponsiveness" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile" /v "NetworkThrottlingIndex" /t REG_DWORD /d 10 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile" /v "SystemResponsiveness" /t REG_DWORD /d 20 /f >nul 2>&1`,
    ],
  },

  // 5. Windows Update
  {
    id: "upd_notify_restart",
    key: "tweak.upd_notify_restart",
    category: "update",
    title: "Notificar Antes de Reiniciar para Atualizações",
    desc: "Impede reinicializações inesperadas enquanto você joga ou trabalha, exigindo confirmação explícita.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU",
    recommended: true,
    commands: [
      `echo [>>] Configurando politicas do Windows Update...`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU" /v "NoAutoRebootWithLoggedOnUsers" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU" /v "AUOptions" /t REG_DWORD /d 2 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando politicas padrao do Windows Update...`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU" /v "NoAutoRebootWithLoggedOnUsers" /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU" /v "AUOptions" /f >nul 2>&1`,
    ],
  },
  {
    id: "upd_delivery_opt",
    key: "tweak.upd_delivery_opt",
    category: "update",
    title: "Desativar Otimização de Entrega P2P",
    desc: "Impede que o Windows use sua banda de internet para fazer upload de atualizações para terceiros na web.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization",
    recommended: true,
    commands: [
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization" /v "DODownloadMode" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization" /v "DODownloadMode" /f >nul 2>&1`,
    ],
  },
  {
    id: "upd_driver_exclude",
    key: "tweak.upd_driver_exclude",
    category: "update",
    title: "Não Substituir Drivers de GPU com Versões Genéricas",
    desc: "Impede o Windows Update de sobrescrever drivers dedicados da NVIDIA ou AMD com versões genéricas.",
    registryKey: "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate",
    recommended: true,
    commands: [
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate" /v "ExcludeWUDriversInQualityUpdate" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate" /v "ExcludeWUDriversInQualityUpdate" /f >nul 2>&1`,
    ],
  },

  // 6. File Explorer
  {
    id: "exp_show_extensions",
    key: "tweak.exp_show_extensions",
    category: "explorer",
    title: "Exibir Extensões de Arquivos Conhecidos (.exe, .bat)",
    desc: "Exibe o formato real dos arquivos, protegendo contra scripts maliciosos camuflados como documentos.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
    recommended: true,
    commands: [
      `echo [>>] Configurando opcoes do Explorador de Arquivos...`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "HideFileExt" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando opcoes padrao do Explorador de Arquivos...`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "HideFileExt" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
  },
  {
    id: "exp_show_hidden",
    key: "tweak.exp_show_hidden",
    category: "explorer",
    title: "Exibir Arquivos e Pastas Ocultas",
    desc: "Facilita o acesso direto à pasta AppData, configurações locais de jogos e diretórios do sistema.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "Hidden" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "Hidden" /t REG_DWORD /d 2 /f >nul 2>&1`,
    ],
  },
  {
    id: "exp_open_this_pc",
    key: "tweak.exp_open_this_pc",
    category: "explorer",
    title: "Abrir o Explorador Direto em 'Este Computador'",
    desc: "Faz a janela do Explorador de Arquivos abrir na lista de discos e unidades em vez do feed de Acesso Rápido.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "LaunchTo" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "LaunchTo" /t REG_DWORD /d 2 /f >nul 2>&1`,
    ],
  },
  {
    id: "exp_clean_nav_pane",
    key: "tweak.exp_clean_nav_pane",
    category: "explorer",
    title: "Ocultar Galeria e Pastas 3D do Painel de Navegação",
    desc: "Remove itens dispensáveis do menu esquerdo do Explorador, mantendo apenas discos e pastas úteis.",
    registryKey: "HKCU\\Software\\Classes\\CLSID\\{e88865ea-0e1c-4e20-9aa6-ed3ceee56900}",
    recommended: false,
    commands: [
      `reg add "HKCU\\Software\\Classes\\CLSID\\{e88865ea-0e1c-4e20-9aa6-ed3ceee56900}" /v "System.IsPinnedToNameSpaceTree" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Classes\\CLSID\\{e88865ea-0e1c-4e20-9aa6-ed3ceee56900}" /v "System.IsPinnedToNameSpaceTree" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
  },

  // 7. Start Menu & Search
  {
    id: "start_no_bing",
    key: "tweak.start_no_bing",
    category: "start",
    title: "Desativar Pesquisa Web do Bing no Menu Iniciar",
    desc: "Limita a pesquisa do menu Iniciar a arquivos e programas instalados localmente, desativando a consulta remota ao Bing.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search",
    recommended: true,
    commands: [
      `echo [>>] Desativando pesquisa web do Bing no Menu Iniciar...`,
      `reg add "HKCU\\Software\\Policies\\Microsoft\\Windows\\Explorer" /v "DisableSearchBoxSuggestions" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search" /v "BingSearchEnabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search" /v "ConnectedSearchUseWeb" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando pesquisa padrao do Menu Iniciar...`,
      `reg delete "HKCU\\Software\\Policies\\Microsoft\\Windows\\Explorer" /v "DisableSearchBoxSuggestions" /f >nul 2>&1`,
      `reg delete "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search" /v "BingSearchEnabled" /f >nul 2>&1`,
      `reg delete "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search" /v "ConnectedSearchUseWeb" /f >nul 2>&1`,
    ],
  },
  {
    id: "start_no_recommendations",
    key: "tweak.start_no_recommendations",
    category: "start",
    title: "Desativar Sugestões de Apps e Anúncios Promocionais",
    desc: "Elimina a instalação silenciosa de jogos parceiros e anúncios no menu Iniciar.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager" /v "SubscribedContent-338388Enabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager" /v "SubscribedContent-338389Enabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager" /v "SystemPaneSuggestionsEnabled" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\CloudContent" /v "DisableWindowsConsumerFeatures" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager" /v "SubscribedContent-338388Enabled" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager" /v "SubscribedContent-338389Enabled" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager" /v "SystemPaneSuggestionsEnabled" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\CloudContent" /v "DisableWindowsConsumerFeatures" /f >nul 2>&1`,
    ],
  },

  // 8. Taskbar
  {
    id: "task_no_widgets",
    key: "tweak.task_no_widgets",
    category: "taskbar",
    title: "Desativar Painel de Widgets e Notícias do MSN",
    desc: "Desliga completamente o feed de notícias e widgets que consome RAM e tráfego em segundo plano.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
    recommended: true,
    commands: [
      `echo [>>] Ocultando painel de Widgets...`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "TaskbarDa" /t REG_DWORD /d 0 /f >nul 2>&1`,
      `reg add "HKLM\\SOFTWARE\\Policies\\Microsoft\\Dsh" /v "AllowNewsAndInterests" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `echo [<<] Restaurando Widgets e barra de tarefas padrao...`,
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "TaskbarDa" /t REG_DWORD /d 1 /f >nul 2>&1`,
      `reg delete "HKLM\\SOFTWARE\\Policies\\Microsoft\\Dsh" /v "AllowNewsAndInterests" /f >nul 2>&1`,
    ],
  },
  {
    id: "task_no_chat",
    key: "tweak.task_no_chat",
    category: "taskbar",
    title: "Ocultar Botão Chat / Teams da Barra de Tarefas",
    desc: "Remove o ícone integrado de Chat pessoal da barra de tarefas.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "TaskbarMn" /t REG_DWORD /d 0 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced" /v "TaskbarMn" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
  },
  {
    id: "task_search_icon_only",
    key: "tweak.task_search_icon_only",
    category: "taskbar",
    title: "Ícone de Pesquisa Compacto na Barra de Tarefas",
    desc: "Substitui a caixa de pesquisa larga por um ícone compacto e limpo.",
    registryKey: "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search",
    recommended: true,
    commands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search" /v "SearchboxTaskbarMode" /t REG_DWORD /d 1 /f >nul 2>&1`,
    ],
    undoCommands: [
      `reg add "HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search" /v "SearchboxTaskbarMode" /t REG_DWORD /d 2 /f >nul 2>&1`,
    ],
  },
];

export const CATEGORY_META: Record<TweakCategory, CategoryMetadata> = {
  privacy: {
    label: "Privacidade & Telemetria",
    subtitle: "Serviços DiagTrack e relatórios de erro",
    icon: Lock,
    description: "Configura diretivas de telemetria e serviços de diagnóstico do Windows 11.",
  },
  ai: {
    label: "IA, Copilot & Recall",
    subtitle: "Desativação de assistentes generativos e indexação visual",
    icon: Sparkles,
    description:
      "Bloqueia o Windows Copilot, a indexação de snapshots do Windows Recall e os recursos de IA contextual que consomem memória e disco.",
  },
  appearance: {
    label: "Aparência & Interface",
    subtitle: "Tema Escuro, menu clássico do Win10 e animações ágeis",
    icon: Palette,
    description:
      "Configura a interface visual do Windows para resposta direta, restaurando o menu com botão direito tradicional e reduzindo a latência gráfica.",
  },
  system: {
    label: "Sistema & Desempenho",
    subtitle: "Plano de energia de alta performance, mouse 1:1 e memória",
    icon: Cpu,
    description:
      "Ajusta o agendador de processos, habilita o plano de energia Alto Desempenho e remove a aceleração do mouse para jogabilidade responsiva.",
  },
  update: {
    label: "Windows Update",
    subtitle: "Políticas de reinicialização e proteção de drivers de GPU",
    icon: RefreshCw,
    description:
      "Evita reinicializações automáticas durante partidas ou trabalho e impede a substituição indevida de drivers oficiais da sua placa de vídeo.",
  },
  explorer: {
    label: "Explorador de Arquivos",
    subtitle: "Extensões visíveis, arquivos ocultos e Este Computador",
    icon: FolderOpen,
    description:
      "Torna as extensões (.bat, .exe) visíveis contra ameaças camufladas e direciona a abertura padrão para as suas unidades de disco.",
  },
  start: {
    label: "Menu Iniciar & Pesquisa",
    subtitle: "Busca local instantânea sem Bing e sem propagandas",
    icon: Search,
    description:
      "Remove as sugestões de pesquisa do Bing e aplicativos patrocinados da Microsoft Store do seu menu Iniciar.",
  },
  taskbar: {
    label: "Barra de Tarefas & Widgets",
    subtitle: "Sem feed MSN, sem botão de Chat e pesquisa compacta",
    icon: Sliders,
    description:
      "Limpa a barra de tarefas do Windows 11 desativando os Widgets de notícias do MSN e o ícone de Chat para reduzir elementos na barra de tarefas.",
  },
  batch: {
    label: "Scripts .BAT",
    subtitle: "Terminal de execução e download de script consolidado",
    icon: FileCode,
    description:
      "Revise o script em lote consolidado com todos os comandos de registro selecionados, execute diretamente no Windows ou baixe o arquivo .bat.",
  },
};
