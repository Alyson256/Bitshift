# Métodos de Engenharia e Arquitetura

> Princípios de projeto, telemetria de baixo custo e limites de segurança adotados no BITSHIFT v4.5.

[🇺🇸 English](./METHODS.md) · [🇧🇷 Português (Brasil)](./METHODS_pt-BR.md)

---

## 1. Operação em User-Mode (Ring-3) & Anti-Cheat Safe

O BITSHIFT opera exclusivamente em espaço de usuário (Ring-3):

- **Zero drivers de kernel:** nenhum driver não assinado (`WinRing0.sys` etc.) é carregado ou instalado.
- **Limpeza de RAM (Standby List) sem pico de disco:** em builds Release, a limpeza de RAM no **PC Boost** e na bandeja chama `NtSetSystemInformation(SystemMemoryListInformation)` (`ntdll.dll`) exclusivamente com `MemoryPurgeStandbyList` e `MemoryPurgeLowPriorityStandbyList` (`SeProfileSingleProcessPrivilege`), além de `GC.Collect()` e `EmptyWorkingSet` apenas no próprio processo do BITSHIFT. Evita propositalmente `MemoryFlushModifiedList`, `SetSystemFileCacheSize` e `EmptyWorkingSet` em processos de terceiros para não gerar picos de disco nem interferir em jogos ou anti-cheats. Desativada no modo Mock/Debug.
- **Elevação UAC explícita:** o manifesto usa `asInvoker` por padrão; privilégios de Administrador só são solicitados quando o usuário clica no chip **Modo padrão** ou aplica scripts que exigem elevação em **Ajustes de Sistema**.

---

## 2. Interface Leve & Zero Animações

- **Sem animações contínuas nem blur:** `WindowBackdropType.None` evita sobrecarga de composição DWM (Mica/Acrylic), e os controles usam transições instantâneas sem `Storyboard` nem gráficos contínuos.
- **Tokens dinâmicos de tema:** as paletas clara (`Themes/Theme.Light.xaml`) e escura (`Themes/Theme.Dark.xaml`) alternam em tempo real via `DynamicResource`, mantendo contraste de texto legível e sincronização com a cor de destaque do Windows (`DwmGetColorizationColor`, `DWM\AccentColor` / `AccentPalette` e `SystemEvents.UserPreferenceChanged`).

---

## 3. Telemetria O(1) & Polling Inteligente

`WmiTelemetryService` e `SystemSpecService` priorizam baixo consumo de CPU e RAM:

- **Varredura estática única:** especificações de hardware são lidas uma única vez via WMI/Win32 na abertura da aba e mantidas em memória.
- **Contadores diretos:** CPU via `PerformanceCounter` nativo com fallback para `Kernel32.GetSystemTimes`; RAM via `GlobalMemoryStatusEx`; GPU/Disco via contadores WDDM / `PhysicalDisk`.
- **Pausa automática:** na **Visão Geral**, o `PeriodicTimer` respeita o intervalo configurado (`1s`, `2s` ou `5s` em Configurações) e pausa automaticamente ao minimizar, enviar para bandeja ou trocar de aba.

---

## 4. Bandeja do Sistema Nativa em Win32 (`Shell_NotifyIconW`)

`TrayIconService` implementa o ícone de bandeja via P/Invoke puro (`Shell_NotifyIconW` com `NOTIFYICON_VERSION_4` e janela oculta via `HwndSource`):

- Zero dependência de `System.Windows.Forms` ou `System.Drawing`.
- Trata recriação da barra de tarefas (`TaskbarCreated`), DPI por monitor, menu de contexto em tema claro/escuro e liberação determinística (`NIM_DELETE`) ao encerrar.

---

## 5. Reversibilidade, Transparência & Diagnóstico

- **Pontos de Restauração e Reversão:** `01_restore_point.bat` cria um Ponto de Restauração nativo antes das mudanças e `10_undo_all.bat` remove chaves de diretiva para restaurar os padrões do Windows.
- **Exportação sob controle do usuário:** **Visão Geral → Exportar** grava `.json` ou `.txt` apenas no caminho escolhido via `SaveFileDialog`.
- **Registro de falhas locais:** exceções não tratadas são gravadas localmente em `%LocalAppData%\Bitshift\crash.log`, sem envio externo de dados.
- **Desenvolvimento seguro via Mocks:** em Debug, `App.xaml.cs` ativa serviços mock por padrão (`BITSHIFT_MOCK_SCENARIO=normal|slow|empty|error|uac-denied`) para testar todos os estados da interface sem tocar no sistema.
