using System;
using System.Threading;
using System.Windows;

namespace DrawingApp.Views
{
    public partial class ProgressDialog : Window
    {
        private CancellationTokenSource? _cancellationTokenSource;
        public bool IsCancelled { get; private set; }

        public ProgressDialog()
        {
            InitializeComponent();
        }

        public void SetTitle(string title)
        {
            Dispatcher.Invoke(() => TitleText.Text = title);
        }

        public void SetMessage(string message)
        {
            Dispatcher.Invoke(() => MessageText.Text = message);
        }

        public void SetDetail(string detail)
        {
            Dispatcher.Invoke(() => DetailText.Text = detail);
        }

        public void SetProgress(double value)
        {
            Dispatcher.Invoke(() =>
            {
                ProgressBar.IsIndeterminate = false;
                ProgressBar.Value = Math.Clamp(value, 0, 100);
            });
        }

        public void SetIndeterminate(bool isIndeterminate)
        {
            Dispatcher.Invoke(() => ProgressBar.IsIndeterminate = isIndeterminate);
        }

        public void EnableCancel(CancellationTokenSource cancellationTokenSource)
        {
            _cancellationTokenSource = cancellationTokenSource;
            Dispatcher.Invoke(() => CancelButton.Visibility = Visibility.Visible);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsCancelled = true;
            _cancellationTokenSource?.Cancel();
            CancelButton.IsEnabled = false;
            SetMessage("Cancelling operation...");
        }

        public void Complete()
        {
            Dispatcher.Invoke(() =>
            {
                DialogResult = true;
                Close();
            });
        }

        public void Error(string errorMessage)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
                Close();
            });
        }
    }
}
