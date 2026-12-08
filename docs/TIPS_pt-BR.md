# Dicas de Instalação e Configuração Limpa

> Boas práticas para uma instalação limpa do Windows 10/11 antes de aplicar ajustes no BITSHIFT v4.5.

[🇺🇸 English](./TIPS.md) · [🇧🇷 Português (Brasil)](./TIPS_pt-BR.md)

---

## Instale o Windows Sem Internet (Recomendado)

Quando o instalador do Windows 11 pedir rede Wi-Fi ou cabo, faça a instalação offline sempre que possível:

- Evita obrigação de conta Microsoft nas edições Home
- Impede o download automático de apps patrocinados/bloatware da Microsoft Store
- Mantém sincronização de atividade e ID de publicidade desativados no primeiro boot

**Como pular a tela de rede (OOBE) no Windows 11:**

```text
Na tela "Vamos conectar você a uma rede":
  1. Pressione Shift + F10 para abrir o Prompt de Comando
  2. Windows 11 22H2/23H2:  OOBE\BYPASSNRO
  3. Windows 11 24H2+:       start ms-cxh:localonly
```

Prefira um nome de usuário local curto, sem espaços e sem acentos (ele define a pasta `C:\Users\<nome>`).

---

## Sequência Recomendada no Primeiro Boot

1. Pause o Windows Update temporariamente (**Configurações → Windows Update → Pausar atualizações**) antes de conectar na internet.
2. Conecte e instale **primeiro os drivers de hardware**, preferindo pacotes limpos dos fabricantes:
   - **Chipset** (AMD ou Intel)
   - **Placa de vídeo (GPU)** (driver limpo NVIDIA / AMD / Intel via *Instalação personalizada/limpa* sem suítes pesadas em segundo plano)
   - **Áudio / Rede** (somente se necessário além dos drivers padrão)
3. Abra o **BITSHIFT** como Administrador (chip **Modo padrão** na barra superior → `Admin Ativo`):
   - Crie primeiro um **Ponto de Restauração** em **Ajustes de Sistema** (`01_restore_point.bat`)
   - Confira os riscos em [RISKS_pt-BR.md](./RISKS_pt-BR.md) e aplique apenas os ajustes desejados
   - Use **PC Boost** para definir o perfil de energia e limpar caches temporários
4. Reative o Windows Update.

---

## Windows Defender, Antivírus 24h & Ferramentas Essenciais

- Mantenha o **Windows Defender** ativo — nenhum ajuste de privacidade ou telemetria do BITSHIFT desativa ou enfraquece a proteção do Defender.
- Se você utiliza **antivírus com monitoramento comportamental 24h ou protetores de Registro** (como Kaspersky, Bitdefender ou similares), confira primeiro o `SHA256SUMS.txt`, observe o console do BITSHIFT para detectar bloqueios de escrita e evite usar outros otimizadores simultaneamente (detalhes em [RISKS_pt-BR.md](./RISKS_pt-BR.md)).
- Opcional: desative *"Envio automático de amostra"* na Segurança do Windows se preferir evitar uploads automáticos.
- Instalação rápida e limpa via `winget`:

```powershell
winget install 7zip.7zip VideoLAN.VLC Mozilla.Firefox --accept-source-agreements --accept-package-agreements
```
