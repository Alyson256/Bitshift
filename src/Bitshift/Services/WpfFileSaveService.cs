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

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
    }
}
