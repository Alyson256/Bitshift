using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class AboutTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            target["aboutTitle"] = new() { ["pt"] = "Sobre o BITSHIFT", ["en"] = "About BITSHIFT" };
            target["aboutSubtitle"] = new() { ["pt"] = "Especificação da stack técnica, arquitetura e metodologia de desenvolvimento.", ["en"] = "Technical stack, architecture, and engineering methodology." };
            target["aboutVersionProdFormat"] = new() { ["pt"] = "{0} (Produção)", ["en"] = "{0} (Production)" };

            target["aboutStackSection"] = new() { ["pt"] = "Stack Tecnológica", ["en"] = "Technology Stack" };
            target["aboutCoreTitle"] = new() { ["pt"] = "Core Engine & Desktop Runtime", ["en"] = "Core Engine & Desktop Runtime" };
            target["aboutCoreDesc"] = new() { ["pt"] = "C# 13, .NET 10 (net10.0-windows) e CommunityToolkit.Mvvm com injeção de dependências nativa.", ["en"] = "C# 13, .NET 10 (net10.0-windows), and CommunityToolkit.Mvvm with native dependency injection." };
            target["aboutCoreBullet1"] = new() { ["pt"] = "• GUI em XAML acelerada por GPU (DirectX) com gráficos nativos StreamGeometry.", ["en"] = "• GPU-accelerated XAML UI (DirectX) with lightweight native StreamGeometry charts." };
            target["aboutCoreBullet2"] = new() { ["pt"] = "• Ciclo de vida modular com logging live stream assíncrono.", ["en"] = "• Modular service lifecycle with asynchronous live stream logging." };

            target["aboutInteropTitle"] = new() { ["pt"] = "Interoperabilidade Win32 & Kernel", ["en"] = "Win32 & Native Interop" };
            target["aboutInteropDesc"] = new() { ["pt"] = "Shell_NotifyIconW, psapi.dll, kernel32.dll e dwmapi.dll sem sobrecarga de processamento.", ["en"] = "Shell_NotifyIconW, psapi.dll, kernel32.dll, and dwmapi.dll with minimal runtime overhead." };
            target["aboutInteropBullet1"] = new() { ["pt"] = "• Leitura de cor de destaque DWM diretamente do Registro do Windows.", ["en"] = "• Reads Windows DWM accent color directly from the Registry." };
            target["aboutInteropBullet2"] = new() { ["pt"] = "• WMI seguro com chamada única assíncrona na inicialização (0% CPU residual).", ["en"] = "• Safe async one-shot WMI hardware scan at startup (0% idle CPU overhead)." };

            target["aboutMethodSection"] = new() { ["pt"] = "Método de Desenvolvimento & Princípios de Engenharia", ["en"] = "Engineering Methodology & Principles" };
            target["aboutP1Title"] = new() { ["pt"] = "1. Isolamento de Threads (Zero UI Freezes)", ["en"] = "1. Thread Isolation (Zero UI Freezes)" };
            target["aboutP1Desc"] = new() { ["pt"] = "Todas as chamadas de sistema e scripts .bat são despachadas via Task.Run() e async/await. A UI Thread nunca congela, mantendo resposta fluida.", ["en"] = "All system calls and .bat scripts run off the UI thread via Task.Run() and async/await, keeping the interface responsive at 60+ FPS." };
            target["aboutP2Title"] = new() { ["pt"] = "2. Filosofia User-Mode (Ring-3) & Anti-Cheat Safe", ["en"] = "2. User-Mode Philosophy (Ring-3) & Anti-Cheat Safe" };
            target["aboutP2Desc"] = new() { ["pt"] = "O BITSHIFT opera estritamente em espaço de usuário (Ring-3) e não carrega drivers não assinados.", ["en"] = "BITSHIFT operates strictly in user space (Ring-3) and never loads unsigned kernel drivers." };
            target["aboutP3Title"] = new() { ["pt"] = "3. Engenharia Defensiva & Reversibilidade Total", ["en"] = "3. Defensive Engineering & Full Reversibility" };
            target["aboutP3Desc"] = new() { ["pt"] = "Permite criar Pontos de Restauração nativos do Windows antes de qualquer alteração, além de incluir o script 10_undo_all.bat para reverter mudanças.", ["en"] = "Supports creating native Windows Restore Points before any change and includes 10_undo_all.bat to revert settings anytime." };
            target["aboutP4Title"] = new() { ["pt"] = "4. Micro-Educação & Transparência Radical", ["en"] = "4. Micro-Education & Full Transparency" };
            target["aboutP4Desc"] = new() { ["pt"] = "Termos técnicos avançados contam com explicações contextuais nativas. Código aberto, auditável e sem funções ocultas.", ["en"] = "Technical terms include built-in contextual explanations. Open-source, auditable, and free of hidden behavior." };

            target["aboutRepoTitle"] = new() { ["pt"] = "Repositório Aberto & Licença", ["en"] = "Open-Source Repository & License" };
            target["aboutRepoDesc"] = new() { ["pt"] = "Desenvolvido por Alyson Araújo • Código 100% público e auditável sob Licença MIT.", ["en"] = "Developed by Alyson Araújo • 100% public and auditable source code under the MIT License." };
            target["aboutRepoBtn"] = new() { ["pt"] = "GitHub Oficial", ["en"] = "Official GitHub" };

            target["aboutKofiTitle"] = new() { ["pt"] = "Apoiar via Ko-fi", ["en"] = "Support via Ko-fi" };
            target["aboutKofiDesc"] = new() { ["pt"] = "Apoie o desenvolvimento de forma privada e segura via Ko-fi, sem exposição de dados pessoais.", ["en"] = "Support development privately and securely via Ko-fi without sharing personal data." };
            target["aboutKofiOpenBtn"] = new() { ["pt"] = "Abrir Ko-fi", ["en"] = "Open Ko-fi" };
            target["aboutKofiCopyBtn"] = new() { ["pt"] = "Copiar Link", ["en"] = "Copy Link" };
            target["aboutKofiCopied"] = new() { ["pt"] = "Link do Ko-fi copiado!", ["en"] = "Ko-fi link copied!" };
        }
    }
}
