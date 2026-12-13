# Riscos e Detalhes

> Detalhamento transparente do que cada ação do **PC Boost** e cada script de **Ajustes de Sistema** (`01`–`19`) faz, quais áreas do Windows altera e qual o nível de risco.

[🇺🇸 English](./RISKS.md) · [🇧🇷 Português (Brasil)](./RISKS_pt-BR.md)

---

## Antivírus, Monitores de Registro 24h e Outros Otimizadores

**Risco: 🟡 Médio (Operacional / Estado Parcial)**

Como o executável ainda não possui assinatura digital e **Ajustes de Sistema** aciona utilitários nativos (`cmd.exe`, `reg.exe`, `sc.exe`, `powershell.exe`, `powercfg.exe`) para alterar chaves `HKLM`/`HKCU` e serviços, **módulos de proteção comportamental e monitoramento 24h** (como **Kaspersky System Watcher**, Bitdefender Advanced Threat Defense ou outras suítes HIPS/guardas de registro) podem interceptar ou desfazer alterações:

- **Bloqueio ou aplicação parcial:** escudos em tempo real podem bloquear apenas parte dos comandos de um script, deixando um ajuste **aplicado pela metade**.
- **Sobrescrita contínua (24h):** outros otimizadores, suítes de fabricantes ou políticas do antivírus podem sobrescrever planos de energia, parâmetros de rede ou chaves de Registro automaticamente ao reiniciar ou em segundo plano.
- **Bloqueio na reversão:** `10_undo_all.bat` também remove chaves em `HKLM` e reconfigura serviços; se o antivírus bloquear, a reversão não será concluída.

**Boas práticas:**
- Evite usar mais de um otimizador ou aplicativo que trave/altere o Registro do Windows ao mesmo tempo.
- Confira o hash em `SHA256SUMS.txt` antes de liberar o executável em qualquer alerta do antivírus.
- Crie um **Ponto de Restauração** (`01_restore_point.bat`) antes de aplicar ajustes e acompanhe o console de **Ajustes de Sistema** para confirmar ausência de erros ou `Acesso negado`.

---

## Ações do PC Boost

### Limpeza de Cache de RAM & Standby do Sistema

**Risco: 🟢 Baixo**

Em builds Release, solicita `SeProfileSingleProcessPrivilege` e `SeIncreaseQuotaPrivilege` para purgar as listas Standby e Modified do Windows via `NtSetSystemInformation` (`ntdll.dll`), reduz o cache de arquivos via `SetSystemFileCacheSize`, executa `GC.Collect()` e aplica `EmptyWorkingSet` (`psapi.dll`) nos processos de usuário acessíveis (processos protegidos, do sistema e anti-cheats são ignorados com segurança ao recusar acesso). Sem privilégios de Administrador, limpa apenas os working sets acessíveis do usuário. Desativada no modo Mock/Debug. Pode causar breves leituras de disco enquanto apps ativos recarregam páginas necessárias.

### Arquivos Antigos & Limpeza Segura do Sistema

**Risco: 🟢 Baixo**

Analisa e limpa caches temporários seguros (`%TEMP%`, `C:\Windows\Temp`, cache do Windows Update, logs antigos e arquivos inativos conforme o filtro escolhido em dias: `7`, `15`, `30` ou `90`). Arquivos em uso pelo Windows são ignorados com segurança.

### Perfis de Energia do Sistema (`Economia` / `Equilibrado` / `Alto Desempenho`)

**Risco: 🟢 Baixo**

Alterna o plano de energia ativo do Windows via `powercfg`. Perfis de alto desempenho aumentam o consumo em notebooks na bateria; retornar para **Equilibrado** ou **Economia** tem efeito imediato.

---

## Scripts de Ajustes de Sistema (`src/Bitshift/Scripts/`)

### 01 — Criar Ponto de Restauração (`01_restore_point.bat`)

**Risco: 🟢 Nenhum**

Cria um ponto de restauração nativo do Windows (`WMI` / `Checkpoint-Computer`) antes de aplicar alterações no Registro ou serviços. Requer privilégios de Administrador e Proteção do Sistema habilitada na unidade do sistema.

### 02 — Serviços → Manual (`02_services_manual.bat`)

**Risco: 🟢 Baixo**

Configura `start=demand` (Manual), **nunca** `start=disabled`. Os serviços continuam iniciando normalmente quando o Windows ou algum aplicativo solicitar.

| Serviço | Padrão | Alterado para | Impacto se parado |
|---|---|---|---|
| `SysMain` | Automático | Manual | Sem pré-carregamento em disco (imperceptível em SSDs NVMe/SATA). |
| `WSearch` | Automático | Manual | Indexação em segundo plano pausada; busca de arquivos continua ativa. |
| `DiagTrack` | Automático | Manual | Interrompe envios de telemetria em segundo plano. |
| `XblAuthManager` | Automático | Manual | Login do Xbox Live pode levar um instante no primeiro uso. |
| `RemoteRegistry` | Automático | Manual | Desativa edição remota do Registro. |

### 03 — Desativar Windows Recall (`03_disable_recall.bat`)

**Risco: 🟢 Baixo**

Grava `DisableAIDataAnalysis = 1` nas chaves de diretiva de grupo:
- `HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI`
- `HKCU\Software\Policies\Microsoft\Windows\WindowsAI`

Por serem chaves de diretiva, podem ser removidas de forma limpa pelo script `10_undo_all.bat`. Afeta builds 24H2+ do Windows 11 (`>= 26100`).

### 04 — Reduzir Telemetria e Diagnósticos (`04_disable_telemetry.bat`)

**Risco: 🟢 Baixo**

- Define `AllowTelemetry = 0` nos caminhos de diretiva de coleta de dados do Windows.
- No Windows 11 **Home**, o sistema impõe mínimo nível `1` (Básico) mesmo com a chave em `0`.
- **Não** altera o arquivo `C:\Windows\System32\drivers\etc\hosts`, evitando bloqueio acidental do Windows Update ou Microsoft Store.

### 05 — Plano de Energia Alto Desempenho (`05_power_plan.bat`)

**Risco: 🟢 Baixo**

- Ativa Alto Desempenho e reduz latência de suspensão de USB/disco. Em notebooks na bateria, aumenta o consumo.
- Desativar a hibernação remove o arquivo `hiberfil.sys`; pode ser reativada com `10_undo_all.bat` ou `powercfg /h on`.
- Desativar a Inicialização Rápida torna o desligamento levemente mais lento, mas garante reinicialização limpa de drivers e kernel.

### 06 — Fluidez Visual e Latência (`06_visual_tweaks.bat`)

**Risco: 🟢 Baixo**

Todas as alterações ficam restritas a `HKCU` (usuário atual). O suavizador de fontes ClearType é preservado. O Explorer pode reiniciar rapidamente para aplicar as mudanças.

### 07 — Otimização de Rede e Latência TCP (`07_network_tweaks.bat`)

**Risco: 🟡 Médio**

- **Algoritmo de Nagle desativado (`TcpNoDelay` / `TcpAckFrequency`):** reduz latência em jogos, chamadas e SSH, podendo gerar leve aumento de pequenos pacotes.
- **ECN desativado:** evita descarte de pacotes em roteadores antigos que não tratam ECN corretamente.
- **`NetworkThrottlingIndex = 0xFFFFFFFF`:** remove limitação de largura de banda do Windows durante reprodução multimídia.

### 08 — Privacidade Avançada (`08_privacy_tweaks.bat`)

**Risco: 🟢 Nenhum**

Atua em `HKCU` e chaves de diretiva para ID de publicidade, sugestões do Menu Iniciar e histórico de digitação. Permissões de câmera e microfone permanecem intocadas em Configurações → Privacidade.

### 09 — Limpeza de Inicialização (`09_startup_cleanup.bat`)

**Risco: 🟢 Baixo**

Remove chaves de atraso artificial na inicialização (`Serialize\StartupDelayInMSec`) sem apagar aplicativos do usuário.

### 10 — Reverter Tudo (`10_undo_all.bat`)

**Risco: 🟢 Nenhum**

Reverte as alterações removendo chaves de diretiva adicionadas, restaurando o tipo padrão dos serviços (`auto` / `demand`), restaurando o plano Equilibrado e devolvendo os efeitos visuais para *"Deixar o Windows decidir"*.

### 11 — Remover Bloatware & Apps UWP (`11_remove_bloatware.bat`)

**Risco: 🟢 Baixo**

Remove aplicativos UWP promocionais pré-instalados via PowerShell sem afetar componentes centrais do sistema. Apps da Microsoft Store podem ser reinstalados normalmente quando desejado.

### 12 — Limpeza Profunda de Cache e Temporários (`12_system_cleanup.bat`)

**Risco: 🟢 Nenhum**

Esvazia pastas temporárias oficiais (`%TEMP%`, `C:\Windows\Temp`), limpa cache DNS, cache antigo de downloads do Windows Update e dumps temporários com segurança.

### 13 — Debloat Completo do Windows 11 (`13_win11_debloat.bat`)

**Risco: 🟡 Médio**

Combina remoção de bloatware UWP com desativação do Copilot, Recall, Widgets da barra de tarefas e sugestões patrocinadas. Como desativa vários recursos ao mesmo tempo, crie antes um Ponto de Restauração (`01_restore_point.bat`); os aplicativos da Store continuam disponíveis para reinstalação.

### 14 — Verificador de Arquivos do Sistema (`14_repair_sfc.bat`)

**Risco: 🟢 Nenhum (Diagnóstico/Reparo)**

Executa `sfc /scannow` nativo para validar e restaurar arquivos protegidos do Windows. Operação segura, podendo levar alguns minutos.

### 15 — Reparo da Imagem do Sistema DISM (`15_repair_dism.bat`)

**Risco: 🟢 Baixo**

Executa `DISM /Online /Cleanup-Image /CheckHealth` e `/RestoreHealth` para reparar o repositório de componentes do Windows.

### 16 — Verificação Online do Disco (`16_repair_chkdsk.bat`)

**Risco: 🟢 Nenhum (Verificação Online)**

Executa `chkdsk %SystemDrive% /scan` em modo online sem travar o volume nem exigir reinicialização imediata. Caso detecte falhas, orienta executar `/f` no próximo boot.

### 17 — Reparo dos Componentes do Windows Update (`17_repair_wu_reset.bat`)

**Risco: 🟢 Baixo**

Para temporariamente `wuauserv`, `bits` e `cryptsvc`, limpa os caches `SoftwareDistribution\Download` e `catroot2` e reinicia os serviços. Não remove atualizações já instaladas.

### 18 — Limpar Cache DNS & Rede (`18_network_flush_dns.bat`)

**Risco: 🟢 Nenhum**

Executa `ipconfig /flushdns`, `ipconfig /registerdns`, `netsh interface ip delete arpcache` e `nbtstat -R` sem derrubar a conexão ativa.

### 19 — Desativar Economia de Energia Ethernet / EEE (`19_network_disable_eee.bat`)

**Risco: 🟢 Baixo**

Desativa Energy-Efficient Ethernet (`*EEE` / `EEELinkAdvertisement`), Green Ethernet, `PowerSavingMode` e suspensão do dispositivo (`PnPCapabilities = 24`) em adaptadores Ethernet físicos via PowerShell, evitando quedas breves ou latência por economia de energia. Aumenta minimamente o consumo da placa de rede em repouso; reversível via `10_undo_all.bat`.
