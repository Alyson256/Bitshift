<p align="left">
  <a href="../README.pt-BR.md"><img src="https://img.shields.io/badge/%E2%86%90_Voltar_ao-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Voltar ao README" /></a>
  <a href="./RISKS_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-0078D4?style=flat-square" alt="Português (BR)" /></a>
  <a href="./RISKS.md"><img src="https://img.shields.io/badge/Lang-English-111A2E?style=flat-square" alt="English" /></a>
</p>

# Riscos e Detalhes das Operações

> [!NOTE]
> Detalhamento transparente do que cada ação do **PC Boost** e cada script de **System Tweaks** (`01`–`19`) modifica no Windows, quais áreas do sistema são tocadas e o nível de risco associado.

| Nível de Risco | Significado |
| :--- | :--- |
| 🟢 **Nenhum** | Diagnósticos somente-leitura, comandos oficiais de reparo/limpeza de cache ou ações de reversão. |
| 🟢 **Baixo** | Ajustes reversíveis, limpeza de temporários ou serviços alterados para inicialização manual com impacto mínimo. |
| 🟡 **Médio** | Alterações combinadas de múltiplos recursos, ajustes na pilha de rede ou operações sensíveis a monitores de segurança 24/7. |

---

## Antivírus, Monitores de Registro 24/7 e Otimizadores Concorrentes

**Risco: 🟡 Médio (Operacional / Estado Parcial)**

> [!WARNING]
> Como o BitShift ainda é um build open-source sem assinatura digital (enquanto constrói a adoção pública exigida para certificação gratuita via SignPath Foundation — veja [`SECURITY.md`](../SECURITY.md#code-signing--windows-smartscreen-notice)), o Windows pode exibir um alerta do **SmartScreen** na primeira execução. Além disso, como o módulo **System Tweaks** invoca ferramentas nativas do Windows (`cmd.exe`, `reg.exe`, `sc.exe`, `powershell.exe`, `powercfg.exe`) a partir do `System32` para alterar chaves em `HKLM`/`HKCU` e serviços, **monitores comportamentais 24/7 e mecanismos HIPS** (como **Kaspersky System Watcher**, Bitdefender Advanced Threat Defense ou outras proteções de endpoint/registro) podem interceptar ou reverter mudanças no meio da execução.

* **Ações bloqueadas ou colocadas em quarentena:** escudos comportamentais podem interromper gravações específicas no Registro ou etapas de scripts, deixando um ajuste **parcialmente aplicado**.
* **Sobrescritas silenciosas 24/7:** outros otimizadores, suítes de fabricantes ou agentes de política corporativa podem reverter planos de energia, parâmetros de rede ou chaves de telemetria em agendamentos ou na reinicialização.
* **Interferência na reversão:** o `10_undo_all.bat` também remove chaves de Diretiva de Grupo em `HKLM` e restaura serviços; se o antivírus bloqueá-lo, as configurações permanecerão inalteradas até que a execução seja permitida.

> [!TIP]
> **Boas práticas antes de aplicar alterações:**
> 1. Nunca execute múltiplos otimizadores ou utilitários de registro ao mesmo tempo.
> 2. Sempre confira o ZIP da release usando `SHA256SUMS.txt` antes de aprovar alertas no seu antivírus.
> 3. Execute o `01_restore_point.bat` primeiro e acompanhe o console ao vivo em **System Tweaks** para verificar mensagens de `Access denied` ou códigos de saída diferentes de zero.

---

## Ações do PC Boost

### Limpeza de RAM e Cache Standby do Sistema
**Risco: 🟢 Baixo**

Em compilações **Release**, solicita os privilégios `SeProfileSingleProcessPrivilege` e `SeIncreaseQuotaPrivilege` para limpar as listas de páginas *Standby* e *Modified* do Windows via `NtSetSystemInformation` (`ntdll.dll`), reduz o cache de arquivos do sistema via `SetSystemFileCacheSize`, executa `GC.Collect()` e chama `EmptyWorkingSet` (`psapi.dll`) nos processos de usuário acessíveis (processos protegidos, de sistema e anti-cheat são ignorados com segurança caso o acesso seja negado).

* Sem privilégios de Administrador, apenas os *working sets* acessíveis do usuário são aparados.
* Desativado em compilações **Mock / Debug**.
* Pode causar breves leituras em disco (*page-in*) enquanto aplicativos ativos recarregam páginas necessárias.

### Arquivos Antigos e Limpeza Segura do Sistema
**Risco: 🟢 Baixo**

Escaneia e remove apenas as categorias opt-in escolhidas pelo usuário: temporários (`%TEMP%`, `C:\Windows\Temp`), cache de miniaturas/ícones e Direct3D do Windows, cache de download do Windows Update, logs `.log` antigos / dumps de falha e — somente quando selecionado — artefatos temporários de downloads incompletos em `Downloads` (`.crdownload`, `.opdownload`, `.part`, `.tmp`, `.temp` mais antigos que `7`, `15`, `30` ou `90` dias, enviados para a **Lixeira** em vez de apagados permanentemente). Documentos pessoais nunca são tocados, symlinks/NTFS junctions são ignorados e arquivos bloqueados em uso pelo Windows são pulados com segurança.

### Modos de Energia do Sistema (`Eco` / `Balanced` / `High Performance`)
**Risco: 🟢 Baixo**

Alterna o esquema de energia ativo do Windows via `powercfg`. Planos de maior desempenho podem aumentar o consumo de energia e o ruído das ventoinhas em notebooks na bateria; retornar para **Balanced** ou **Eco** tem efeito imediato.

---

## Scripts de System Tweaks (`src/Bitshift/Scripts/`)

> [!IMPORTANT]
> Comece sempre pelo **`01_restore_point.bat`** antes de combinar vários ajustes. A maioria das alterações de registro, serviços, energia e visual pode ser desfeita a qualquer momento via **`10_undo_all.bat`**.

### 01 — Criar Ponto de Restauração (`01_restore_point.bat`)
**Risco: 🟢 Nenhum**

Cria um ponto de restauração nativo do Windows (`WMI` / `Checkpoint-Computer`) antes de aplicar mudanças no Registro ou serviços. Exige privilégios de Administrador e a Proteção do Sistema ativada na unidade principal.

### 02 — Serviços → Manual (`02_services_manual.bat`)
**Risco: 🟢 Baixo**

Define `start=demand` (Manual), e **não** `start=disabled`. Os serviços continuam iniciando sob demanda sempre que o Windows ou algum aplicativo solicitar explicitamente.

| Serviço | Padrão | Alterado para | Impacto quando parado |
| :--- | :--- | :--- | :--- |
| `SysMain` | Automático | Manual | Sem pré-carregamento em segundo plano (efeito desprezível em SSDs NVMe/SATA). |
| `WSearch` | Automático | Manual | Indexação em segundo plano pausada; a busca de arquivos continua funcionando. |
| `DiagTrack` | Automático | Manual | Interrompe envios de telemetria em segundo plano. |
| `XblAuthManager` | Automático | Manual | O login no Xbox Live pode solicitar confirmação ou levar um instante ao abrir pela primeira vez. |
| `RemoteRegistry` | Automático | Manual | Desativa a edição remota do Registro. |

### 03 — Desativar Windows Recall (`03_disable_recall.bat`)
**Risco: 🟢 Baixo**

Grava `DisableAIDataAnalysis = 1` nas chaves de Diretiva de Grupo:
* `HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI`
* `HKCU\Software\Policies\Microsoft\Windows\WindowsAI`

São chaves de política que podem ser removidas de forma limpa via `10_undo_all.bat`. Afeta compilações do Windows 11 24H2+ (`>= 26100`).

### 04 — Desativar Telemetria (`04_disable_telemetry.bat`)
**Risco: 🟢 Baixo**

* Define `AllowTelemetry = 0` nas políticas de `DataCollection` do Windows.
* No Windows 11 **Home**, a Microsoft impõe o nível mínimo `1` (Básico) mesmo quando configurado como `0`.
* **Não** edita `C:\Windows\System32\drivers\etc\hosts`, evitando bloqueios acidentais no Windows Update ou CDNs da Microsoft Store.

### 05 — Plano de Energia Alto Desempenho (`05_power_plan.bat`)
**Risco: 🟢 Baixo**

* Ativa o plano canônico de Alto Desempenho sem criar planos duplicados órfãos e reduz a latência de suspensão de USB/disco em tomada AC (aumenta o consumo em repouso em notebooks fora da tomada).
* **A hibernação é preservada por padrão** em execuções automáticas/via interface (`AUTO_CONFIRM`) para proteger notebooks na bateria; só é desativada (`hiberfil.sys` removido) mediante confirmação explícita, podendo ser reativada via `10_undo_all.bat` ou `powercfg /h on`.
* Desativar a Inicialização Rápida torna o desligamento a frio ligeiramente mais lento em troca de uma inicialização mais limpa de kernel e drivers no boot.

### 06 — Ajustes Visuais (`06_visual_tweaks.bat`)
**Risco: 🟢 Baixo**

Todas as alterações atuam apenas em `HKCU` (usuário atual). A suavização de fontes ClearType é preservada. O Windows Explorer pode reiniciar brevemente para aplicar imediatamente os atrasos reduzidos de menu e barra de tarefas.

### 07 — Ajustes de Rede (`07_network_tweaks.bat`)
**Risco: 🟡 Médio**

* **Algoritmo de Nagle desativado (`TcpNoDelay` / `TcpAckFrequency`):** reduz latência em jogos, chamadas de voz e SSH, com pequeno aumento na sobrecarga de pacotes curtos.
* **ECN desativado:** evita perda de pacotes em roteadores domésticos mais antigos que tratam mal as flags ECN.
* **`NetworkThrottlingIndex = 0xFFFFFFFF`:** remove a limitação de banda em segundo plano aplicada pelo Windows para fluxos multimídia.

### 08 — Ajustes de Privacidade (`08_privacy_tweaks.bat`)
**Risco: 🟢 Nenhum**

Atua em `HKCU` e chaves de Diretiva de Grupo para ID de publicidade, sugestões no menu Iniciar e telemetria de digitação. As permissões de câmera e microfone em **Configurações do Windows → Privacidade** permanecem inalteradas.

### 09 — Limpeza de Inicialização (`09_startup_cleanup.bat`)
**Risco: 🟢 Baixo**

Remove chaves de atraso artificial de inicialização (`Serialize\StartupDelayInMSec`) e audita entradas de startup sem apagar aplicativos do usuário.

### 10 — Desfazer Tudo (`10_undo_all.bat`)
**Risco: 🟢 Nenhum**

Reverte os ajustes removendo as chaves de Diretiva de Grupo adicionadas, restaurando os tipos padrão de inicialização dos serviços do Windows 11 (`auto` / `demand`), restabelecendo o plano Equilibrado e devolvendo os efeitos visuais para *"Deixar o Windows escolher"*.

### 11 — Remover Bloatware (`11_remove_bloatware.bat`)
**Risco: 🟢 Baixo**

Remove apenas bloatware promocional/Bing puro via PowerShell, preservando explicitamente aplicativos de produtividade, trabalho, mídia e jogos do usuário (Teams Work/School, Outlook, OneDrive, Xbox/Game Pass, Clipchamp, Spotify, Media Player, To Do e Power Automate). Aplicativos removidos podem ser reinstalados a qualquer momento pela Microsoft Store.

### 12 — Limpeza Profunda de Cache e Temporários (`12_system_cleanup.bat`)
**Risco: 🟢 Nenhum**

Limpa pastas temporárias oficiais do Windows (`%TEMP%`, `C:\Windows\Temp`), esvazia o cache do resolvedor DNS, remove caches antigos de download do Windows Update e limpa despejos temporários com segurança.

### 13 — Debloat Completo do Windows 11 (`13_win11_debloat.bat`)
**Risco: 🟡 Médio**

Combina a remoção de bloatware promocional UWP puro com diretivas reversíveis que desativam Copilot, Recall, Widgets da barra de tarefas e sugestões patrocinadas no Iniciar/Busca — preservando Teams (Work/School), Outlook, OneDrive, Xbox/Game Pass, Clipchamp e aplicativos de mídia do usuário.

> [!CAUTION]
> Como diversos recursos de consumo são desativados em conjunto, crie um Ponto de Restauração (`01_restore_point.bat`) antes da execução. Aplicativos individuais continuam disponíveis para reinstalação na Microsoft Store.

### 14 — Verificador de Arquivos do Sistema (`14_repair_sfc.bat`)
**Risco: 🟢 Nenhum (Leitura/Reparo)**

Executa o `sfc /scannow` nativo para verificar e reparar binários protegidos do Windows. Diagnóstico e reparo seguros; pode levar alguns minutos.

### 15 — Reparo da Imagem do Sistema DISM (`15_repair_dism.bat`)
**Risco: 🟢 Baixo**

Executa `DISM /Online /Cleanup-Image /CheckHealth` e `/RestoreHealth` para reparar o repositório de componentes do Windows usando o Windows Update ou fontes locais de forma segura.

### 16 — Verificação Online de Integridade do Disco (`16_repair_chkdsk.bat`)
**Risco: 🟢 Nenhum (Leitura/Varredura Online)**

Executa `chkdsk %SystemDrive% /scan` sem travar a unidade nem forçar reinicialização. Se encontrar corrupção, retorna um código de saída indicando que uma varredura offline `/f` na próxima reinicialização é recomendada.

### 17 — Reparar Componentes do Windows Update (`17_repair_wu_reset.bat`)
**Risco: 🟢 Baixo**

Para temporariamente `wuauserv`, `bits` e `cryptsvc`, limpa os caches de `SoftwareDistribution\Download` e `catroot2` e reinicia os serviços normalmente. Não remove atualizações já instaladas.

### 18 — Limpar DNS e Cache de Rede (`18_network_flush_dns.bat`)
**Risco: 🟢 Nenhum**

Executa `ipconfig /flushdns`, `ipconfig /registerdns`, `netsh interface ip delete arpcache` e `nbtstat -R` sem derrubar conexões de rede ativas.

### 19 — Desativar Economia de Energia Ethernet e EEE (`19_network_disable_eee.bat`)
**Risco: 🟢 Baixo**

Desativa Energy-Efficient Ethernet (`*EEE` / `EEELinkAdvertisement`), Green Ethernet, `PowerSavingMode` e desligamento do adaptador (`PnPCapabilities = 24`) em placas Ethernet físicas via PowerShell para evitar micro-quedas ou picos de latência ao sair de repouso. Aumenta ligeiramente o consumo ocioso da placa de rede; reversível via `10_undo_all.bat`.
