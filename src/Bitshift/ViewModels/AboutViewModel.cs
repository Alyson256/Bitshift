using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using System.Windows;

namespace Bitshift.ViewModels
{
    public partial class AboutViewModel : ObservableObject
    {
        [ObservableProperty]
        private string appVersion = "v2.1.0 (Produção)";

        [ObservableProperty]
        private string targetFramework = "C# 13 • .NET 10 (net10.0-windows)";

        [ObservableProperty]
        private string authorName = "Alyson Araújo";

        [ObservableProperty]
        private string repositoryUrl = "https://github.com/Alyson256/Bitshift";

        [ObservableProperty]
        private string kofiUrl = "https://ko-fi.com/alyson256";

        [ObservableProperty]
        private string kofiStatusMessage = string.Empty;

        [RelayCommand]
        private void OpenRepository()
        {
            OpenUrl(RepositoryUrl);
        }

        [RelayCommand]
        private void OpenKofi()
        {
            OpenUrl(KofiUrl);
        }

        [RelayCommand]
        private void CopyKofiUrl()
        {
            try
            {
                Clipboard.SetText(KofiUrl);
                KofiStatusMessage = "Link do Ko-fi copiado!";
            }
            catch
            {
                KofiStatusMessage = KofiUrl;
            }
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch
            {
                // Silently handle if default browser cannot launch
            }
        }
    }
}
