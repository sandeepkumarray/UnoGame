using System;
using System.Windows;
using UnoGame.Desktop.Views.Controls;

namespace UnoGame.Desktop.Services
{
    public class DialogService
    {
        public Task<bool> ShowConfirmationAsync(string title, string message)
        {
            var tcs = new TaskCompletionSource<bool>();

            Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new ModalDialog
                {
                    TitleText = title,
                    MessageText = message,
                    Owner = Application.Current.MainWindow
                };
                if (dialog.ShowDialog() == true)
                    tcs.SetResult(true);
                else
                    tcs.SetResult(false);
            });

            return tcs.Task;
        }
    }
}