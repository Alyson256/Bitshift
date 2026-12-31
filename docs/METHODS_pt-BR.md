<p align="left">
  <a href="../README.pt-BR.md"><img src="https://img.shields.io/badge/%E2%86%90_Voltar_ao-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Voltar ao README" /></a>
  <a href="./METHODS_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-0078D4?style=flat-square" alt="Português (BR)" /></a>
  <a href="./METHODS.md"><img src="https://img.shields.io/badge/Lang-English-111A2E?style=flat-square" alt="English" /></a>
</p>

# Métodos de Engenharia e Arquitetura

> [!NOTE]
> Princípios de projeto, telemetria de baixo custo e limites de segurança adotados no **BitShift v4.5**.

---

## 1. Operação em User-Mode (Ring-3) & Anti-Cheat Safe

> [!IMPORTANT]
> O BitShift opera exclusivamente em espaço de usuário (**Ring-3**). Nenhum driver de kernel não assinado (`WinRing0.sys` etc.) é carregado, extraído ou instalado no Windows.

* **Limpeza segura de cache de RAM em User-Mode:** em builds **Release**, a limpeza de RAM no **PC Boost** e na bandeja utiliza apenas APIs oficiais do Windows:
  * `NtSetSystemInformation(SystemMemoryListInformation)` (`ntdll.dll`) para purgar listas *Modified* e *Standby* quando elevado (`SeProfileSingleProcessPrivilege`);
  * `SetSystemFileCacheSize` (`kernel32.dll`, `SeIncreaseQuotaPrivilege`) para aparar o cache de arquivos do sistema;
  * `GC.Collect()` e `EmptyWorkingSet` (`psapi.dll`) nos processos de usuário acessíveis, ignorando automaticamente processos protegidos, do sistema e anti-cheats.
  * Desativada em builds **Mock / Debug**.
* **Elevação UAC explícita:** o manifesto usa `asInvoker` por padrão; privilégios de Administrador só são solicitados quando o usuário clica no chip **Modo padrão** ou aplica scripts que exigem elevação em **Ajustes de Sistema**.

---

## 2. Interface Leve & Zero Animações

* **Sem animações contínuas nem blur:** `WindowBackdropType.None` evita sobrecarga de composição DWM (Mica/Acrylic), e os controles utilizam transições instantâneas sem `Storyboard` nem gráficos contínuos em tempo real.
* **Tokens dinâmicos de tema:** as paletas clara (`Themes/Theme.Light.xaml`) e escura (`Themes/Theme.Dark.xaml`) alternam em tempo real via `DynamicResource`, preservando contraste legível e sincronização com a cor de destaque do Windows (`DwmGetColorizationColor`, `DWM\AccentColor` / `AccentPalette` e `SystemEvents.UserPreferenceChanged`).

---

## 3. Telemetria O(1) & Polling Inteligente

`WmiTelemetryService` e `SystemSpecService` foram projetados para manter o impacto em CPU e RAM próximo de zero:

| Componente / Métrica | Estratégia / API | Comportamento |
| :--- | :--- | :--- |
| **Especificações (`SystemSpecService`)** | WMI / Win32 | Varredura estática única na abertura da aba, mantida em cache de memória. |
| **CPU** | `PerformanceCounter` nativo (fallback: `Kernel32.GetSystemTimes`) | Leitura direta em O(1), sem varreduras pesadas de processos. |
| **RAM** | `GlobalMemoryStatusEx` | Consulta direta à estrutura nativa de memória do sistema. |
| **GPU & Disco** | Contadores WDDM / `PhysicalDisk` | Métricas de uso e armazenamento lidas via contadores nativos. |
| **Agendador (`PeriodicTimer`)** | Intervalo configurável (`1s`, `2s` ou `5s`) | Pausa automaticamente ao minimizar, enviar para a bandeja ou trocar de aba. |

---

## 4. Bandeja do Sistema Nativa em Win32 (`Shell_NotifyIconW`)

`TrayIconService` implementa o ícone da bandeja via P/Invoke puro (`Shell_NotifyIconW` com `NOTIFYICON_VERSION_4` e janela oculta via `HwndSource`):

* **Zero dependências legadas:** não carrega `System.Windows.Forms` nem `System.Drawing`.
* **Resiliência de sessão:** trata recriação da barra de tarefas (`TaskbarCreated`), escala DPI por monitor, menu de contexto em tema claro/escuro e remoção determinística (`NIM_DELETE`) ao encerrar.

---

## 5. Reversibilidade, Integridade & Isolamento por Usuário

* **Pontos de Restauração e Reversão:** `01_restore_point.bat` cria um Ponto de Restauração nativo antes das alterações e `10_undo_all.bat` remove chaves de diretiva e restaura os padrões do Windows.
* **Guarda SHA-256 Anti-TOCTOU nos Scripts:** todos os 24 arquivos `.bat` empacotados (`20` scripts principais + `4` auxiliares em `_lib/`) têm o hash SHA-256 validado antes da execução e são copiados para um diretório temporário isolado por ACL do usuário.
* **P/Invoke Endurecido & Segurança NTFS:** chamadas Win32 ficam isoladas em `Services/Native/*` com `[LibraryImport]` e `DefaultDllImportSearchPaths(DllImportSearchPath.System32)` (prevenção de *DLL Search Order Hijacking*), binários nativos são resolvidos exclusivamente a partir do `System32` e a varredura de arquivos bloqueia NTFS junctions/symlinks.
* **Exportação sob controle do usuário & log local:** **Visão Geral → Exportar** grava `.json` ou `.txt` exclusivamente no caminho escolhido via `SaveFileDialog`. Exceções não tratadas são gravadas localmente em `%LocalAppData%\Bitshift\crash.log` protegido por ACL por usuário, com redação de caminhos do perfil, limite de tamanho e zero telemetria externa.

> [!TIP]
> **Desenvolvimento seguro via Mocks:** em modo **Debug**, `App.xaml.cs` ativa serviços simulados por padrão. Defina a variável de ambiente `BITSHIFT_MOCK_SCENARIO=normal|slow|empty|error|uac-denied` (ou execute `mock.bat`) para validar todos os estados da interface sem tocar no sistema.
