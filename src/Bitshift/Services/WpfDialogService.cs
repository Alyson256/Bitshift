using System.Windows;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public sealed class WpfDialogService : IDialogService
    {
        public bool Confirm(string title, string message, DialogMessageType type = DialogMessageType.Question)
        {
            Window? owner = GetActiveOwner();
            MessageBoxResult result = owner != null
                ? MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, ToImage(type))
                : MessageBox.Show(message, title, MessageBoxButton.YesNo, ToImage(type));
            return result == MessageBoxResult.Yes;
        }

        public void Show(string title, string message, DialogMessageType type = DialogMessageType.Information)
        {
            Window? owner = GetActiveOwner();
            if (owner != null)
            {
                MessageBox.Show(owner, message, title, MessageBoxButton.OK, ToImage(type));
            }
            else
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, ToImage(type));
            }
        }

        private static Window? GetActiveOwner()
        {
            var main = Application.Current?.MainWindow;
            return main != null && main.IsLoaded && main.IsVisible ? main : null;
        }

        private static MessageBoxImage ToImage(DialogMessageType type)
        {
            return type switch
            {
                DialogMessageType.Question => MessageBoxImage.Question,
                DialogMessageType.Warning => MessageBoxImage.Warning,
                DialogMessageType.Error => MessageBoxImage.Error,
                _ => MessageBoxImage.Information
            };
        }
    }
}
