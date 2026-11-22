import type { TranslationDictionary } from "./types";

export const PCBOOST_TRANSLATIONS: TranslationDictionary = {
  "pcboost.subtitle": {
    pt: "Modos de operação rápidos e seguros: ajuste energia, processos e limpeza instantânea sem alterar o registro crítico ou exigir reinicialização.",
    en: "Fast and safe operation modes: adjust power, processes, and instant cleanup without editing critical registry keys or requiring a reboot.",
  },
  "pcboost.clean_ram_btn": { pt: "Limpar memória RAM", en: "Clean RAM memory" },
  "pcboost.cleaning_ram": {
    pt: "Liberando páginas de memória...",
    en: "Freeing memory pages...",
  },
  "pcboost.ram_desc": {
    pt: "Esvaziamento cirúrgico de páginas em cache de memória Working Set e Standby Memory.",
    en: "Targeted release of cached memory pages from Working Set and Standby Memory.",
  },
  "pcboost.ram_cleaned_success": {
    pt: "Memória física (Working Set e Standby) liberada com sucesso.",
    en: "Physical memory (Working Set and Standby) freed successfully.",
  },
  "pcboost.ram_in_use": { pt: "Em Uso", en: "In Use" },
  "pcboost.ram_free": { pt: "Memória Livre", en: "Free Memory" },
  "pcboost.ram_available_now": {
    pt: "Disponível imediato",
    en: "Immediately available",
  },
  "pcboost.ram_freq": { pt: "Frequência", en: "Frequency" },
  "pcboost.ram_of_total": { pt: "de capacidade total", en: "of total capacity" },

  "pcboost.tab_tweaks": { pt: "Perfis de Energia", en: "Power Profiles" },
  "pcboost.tab_cleaner": { pt: "Limpeza do Sistema", en: "System Cleaner" },
  "pcboost.tab_ram": { pt: "Limpeza de RAM", en: "RAM Cleaner" },

  "pcboost.section_modes_title": {
    pt: "Perfis de Energia (1 Clique)",
    en: "Power Profiles (1-Click)",
  },
  "pcboost.section_modes_desc": {
    pt: "Alterne apenas o plano de energia do Windows imediatamente — sem alterar registro, sem Ponto de Restauração e sem exigir reinicialização.",
    en: "Switch only the Windows power plan immediately — no registry edits, no Restore Point, and no reboot required.",
  },
  "pcboost.mode_active_badge": { pt: "Ativo", en: "Active" },
  "pcboost.mode_activate_btn": { pt: "Ativar Modo", en: "Activate Mode" },
  "pcboost.mode_is_active_btn": { pt: "Modo Ativo", en: "Active Mode" },
  "pcboost.mode_applied_banner": {
    pt: "Plano de energia aplicado com sucesso — efeito imediato, nenhuma reinicialização necessária.",
    en: "Power plan applied successfully — immediate effect, no restart required.",
  },

  "pcboost.mode_eco_title": { pt: "Economia de Energia", en: "Power Saver" },
  "pcboost.mode_eco_badge": { pt: "Uso Leve / Bateria", en: "Light Use / Battery" },
  "pcboost.mode_eco_desc": {
    pt: "Ideal para navegação, estudo e uso em bateria, reduzindo aquecimento e consumo elétrico.",
    en: "Ideal for browsing, study, and battery usage, reducing heat and power draw.",
  },
  "pcboost.mode_eco_eff1": {
    pt: "Ativa plano Economia de Energia via powercfg",
    en: "Activates Power Saver plan via powercfg",
  },
  "pcboost.mode_eco_eff2": {
    pt: "Reduz frequência ociosa da CPU e consumo térmico",
    en: "Lowers idle CPU frequency and thermal draw",
  },
  "pcboost.mode_eco_eff3": {
    pt: "Reversível com 1 clique para Equilibrado",
    en: "1-click reversible back to Balanced",
  },

  "pcboost.mode_balanced_title": { pt: "Equilibrado", en: "Balanced" },
  "pcboost.mode_balanced_badge": { pt: "Padrão Windows", en: "Windows Default" },
  "pcboost.mode_balanced_desc": {
    pt: "Plano padrão recomendado para uso diário, balanceando energia e resposta sob demanda.",
    en: "Recommended default plan for daily use, balancing power and on-demand responsiveness.",
  },
  "pcboost.mode_balanced_eff1": {
    pt: "Ativa plano Equilibrado nativo via powercfg",
    en: "Activates native Balanced plan via powercfg",
  },
  "pcboost.mode_balanced_eff2": {
    pt: "Escala energia da CPU conforme a carga atual",
    en: "Scales CPU power dynamically with current load",
  },
  "pcboost.mode_balanced_eff3": {
    pt: "Estado padrão sem alterações no registro",
    en: "Default state with zero registry edits",
  },

  "pcboost.mode_perf_title": { pt: "Desempenho Máximo", en: "Maximum Performance" },
  "pcboost.mode_perf_badge": { pt: "Modo Jogo / Carga", en: "Game / Heavy Mode" },
  "pcboost.mode_perf_desc": {
    pt: "Entrega resposta imediata de energia e clock máximo para jogos e cargas pesadas.",
    en: "Delivers immediate power responsiveness and maximum clock states for gaming and heavy loads.",
  },
  "pcboost.mode_perf_eff1": {
    pt: "Ativa High / Ultimate Performance via powercfg",
    en: "Activates High / Ultimate Performance via powercfg",
  },
  "pcboost.mode_perf_eff2": {
    pt: "Mantém resposta máxima de energia e clock da CPU",
    en: "Maintains peak CPU power and clock responsiveness",
  },
  "pcboost.mode_perf_eff3": {
    pt: "Elimina estados ociosos agressivos de economia",
    en: "Eliminates aggressive idle power saving states",
  },


  "cleaner.title": {
    pt: "Limpeza de Arquivos do Sistema",
    en: "System Files Cleanup",
  },
  "cleaner.subtitle": {
    pt: "Exclusão segura de caches obsoletos, temporários de aplicativos e logs de erro.",
    en: "Safe deletion of stale caches, application temporaries, and error logs.",
  },
  "cleaner.total_selected": {
    pt: "Total selecionado",
    en: "Total selected",
  },
  "cleaner.clean_btn": {
    pt: "Limpar Arquivos Selecionados",
    en: "Clean Selected Files",
  },
  "cleaner.cleaning": { pt: "Limpando diretórios...", en: "Cleaning directories..." },
  "cleaner.success": {
    pt: "Limpeza de diretórios selecionados concluída com sucesso.",
    en: "Cleanup of selected directories completed successfully.",
  },
  "cleaner.days_config": {
    pt: "Não usados há mais de",
    en: "Unused for more than",
  },
  "cleaner.days_unit": { pt: "dias", en: "days" },
  "cleaner.cat_win_cache": { pt: "Cache do Windows", en: "Windows Cache" },
  "cleaner.cat_win_cache_desc": {
    pt: "Miniaturas de arquivos (thumbcache), cache de fontes e dados do Prefetch.",
    en: "File thumbnail cache (thumbcache), font cache, and Prefetch data.",
  },
  "cleaner.cat_temp_files": {
    pt: "Arquivos temporários",
    en: "Temporary Files",
  },
  "cleaner.cat_temp_files_desc": {
    pt: "Diretórios de trabalho temporário do usuário (%TEMP%) e do sistema (Windows\\Temp).",
    en: "User temporary directories (%TEMP%) and Windows system temp folders.",
  },
  "cleaner.cat_update_cache": {
    pt: "Cache de atualizações",
    en: "Update Cache",
  },
  "cleaner.cat_update_cache_desc": {
    pt: "Pacotes e instaladores residuais baixados pelo Windows Update (SoftwareDistribution).",
    en: "Residual packages and installers downloaded by Windows Update (SoftwareDistribution).",
  },
  "cleaner.cat_old_logs": { pt: "Logs antigos", en: "Old Logs" },
  "cleaner.cat_old_logs_desc": {
    pt: "Relatórios de erros do Windows (WER), logs de instalação e despejos de falhas (crash dumps).",
    en: "Windows Error Reporting (WER) logs, setup logs, and crash dumps.",
  },
  "cleaner.cat_unused_files": {
    pt: "Arquivos sem uso recente",
    en: "Unused Files",
  },
  "cleaner.cat_unused_files_desc": {
    pt: "Arquivos temporários na pasta Downloads e caches locais sem acesso pelo período configurado.",
    en: "Temporary files in Downloads folder and local caches untouched for the specified period.",
  },
};
