using System.Windows;
using Microsoft.Win32;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public sealed class WpfFileSaveService : IFileSaveService
    {
        public string? PickSavePath(string defaultFileName, string filter, string title)
        {
            var dialog = new SaveFileDialog
            {
                FileName = defaultFileName,
                Filter = filter,
                Title = title,
                AddExtension = true,
                OverwritePrompt = true
            };

            Window? owner = Application.Current?.MainWindow;
            bool? result = owner != null && owner.IsLoaded && owner.IsVisible
                ? dialog.ShowDialog(owner)
                : dialog.ShowDialog();

            return result == true ? dialog.FileName : null;
        }
    }
}
