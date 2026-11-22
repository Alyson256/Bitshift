import type { TranslationDictionary } from "./types";

export const SETTINGS_TRANSLATIONS: TranslationDictionary = {
  "settings.title": { pt: "Configurações", en: "Settings" },
  "settings.subtitle": {
    pt: "Personalize o comportamento da janela, bandeja do sistema e preferências do aplicativo.",
    en: "Customize window behavior, system tray integration, and application preferences.",
  },
  "settings.reset_btn": { pt: "Restaurar Padrões", en: "Reset Defaults" },

  "settings.tray_section": { pt: "Bandeja do Sistema", en: "System Tray" },
  "settings.minimize_to_tray": {
    pt: "Minimizar para a bandeja do sistema",
    en: "Minimize to system tray",
  },
  "settings.minimize_to_tray_desc": {
    pt: "Ao clicar em minimizar, oculta a janela principal e ativa o ícone do BITSHIFT na bandeja do sistema.",
    en: "When minimizing, hides the main window and activates the BITSHIFT icon in the system tray.",
  },
  "settings.tray_notification": {
    pt: "Exibir notificação ao minimizar",
    en: "Show notification on minimize",
  },
  "settings.tray_notification_desc": {
    pt: "Exibe um aviso discreto informando que o BITSHIFT continua ativo em segundo plano.",
    en: "Displays a subtle notification indicating BITSHIFT remains active in the background.",
  },
  "settings.test_minimize": { pt: "Minimizar Agora", en: "Minimize Now" },

  "settings.general_section": { pt: "Preferências Gerais", en: "General Preferences" },
  "settings.language_label": { pt: "Idioma da Interface", en: "Interface Language" },
  "settings.language_desc": {
    pt: "Define o idioma exibido nas telas, logs e menu da bandeja.",
    en: "Sets the display language used across screens, logs, and tray menu.",
  },
  "settings.theme_label": { pt: "Tema da Aparência", en: "Appearance Theme" },
  "settings.theme_desc": {
    pt: "Alterna entre modo escuro e modo claro na interface.",
    en: "Switches between dark mode and light mode.",
  },
  "settings.accent_label": { pt: "Cor de Destaque", en: "Accent Color" },
  "settings.accent_desc": {
    pt: "Escolha a cor principal aplicada aos botões, switches e seleções.",
    en: "Choose the primary highlight color applied to buttons, switches, and selections.",
  },
  "settings.accent_customize": { pt: "Personalizar Cor", en: "Customize Color" },
  "settings.auto_update_check": {
    pt: "Verificar atualizações ao iniciar",
    en: "Check for updates on startup",
  },
  "settings.auto_update_check_desc": {
    pt: "Consulta automaticamente o repositório oficial ao abrir o BITSHIFT para verificar novas versões.",
    en: "Automatically checks the official repository when BITSHIFT starts for new versions.",
  },

  "tray.tooltip": { pt: "BITSHIFT — Em segundo plano", en: "BITSHIFT — Running in background" },
  "tray.minimized_title": {
    pt: "BITSHIFT minimizado para a bandeja",
    en: "BITSHIFT minimized to system tray",
  },
  "tray.minimized_desc": {
    pt: "Clique com o botão direito no ícone do BITSHIFT na bandeja abaixo para abrir as opções rápidas.",
    en: "Right-click the BITSHIFT tray icon below to open quick actions.",
  },
  "tray.taskbar_minimized_title": {
    pt: "BITSHIFT minimizado",
    en: "BITSHIFT minimized",
  },
  "tray.taskbar_minimized_desc": {
    pt: "A minimização para a bandeja do sistema está desativada nas Configurações.",
    en: "Minimize to system tray is disabled in Settings.",
  },
  "tray.restore_btn": { pt: "Restaurar Janela", en: "Restore Window" },
  "tray.open": { pt: "Abrir BITSHIFT", en: "Open BITSHIFT" },
  "tray.clean_ram": { pt: "Limpar cache de memória RAM", en: "Clean RAM memory cache" },
  "tray.cleaning_ram": { pt: "Limpando cache de RAM...", en: "Cleaning RAM cache..." },
  "tray.exit": { pt: "Sair", en: "Exit" },
  "tray.ram_cleaned_toast": {
    pt: "Cache de memória RAM limpo com sucesso!",
    en: "RAM memory cache cleaned successfully!",
  },
  "tray.hint_right_click": {
    pt: "Botão direito no ícone",
    en: "Right-click icon",
  },
  "tray.exited_title": { pt: "BITSHIFT encerrado", en: "BITSHIFT closed" },
  "tray.exited_desc": {
    pt: "O aplicativo foi encerrado pelo menu da bandeja do sistema.",
    en: "The application was closed from the system tray menu.",
  },
  "tray.reopen": { pt: "Reabrir BITSHIFT", en: "Reopen BITSHIFT" },
};
