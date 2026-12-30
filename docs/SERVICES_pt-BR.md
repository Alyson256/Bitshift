<p align="left">
  <a href="../README.pt-BR.md"><img src="https://img.shields.io/badge/%E2%86%90_Voltar_ao-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Voltar ao README" /></a>
  <a href="./SERVICES_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-0078D4?style=flat-square" alt="Português (BR)" /></a>
  <a href="./SERVICES.md"><img src="https://img.shields.io/badge/Lang-English-111A2E?style=flat-square" alt="English" /></a>
</p>

# Arquitetura de Serviços e Contratos — BitShift

> [!NOTE]
> Toda a camada de interface (WPF-UI / ViewModels) consome exclusivamente **contratos (interfaces)** registrados via Injeção de Dependência (DI). Nenhuma `View` executa chamadas diretas de sistema, WMI ou P/Invoke.

---

## 1. Catálogo de Serviços Principais

| Serviço / Camada | Responsabilidade | APIs / Mecanismo | Privilégio |
| :--- | :--- | :--- | :--- |
| **Telemetria de Hardware** | Coleta de CPU, GPU, RAM e Armazenamento com *polling* pausado quando minimizado ou fora da aba ativa | Win32 / WMI / Performance Counters | Padrão (User) |
| **PC Boost & Memória** | Troca de planos de energia (`Eco`, `Balanced`, `High Performance`), limpeza de temporários e purga de *Standby List* | `powercfg`, Win32 File I/O, `ntdll.dll` (`NtSetSystemInformation`) | Sob demanda (UAC) |
| **Catálogo de Tweaks** | Execução isolada, verificação SHA-256 e reversão dos 18 ajustes modulares selecionáveis (mais `00_run_all.bat` e `10_undo_all.bat`) com Ponto de Restauração | Process runner isolado / WMI `SystemRestore` | Elevado (UAC) |
| **Bandeja Nativa (System Tray)** | Ícone, menu de contexto e minimização com baixo consumo de RAM sem dependências externas de WinForms | P/Invoke (`Shell_NotifyIconW`) | Padrão (User) |
| **Verificação de Atualizações** | Consulta assíncrona à API de Releases do GitHub (`UpdateCheckService`) com validação de versão | `HttpClient` (GitHub Releases API) | Padrão (User) |
| **Localização & Tema** | Alternância em tempo real entre PT-BR / EN e sincronização de tema claro/escuro com a cor de destaque do Windows | ResourceDictionaries / WPF-UI | Padrão (User) |

---

## 2. Estratégia Mock-First (Debug vs. Release)

> [!TIP]
> Use `mock.bat` na raiz do repositório para validar rapidamente todos os fluxos de UI sem risco de modificar o Windows.

* **Modo `Release` (`release.bat`):** o container de DI resolve as implementações reais (Win32, WMI, `ntdll.dll` e execução de scripts).
* **Modo `Debug` (`mock.bat`):** o container injeta implementações simuladas (*mocks*), permitindo testar cenários de borda de forma determinística:
  * **Normal:** leituras estáveis de hardware e operações concluídas.
  * **Lento (*Slow*):** latência simulada para validar estados de carregamento e responsividade da UI.
  * **Vazio (*Empty*):** ausência de sensores ou métricas indisponíveis.
  * **Erro (*Error*):** falhas de leitura/execução e tratamento de exceções sem travar a aplicação.
  * **UAC Negado (*UAC-Denied*):** cancelamento de elevação pelo usuário com degradação graciosa.

---

## 3. Garantias de Segurança (Ring-3)

> [!IMPORTANT]
> Nenhuma implementação de serviço carrega drivers `.sys`, intercepta syscalls em modo kernel ou mantém serviços residentes em segundo plano após o encerramento do BitShift.

1. **Elevação sob demanda:** operações somente-leitura (como telemetria básica e exportação `.json`/`.txt`) funcionam sem permissão de administrador.
2. **Transparência e reversibilidade:** alterações no sistema passam por contratos auditáveis e oferecem reversão ou Ponto de Restauração antes da aplicação.
3. **Baixo impacto em segundo plano:** o *polling* de sensores é suspenso automaticamente quando a janela está minimizada na bandeja ou em outra aba.
