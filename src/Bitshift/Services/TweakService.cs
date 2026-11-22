using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;

namespace Bitshift.Services
{
    public class TweakService : ITweakService, IDisposable
    {
        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService _localizationService;
        private readonly List<TweakItem> _tweaks;
        private bool _disposed;

        public TweakService(IBatchExecutionService batchService, ILocalizationService localizationService)
        {
            _batchService = batchService;
            _localizationService = localizationService;

            _tweaks = InitializeTweaks();
            _localizationService.LanguageChanged += UpdateTranslations;
            UpdateTranslations();
        }

        private static List<TweakItem> InitializeTweaks()
        {
            return new List<TweakItem>
            {
                new()
                {
                    Id = "sys_restore_point",
                    ScriptFile = "01_restore_point.bat",
                    NameKey = "tweakRestorePoint",
                    DescKey = "tweakRestorePointDesc",
                    DefaultName = "Criar Ponto de Restauração",
                    DefaultDesc = "Gera um ponto de restauração no Windows antes de qualquer alteração.",
                    Category = "system"
                },
                new()
                {
                    Id = "perf_services",
                    ScriptFile = "02_services_manual.bat",
                    NameKey = "tweakServices",
                    DescKey = "tweakServicesDesc",
                    DefaultName = "Serviços Desnecessários para Manual",
                    DefaultDesc = "Altera serviços de telemetria, biometria e Xbox para inicialização sob demanda.",
                    Category = "performance"
                },
                new()
                {
                    Id = "priv_recall",
                    ScriptFile = "03_disable_recall.bat",
                    NameKey = "tweakRecall",
                    DescKey = "tweakRecallDesc",
                    DefaultName = "Desativar Windows Recall (Copilot+)",
                    DefaultDesc = "Bloqueia a captura contínua de tela e logs de IA do Windows 11 Recall.",
                    Category = "privacy"
                },
                new()
                {
                    Id = "priv_telemetry",
                    ScriptFile = "04_disable_telemetry.bat",
                    NameKey = "tweakTelemetry",
                    DescKey = "tweakTelemetryDesc",
                    DefaultName = "Desativar Telemetria & Diagnósticos",
                    DefaultDesc = "Define o nível de telemetria e diagnósticos do sistema para o mínimo de segurança.",
                    Category = "privacy"
                },
                new()
                {
                    Id = "perf_power",
                    ScriptFile = "05_power_plan.bat",
                    NameKey = "tweakPower",
                    DescKey = "tweakPowerDesc",
                    DefaultName = "Plano de Energia de Alto Desempenho",
                    DefaultDesc = "Ativa o plano High Performance nativo e desativa suspensão de portas USB e discos.",
                    Category = "performance"
                },
                new()
                {
                    Id = "ui_visual",
                    ScriptFile = "06_visual_tweaks.bat",
                    NameKey = "tweakVisual",
                    DescKey = "tweakVisualDesc",
                    DefaultName = "Otimizações de Fluidez & Visual",
                    DefaultDesc = "Acelera animações de janelas, menus e resposta de cliques na interface.",
                    Category = "interface"
                },
                new()
                {
                    Id = "net_tcp",
                    ScriptFile = "07_network_tweaks.bat",
                    NameKey = "tweakNetwork",
                    DescKey = "tweakNetworkDesc",
                    DefaultName = "Otimização de Rede & Latência (TCP)",
                    DefaultDesc = "Ajusta parâmetros de buffer TCP/IP, acelera resolução DNS e diminui ping de pacotes.",
                    Category = "network"
                },
                new()
                {
                    Id = "priv_privacy",
                    ScriptFile = "08_privacy_tweaks.bat",
                    NameKey = "tweakPrivacy",
                    DescKey = "tweakPrivacyDesc",
                    DefaultName = "Privacidade Avançada & Rastreamento",
                    DefaultDesc = "Desativa ID de publicidade, sugestões de inicialização e histórico de digitação.",
                    Category = "privacy"
                },
                new()
                {
                    Id = "sys_startup",
                    ScriptFile = "09_startup_cleanup.bat",
                    NameKey = "tweakStartup",
                    DescKey = "tweakStartupDesc",
                    DefaultName = "Limpeza de Inicialização",
                    DefaultDesc = "Desativa atrasos artificiais de boot no registro do Windows no carregamento de aplicativos ao inicializar.",
                    Category = "system"
                },
                new()
                {
                    Id = "sys_bloatware",
                    ScriptFile = "11_remove_bloatware.bat",
                    NameKey = "tweakBloatware",
                    DescKey = "tweakBloatwareDesc",
                    DefaultName = "Remoção de Bloatware & Apps UWP",
                    DefaultDesc = "Remove pacotes promocionais do Windows (Cortana, Notícias, Jogos pré-instalados).",
                    Category = "system"
                },
                new()
                {
                    Id = "sys_cleanup",
                    ScriptFile = "12_system_cleanup.bat",
                    NameKey = "tweakCleanup",
                    DescKey = "tweakCleanupDesc",
                    DefaultName = "Limpeza Profunda de Cache e Temporários",
                    DefaultDesc = "Limpa caches de atualização do Windows, arquivos temporários de usuários e Prefetch.",
                    Category = "system"
                },
                new()
                {
                    Id = "sys_win11_debloat",
                    ScriptFile = "13_win11_debloat.bat",
                    NameKey = "tweakWin11Debloat",
                    DescKey = "tweakWin11DebloatDesc",
                    DefaultName = "Debloat Windows 11 Completo",
                    DefaultDesc = "Expurga apps UWP, Copilot, Recall, widgets da barra de tarefas e anúncios patrocinados.",
                    Category = "system"
                }
            };
        }

        private void UpdateTranslations()
        {
            foreach (var tweak in _tweaks)
            {
                var name = _localizationService.Get(tweak.NameKey);
                tweak.LocalizedName = name == tweak.NameKey ? tweak.DefaultName : name;

                var desc = _localizationService.Get(tweak.DescKey);
                tweak.LocalizedDesc = desc == tweak.DescKey ? tweak.DefaultDesc : desc;
            }
        }

        public IReadOnlyList<TweakItem> GetAllTweaks() => _tweaks.AsReadOnly();

        public async Task<ScriptExecutionResult> ExecuteTweakAsync(TweakItem tweak, CancellationToken cancellationToken = default)
        {
            tweak.IsExecuting = true;
            try
            {
                var result = await _batchService.ExecuteScriptAsync(tweak.ScriptFile, cancellationToken: cancellationToken);
                if (result.Success)
                {
                    tweak.IsApplied = true;
                }
                return result;
            }
            finally
            {
                tweak.IsExecuting = false;
            }
        }

        public async Task<ScriptExecutionResult> UndoAllAsync(CancellationToken cancellationToken = default)
        {
            var result = await _batchService.ExecuteScriptAsync("10_undo_all.bat", arguments: "/y", cancellationToken: cancellationToken);
            if (result.Success)
            {
                foreach (var tweak in _tweaks)
                {
                    tweak.IsApplied = false;
                }
            }
            return result;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= UpdateTranslations;
            GC.SuppressFinalize(this);
        }
    }
}
