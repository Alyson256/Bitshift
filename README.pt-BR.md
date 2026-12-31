<a id="top"></a>

<p align="center">
  <img src="./assets/banner.pt-BR.svg" alt="BitShift – Telemetria e Otimização Moderna para Windows" width="100%" />
</p>

<p align="center">
  <a href="https://github.com/Alyson256/Bitshift/releases/latest"><img src="https://img.shields.io/badge/Download-v4.5_Beta-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Baixar última versão" /></a>
  <img src="https://img.shields.io/badge/.NET-10-0B111E?style=flat-square&logo=dotnet&logoColor=38BDF8" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Arquitetura-User--Mode_(Ring--3)-0B111E?style=flat-square&logo=shield&logoColor=10B981" alt="User-Mode Ring-3" />
  <a href="./LICENSE.md"><img src="https://img.shields.io/badge/Licen%C3%A7a-MIT-0B111E?style=flat-square&logoColor=38BDF8" alt="Licença MIT" /></a>
  <a href="./docs/DONATE_pt-BR.md"><img src="https://img.shields.io/badge/Apoiar-Projeto-111A2E?style=flat-square&logo=githubsponsors&logoColor=38BDF8" alt="Apoiar o BitShift" /></a>
</p>

<p align="center">
  <a href="./README.md"><img src="https://img.shields.io/badge/Lang-English-111A2E?style=flat-square" alt="English" /></a>
  <a href="./README.pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-0078D4?style=flat-square" alt="Português (Brasil)" /></a>
</p>

<p align="center">
  <a href="#documentacao">Documentação</a> ·
  <a href="./SECURITY.md#code-signing-policy">Segurança &amp; Assinatura</a> ·
  <a href="https://github.com/Alyson256/Bitshift/releases/latest">Releases</a> ·
  <a href="https://github.com/Alyson256/Bitshift/issues">Issues</a> ·
  <a href="./LICENSE.md">Licença</a>
</p>

> [!NOTE]
> **BitShift (v4.5)** é um utilitário nativo e leve para Windows 10/11 desenvolvido em **C#, .NET 10, WPF-UI e APIs Win32/WMI** — reunindo telemetria de hardware em tempo real, PC Boost em 1 clique e ajustes modulares reversíveis em uma interface bilíngue (PT-BR / EN).

---

<a id="documentacao"></a>
## Documentação

> [!IMPORTANT]
> **Estritamente User-Mode (Ring-3):** o BitShift **não instala drivers de kernel** e evita conflitos com sistemas anti-cheat. Privilégios elevados (UAC) são solicitados apenas sob demanda para ajustes de sistema ou limpeza da *Standby List*.

> [!NOTE]
> **Aviso do Windows SmartScreen (Build Open-Source Sem Assinatura):** como o BitShift é um projeto open-source independente ainda construindo adoção e visibilidade pública (requisito para certificados gratuitos como a SignPath Foundation), o Windows pode exibir a tela azul do **SmartScreen** ao abrir pela primeira vez. Confira o `SHA256SUMS.txt` na página da Release (ou compile direto do código-fonte via `dotnet publish`) e clique em **Mais informações → Executar assim mesmo** — detalhes em [`SECURITY.md`](./SECURITY.md#code-signing--windows-smartscreen-notice).

> [!WARNING]
> **Antes de executar ajustes ou limpezas em modo Release:** consulte [`docs/RISKS_pt-BR.md`](./docs/RISKS_pt-BR.md) para ver o impacto de cada script (incluindo possíveis conflitos com antivírus/monitores de registro 24/7) e crie um Ponto de Restauração do Windows.

> [!TIP]
> Quer testar a interface sem alterar o sistema? Execute o `mock.bat` (ou rode em modo **Debug**) para simular estados normal, lento, vazio, erro e UAC negado com segurança.

| Guia | Escopo | Português (BR) | English |
| :--- | :--- | :---: | :---: |
| **Serviços & Contratos** | Injeção de dependência, interfaces, Win32/WMI e camada Mock-First | [`SERVICES_pt-BR.md`](./docs/SERVICES_pt-BR.md) | [`SERVICES.md`](./docs/SERVICES.md) |
| **Métodos & Arquitetura** | MVVM, engenharia em Ring-3 e polling consciente de telemetria | [`METHODS_pt-BR.md`](./docs/METHODS_pt-BR.md) | [`METHODS.md`](./docs/METHODS.md) |
| **Riscos & Operações** | Impacto por script, reversão e notas de antivírus/registro | [`RISKS_pt-BR.md`](./docs/RISKS_pt-BR.md) | [`RISKS.md`](./docs/RISKS.md) |
| **Dicas de Setup Limpo** | Boas práticas de Windows limpo, energia e manutenção | [`TIPS_pt-BR.md`](./docs/TIPS_pt-BR.md) | [`TIPS.md`](./docs/TIPS.md) |
| **Segurança & Assinatura** | Limites Ring-3, privacidade e *Code Signing Policy* | [`SECURITY.md`](./SECURITY.md) | [`SECURITY.md`](./SECURITY.md) |


---

<p align="center">
  <a href="#top"><img src="./assets/footer.pt-BR.svg" alt="BitShift – Transparente, Reversível e Seguro em User-Mode" width="100%" /></a>
</p>

<p align="center">
  <a href="https://github.com/Alyson256/Bitshift/releases/latest"><img src="https://img.shields.io/badge/%C3%9Altima_Vers%C3%A3o-v4.5_Beta-0078D4?style=flat-square" alt="Última Versão" /></a>
  <a href="https://github.com/Alyson256/Bitshift/issues/new"><img src="https://img.shields.io/badge/Reportar-Bug_%2F_Ideia-111A2E?style=flat-square&logoColor=38BDF8" alt="Reportar Bug ou Ideia" /></a>
  <a href="./docs/DONATE_pt-BR.md"><img src="https://img.shields.io/badge/Apoiar-Projeto-111A2E?style=flat-square&logo=githubsponsors&logoColor=38BDF8" alt="Apoiar o BitShift" /></a>
  <a href="#top"><img src="https://img.shields.io/badge/%E2%86%91_Voltar_ao-Topo-0B111E?style=flat-square" alt="Voltar ao Topo" /></a>
</p>

<p align="center">
  Desenvolvido por <a href="https://github.com/Alyson256"><strong>Alyson Araújo</strong></a> · Distribuído sob a <a href="./LICENSE.md">Licença MIT</a>
</p>
