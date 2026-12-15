<p align="center">
  <img src="./assets/banner.svg" alt="BitShift — Modern Windows Telemetry & Optimization" width="100%" />
</p>

> Aplicativo desktop nativo para Windows (v4.5), desenvolvido em C# e WPF, com telemetria de hardware, ferramentas de otimização e interface bilíngue em português brasileiro e inglês.

[🇺🇸 English](./README.md) · [🇧🇷 Português (Brasil)](./README.pt-BR.md)

**Desenvolvimento:** [Alyson Araújo](https://github.com/Alyson256) · [Repositório](https://github.com/Alyson256/Bitshift) · [Apoiar via Ko-fi](https://ko-fi.com/alyson256)

## Documentação

> **Leitura recomendada:** Antes de executar ajustes ou limpezas no modo Release, leia os guias na pasta [`docs/`](./docs/) para esclarecer os métodos de engenharia adotados, os riscos detalhados de cada script (incluindo conflitos com antivírus/monitores de Registro 24h) e as recomendações de uso no Windows.

- [Métodos de Engenharia e Arquitetura](./docs/METHODS_pt-BR.md) · [English](./docs/METHODS.md)
- [Riscos e Detalhes dos Ajustes](./docs/RISKS_pt-BR.md) · [English](./docs/RISKS.md)
- [Dicas de Instalação Limpa do Windows](./docs/TIPS_pt-BR.md) · [English](./docs/TIPS.md)

## Sobre o projeto

O BITSHIFT é um aplicativo WPF nativo e leve, organizado com MVVM e injeção de dependências. A interface consome contratos de serviço; em modo Debug, implementações mock permitem testar cenários normais, lentos, vazios, de erro e de UAC negado sem executar scripts nem alterar o Windows.

O aplicativo opera estritamente em espaço de usuário (Ring-3), sem drivers de kernel, sem animações contínuas de UI e sem efeitos pesados de desfoque/blur.

## Funcionalidades atuais

- **Visão Geral:** grade 2×2 unificada (CPU, GPU, RAM e Armazenamento) com barras planas, gaveta expansível de **Especificações Gerais**, **Copiar especificações**, **Exportar** (`.json` / `.txt` escolhido pelo usuário) e leitura ao vivo que pausa automaticamente ao minimizar ou trocar de aba.
- **PC Boost:** troca de perfis de energia (`Economia`, `Equilibrado`, `Alto Desempenho`), limpeza segura de caches/temporários por idade em dias e limpeza de RAM restrita ao próprio processo do BITSHIFT.
- **Ajustes de Sistema:** scripts de otimização agrupados por categoria (`01`–`13`, incluindo Ponto de Restauração, debloat do Windows 11 e reversão completa via `10_undo_all.bat`) com console de saída em tempo real.
- **Barra Superior:** alternância instantânea de idioma (`PT`/`EN`), tema (`Claro`/`Escuro`) e chip de privilégios (`Admin Ativo` / `Modo padrão`) diretamente na `TitleBar`.
- **Configurações:** minimização para bandeja do sistema via Win32 nativo (`Shell_NotifyIconW`), sincronização com a cor de destaque do Windows 10/11 ou escolha de cor personalizada, checagem de atualizações ao iniciar e taxa de atualização da telemetria (`1s` / `2s` / `5s`).
- **Sobre & Suporte:** exibe plataforma, versão v4.5 do aplicativo, modo de execução, licença MIT, repositório oficial e apoio via Ko-fi.

O serviço de telemetria exibe apenas dados reais fornecidos pelas APIs Win32/WMI, sem estimar temperatura de CPU/GPU ou latência DPC/ISR.

## Tecnologias

- C# 13 e .NET 10 (`net10.0-windows10.0.19041.0`)
- WPF, XAML e WPF-UI (`4.3.0`)
- MVVM com `CommunityToolkit.Mvvm` e `Microsoft.Extensions.DependencyInjection`
- Interop nativo Win32 (`Shell_NotifyIconW`, `HwndSource`, `dwmapi.dll`, `kernel32.dll`, `psapi.dll`) e leitura WMI única na inicialização
- Preferências locais em `%LocalAppData%\Bitshift\bitshift_settings.json` e log de falhas críticas em `%LocalAppData%\Bitshift\crash.log`

## Requisitos

- Windows 10 (build 19041 ou superior) ou Windows 11
- .NET 10 SDK
- Visual Studio 2022/2026 (carga de desenvolvimento desktop .NET) ou VS Code com o .NET 10 SDK instalado

## Compilar e executar

Execute os comandos na raiz do repositório, usando PowerShell:

```powershell
dotnet restore .\Bitshift.slnx
dotnet build .\Bitshift.slnx --configuration Debug
dotnet run --project .\src\Bitshift\Bitshift.csproj --configuration Debug
```

Uma compilação Debug usa serviços mock por padrão. A configuração Release usa serviços reais por padrão; operações em **PC Boost** e **Ajustes de Sistema** podem consultar ou alterar o Windows.

## Download e verificação

O workflow de release gera `Bitshift-win-x64-portable.zip` e `SHA256SUMS.txt`. Baixe os dois arquivos da página de Releases ou do artefato `Bitshift-win-x64` de uma execução manual do workflow e mantenha-os na mesma pasta.

Para conferir o SHA-256 do arquivo ZIP no PowerShell:

```powershell
$checksum = Select-String -Path .\SHA256SUMS.txt -Pattern '^\s*([0-9a-fA-F]{64})\s+Bitshift-win-x64-portable\.zip$' | Select-Object -First 1
if (-not $checksum) { throw "Hash do ZIP não encontrado em SHA256SUMS.txt." }
$expected = $checksum.Matches[0].Groups[1].Value
$actual = (Get-FileHash .\Bitshift-win-x64-portable.zip -Algorithm SHA256).Hash
if ($actual -ne $expected) { throw "O hash não confere; não execute o arquivo." }
"SHA-256 verificado."
```

O executável ainda não é assinado digitalmente. O SmartScreen ou o antivírus pode exibir um alerta; confirme a origem do download e o hash antes de executar.

### Testar o workflow sem publicar um Release

No GitHub, abra **Actions → Build and Release Windows Desktop App → Run workflow**, escolha a branch desejada (ex.: `Interface-UIUX`) e mantenha a versão de teste `0.0.0-dev` (ou informe outra versão válida). Essa execução compila e disponibiliza o artefato `Bitshift-win-x64`, mas não cria nem publica um GitHub Release.

## Modo mock

Os mocks fornecem dados de exemplo e simulam telemetria, especificações, otimizações, ajustes, atualizações, saída de scripts e resultados de UAC. O mock de execução de scripts nunca executa comandos. Configurações, localização, tema/cor de destaque do Windows, bandeja Win32 e diálogos WPF continuam reais.

Defina as variáveis no PowerShell antes de iniciar o aplicativo (ou execute `.\test.bat`):

```powershell
$env:BITSHIFT_MOCK_SCENARIO = "slow"
$env:BITSHIFT_MOCK_DELAY_MS = "1000"
$env:BITSHIFT_MOCK_UPDATE_AVAILABLE = "true"
dotnet run --project .\src\Bitshift\Bitshift.csproj --configuration Debug
```

| Variável | Valores | Uso |
|---|---|---|
| `BITSHIFT_USE_MOCK_SERVICES` | `true` ou `false` | Substitui o padrão (mock em Debug, real em Release). |
| `BITSHIFT_MOCK_SCENARIO` | `normal`, `slow`, `empty`, `error`, `uac-denied` | Simula estados comuns da interface. |
| `BITSHIFT_MOCK_DELAY_MS` | `0` a `30000` | Define o atraso simulado em milissegundos. |
| `BITSHIFT_MOCK_UPDATE_AVAILABLE` | `true` ou `false` | Simula uma atualização disponível. |

O cenário `slow` impõe pelo menos 2,5 segundos de atraso. Para evitar operações reais, mantenha `BITSHIFT_USE_MOCK_SERVICES=true` e execute em Debug.

## Estrutura do projeto

```text
├── docs/                   # Métodos de engenharia, riscos e dicas de instalação
├── src/Bitshift/
│   ├── Models/             # Dados e resultados usados pelos serviços e pela UI
│   ├── Services/
│   │   ├── Abstractions/   # Contratos consumidos pelos ViewModels
│   │   ├── Localization/   # Textos em inglês e português
│   │   └── Mocks/          # Implementações simuladas para desenvolvimento
│   ├── Scripts/            # Scripts .BAT usados em Ajustes de Sistema
│   ├── Themes/             # ResourceDictionaries Claro/Escuro, tipografia e controles
│   ├── ViewModels/         # Estado e comandos da interface
│   └── Views/              # Telas WPF
```

O registro de dependências e a seleção entre mocks e serviços reais ficam em `src\Bitshift\App.xaml.cs`.

## Idiomas da interface

O código de idioma `en` representa inglês; `pt` representa português brasileiro. As traduções ficam em `src\Bitshift\Services\Localization\`. Ao adicionar um texto, inclua as duas traduções e registre as novas chaves na classe de traduções apropriada.

## Uso responsável

Os serviços reais e scripts podem consultar ou alterar configurações do Windows. Revise os riscos em [docs/RISKS_pt-BR.md](./docs/RISKS_pt-BR.md), crie um Ponto de Restauração antes de aplicar alterações, evite usar outros otimizadores ou guardas de Registro simultaneamente (incluindo monitores comportamentais 24h como Kaspersky, que podem bloquear ou reverter gravações no Registro/serviços) e conceda elevação pelo UAC somente quando necessário. Os mocks de Debug não executam os scripts.
