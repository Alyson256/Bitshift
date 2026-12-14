using System;
using Bitshift.ViewModels;
using Wpf.Ui.Controls;

namespace Bitshift.Views
{
    public partial class FeedbackWindow : FluentWindow
    {
        public FeedbackWindow(FeedbackViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseRequested += OnCloseRequested;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            WindowBackdropType = WindowBackdropType.None;
        }

        private void OnCloseRequested()
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is FeedbackViewModel vm)
            {
                vm.CloseRequested -= OnCloseRequested;
                vm.Dispose();
            }

            base.OnClosed(e);
        }
    }
}
