import type { TranslationDictionary } from "./types";

export const COMMON_TRANSLATIONS: TranslationDictionary = {
  "app.title": { pt: "Bitshift", en: "Bitshift" },
  "nav.search_placeholder": {
    pt: "Pesquisar ajustes e parâmetros...",
    en: "Search tweaks and parameters...",
  },
  "nav.overview": { pt: "Visão Geral", en: "Overview" },
  "nav.pcboost": { pt: "PC Boost", en: "PC Boost" },
  "nav.tweaks": { pt: "Ajustes de Sistema", en: "System Tweaks" },
  "nav.settings": { pt: "Configurações", en: "Settings" },
  "nav.about": { pt: "Sobre & Suporte", en: "About & Support" },

  "header.lang_pt_title": {
    pt: "Mudar idioma para Português (Brasil)",
    en: "Switch language to Portuguese (Brazil)",
  },
  "header.lang_en_title": {
    pt: "Mudar idioma para Inglês (US)",
    en: "Switch language to English (US)",
  },
  "header.admin_active": { pt: "Admin Ativo", en: "Admin Active" },
  "header.safe_mode": { pt: "Modo Seguro", en: "Safe Mode" },
  "header.uac_tooltip": {
    pt: "Clique para alternar permissão de Administrador (UAC)",
    en: "Click to toggle Administrator privilege (UAC)",
  },
  "header.accent_tooltip": {
    pt: "Personalizar Cor de Destaque",
    en: "Customize Accent Color",
  },
  "header.donate_btn": { pt: "Ko-fi", en: "Ko-fi" },
  "header.donate_tooltip": {
    pt: "Apoiar o projeto no Ko-fi",
    en: "Support the project on Ko-fi",
  },
  "header.win_minimize": { pt: "Minimizar", en: "Minimize" },
  "header.win_maximize": { pt: "Maximizar", en: "Maximize" },
  "header.win_close": { pt: "Fechar", en: "Close" },

  "search.title_prefix": { pt: "Resultados da Pesquisa:", en: "Search Results:" },
  "search.found_singular": { pt: "ajuste encontrado", en: "tweak found" },
  "search.found_plural": { pt: "ajustes encontrados", en: "tweaks found" },
  "search.clear_btn": { pt: "Limpar Busca", en: "Clear Search" },
  "search.empty": {
    pt: "Nenhum ajuste ou comando corresponde à sua busca.",
    en: "No tweaks or commands match your search.",
  },

  "bar.total_active": { pt: "Total Ativo:", en: "Total Active:" },
  "bar.items_selected": { pt: "itens selecionados", en: "items selected" },
  "bar.system_tweaks_count": { pt: "ajustes de sistema", en: "system tweaks" },
  "bar.btn_view_bat": { pt: "Ver Código .BAT", en: "View .BAT Code" },
  "bar.btn_download": { pt: "Baixar .BAT", en: "Download .BAT" },
  "bar.btn_run": { pt: "Executar Otimizações", en: "Run Optimizations" },

  "about.subtitle": {
    pt: "Interface nativa do Windows 11 para gerenciamento de diretivas de registro, telemetria de hardware e scripts standalone.",
    en: "Windows 11 native interface for managing registry policies, hardware telemetry, and standalone batch scripts.",
  },
  "about.arch_title": {
    pt: "Arquitetura & Especificações",
    en: "Architecture & Specifications",
  },
  "about.platform": { pt: "Plataforma", en: "Platform" },
  "about.exec_mode": { pt: "Modo de Execução", en: "Execution Mode" },
  "about.exec_admin": { pt: "Administrador (UAC Elevado)", en: "Administrator (Elevated UAC)" },
  "about.exec_user": { pt: "Modo Usuário", en: "User Mode" },
  "about.license": { pt: "Licença", en: "License" },
  "about.license_val": { pt: "MIT License (Código Aberto)", en: "MIT License (Open Source)" },
  "about.repo": { pt: "Repositório Oficial", en: "Official Repository" },

  "donate.title": { pt: "Apoiar via Ko-fi", en: "Support via Ko-fi" },
  "donate.desc": {
    pt: "Projeto de código aberto e distribuição livre. Contribua com segurança pelo Ko-fi, sem exposição de dados pessoais ou bancários:",
    en: "Open-source and freely distributed project. Support safely via Ko-fi, with no personal or banking details exposed:",
  },
  "donate.open_kofi": { pt: "Abrir Ko-fi", en: "Open Ko-fi" },
  "donate.copy_link": { pt: "Copiar Link", en: "Copy Link" },
  "donate.link_copied": { pt: "Link Copiado!", en: "Link Copied!" },
  "donate.modal_title": { pt: "Apoiar no Ko-fi", en: "Support on Ko-fi" },
  "donate.modal_desc": {
    pt: "Se o Bitshift te ajudou a otimizar seu sistema, você pode apoiar o desenvolvimento contínuo de forma privada e segura pelo Ko-fi:",
    en: "If Bitshift helped optimize your system, you can support ongoing development privately and safely via Ko-fi:",
  },

  "theme.modal_title": {
    pt: "Cor de Destaque do Windows 11",
    en: "Windows 11 Accent Color",
  },
  "theme.modal_desc": {
    pt: "Alterne a cor de destaque aplicada aos switches, botões e barras de progresso do Bitshift:",
    en: "Switch the accent color applied to switches, buttons, and progress indicators in Bitshift:",
  },
  "theme.win11_blue": { pt: "Azul Windows 11", en: "Windows 11 Blue" },
  "theme.crimson_red": { pt: "Vermelho Carmim", en: "Crimson Red" },
  "theme.emerald_green": { pt: "Verde Esmeralda", en: "Emerald Green" },
  "theme.violet_purple": { pt: "Roxo Violeta", en: "Violet Purple" },
  "theme.amber_orange": { pt: "Laranja Âmbar", en: "Amber Orange" },
  "theme.cyan_neon": { pt: "Ciano Fluente", en: "Fluent Cyan" },

  "uac.modal_title": {
    pt: "Controle de Conta de Usuário (UAC)",
    en: "User Account Control (UAC)",
  },
  "uac.modal_subtitle": {
    pt: "Privilégios de Administrador",
    en: "Administrator Privileges",
  },
  "uac.modal_desc": {
    pt: "Permite a modificação de chaves protegidas do sistema (HKLM), paralisação de serviços de diagnóstico e desinstalação de pacotes para todos os usuários.",
    en: "Allows modifying protected system keys (HKLM), stopping diagnostic services, and removing packages for all users.",
  },
  "uac.elevation_level": { pt: "Nível de Elevação:", en: "Elevation Level:" },
  "uac.elevation_highest": {
    pt: "HIGHEST (Admin Verificado)",
    en: "HIGHEST (Verified Admin)",
  },
  "uac.elevation_standard": { pt: "MEDIUM (Modo Usuário)", en: "MEDIUM (User Mode)" },
  "uac.restore_point": { pt: "Ponto de Restauração:", en: "Restore Point:" },
  "uac.restore_auto": {
    pt: "Automático via checkpoint",
    en: "Automatic via checkpoint",
  },
  "uac.switch_standard": {
    pt: "Mudar para Modo Padrão",
    en: "Switch to Standard Mode",
  },
  "uac.switch_admin": { pt: "Ativar Administrador", en: "Enable Administrator" },

  "common.cancel": { pt: "Cancelar", en: "Cancel" },
  "common.close": { pt: "Fechar", en: "Close" },
  "common.confirm": { pt: "Confirmar", en: "Confirm" },
  "common.copied": { pt: "Copiado!", en: "Copied!" },
  "common.copy": { pt: "Copiar", en: "Copy" },

  "updates.check_btn": { pt: "Verificar atualizações", en: "Check for updates" },
  "updates.checking": { pt: "Verificando...", en: "Checking..." },
  "updates.up_to_date": { pt: "Atualizado", en: "Up to date" },
  "updates.available": { pt: "Atualize", en: "Update" },
  "updates.error": { pt: "Indisponível", en: "Unavailable" },
  "updates.open_release": { pt: "Baixar no GitHub", en: "Download on GitHub" },
  "updates.tooltip": {
    pt: "Verificar atualizações em Alyson256/Bitshift",
    en: "Check for updates on Alyson256/Bitshift",
  },
};
