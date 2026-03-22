using System;
using System.Windows;

namespace UnoGame.Desktop.Views.Controls
{
    public partial class ModalDialog : Window
    {
        public string TitleText
        {
            get => TitleTextBlock.Text;
            set => TitleTextBlock.Text = value;
        }

        public string MessageText
        {
            get => MessageTextBlock.Text;
            set => MessageTextBlock.Text = value;
        }

        public ModalDialog()
        {
            InitializeComponent();
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}