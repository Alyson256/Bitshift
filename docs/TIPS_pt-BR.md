<p align="left">
  <a href="../README.pt-BR.md"><img src="https://img.shields.io/badge/%E2%86%90_Voltar_ao-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Voltar ao README" /></a>
  <a href="./TIPS_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-0078D4?style=flat-square" alt="Português (BR)" /></a>
  <a href="./TIPS.md"><img src="https://img.shields.io/badge/Lang-English-111A2E?style=flat-square" alt="English" /></a>
</p>

# Dicas de Instalação e Configuração Limpa

> [!NOTE]
> Boas práticas para uma instalação limpa do Windows 10/11 antes de aplicar ajustes e otimizações no **BitShift v4.5**.

---

## 1. Instale o Windows Sem Internet (Recomendado)

Quando o instalador do Windows 11 solicitar conexão Wi-Fi ou cabo, prefira concluir a etapa inicial offline sempre que possível:

* Evita a exigência de conta Microsoft nas edições **Home**.
* Impede o download automático de aplicativos patrocinados e bloatware da Microsoft Store.
* Mantém a sincronização de atividade e o ID de publicidade desativados no primeiro boot.

**Como pular a tela de rede (OOBE) no Windows 11:**

Na tela *"Vamos conectar você a uma rede"*, pressione `Shift + F10` para abrir o Prompt de Comando e execute o comando correspondente à sua compilação:

| Versão do Windows 11 | Comando no Prompt (`Shift + F10`) |
| :--- | :--- |
| **22H2 / 23H2** | `OOBE\BYPASSNRO` |
| **24H2+** | `start ms-cxh:localonly` |

> [!TIP]
> Escolha um nome de usuário local curto, **sem espaços e sem acentos** — ele define permanentemente o caminho da sua pasta de perfil (`C:\Users\<nome>`), evitando problemas futuros com scripts, compiladores e ferramentas de linha de comando.

---

## 2. Sequência Recomendada no Primeiro Boot

1. **Pause o Windows Update temporariamente** em **Configurações → Windows Update → Pausar atualizações** antes de conectar o computador à internet.
2. **Conecte-se e instale os drivers de hardware primeiro**, priorizando pacotes limpos direto dos fabricantes:
   * **Chipset:** AMD ou Intel.
   * **Placa de vídeo (GPU):** driver NVIDIA / AMD / Intel usando *Instalação personalizada/limpa* para evitar suítes pesadas em segundo plano.
   * **Áudio e Rede:** apenas se precisar de recursos específicos além dos drivers padrão do Windows.
3. **Abra o BitShift como Administrador** (clique no chip **Modo padrão** na barra superior → `Admin Ativo`):
   * Crie primeiro um **Ponto de Restauração** em **Ajustes de Sistema** (`01_restore_point.bat`).
   * Revise os impactos em [`RISKS_pt-BR.md`](./RISKS_pt-BR.md) e aplique somente os ajustes desejados.
   * Use o **PC Boost** para definir o perfil de energia e limpar caches temporários.
4. **Reative o Windows Update** para receber patches de segurança normalmente.

---

## 3. Windows Defender, Antivírus 24h & Ferramentas Essenciais

> [!IMPORTANT]
> **Mantenha o Windows Defender ativo:** nenhum ajuste de privacidade ou telemetria do BitShift desativa, pausa ou enfraquece a proteção nativa do Defender.

> [!WARNING]
> **Windows SmartScreen & Antivírus 24/7:** como o BitShift ainda é distribuído sem assinatura digital enquanto constrói adoção comunitária para certificação open-source gratuita, o Windows SmartScreen pode alertar na primeira execução (**Mais informações → Executar assim mesmo** após validar `SHA256SUMS.txt` — veja [`SECURITY.md`](../SECURITY.md#code-signing--windows-smartscreen-notice)). Em suítes com monitoramento comportamental 24/7 ou protetores de Registro (como Kaspersky, Bitdefender ou similares), acompanhe o console ao vivo do BitShift para identificar bloqueios de escrita e nunca execute outros otimizadores simultaneamente (detalhes em [`RISKS_pt-BR.md`](./RISKS_pt-BR.md)).

* **Opcional:** desative *"Envio automático de amostra"* na **Segurança do Windows** se preferir evitar uploads automáticos.
* **Instalação rápida e limpa de utilitários essenciais via `winget`:**

```powershell
winget install 7zip.7zip VideoLAN.VLC Mozilla.Firefox --accept-source-agreements --accept-package-agreements
```
