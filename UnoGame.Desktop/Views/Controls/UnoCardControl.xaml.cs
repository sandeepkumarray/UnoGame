using System;
using System.Windows.Controls;
using System.Windows.Media;
using UnoGame.Core.Models;

namespace UnoGame.Desktop.Views.Controls
{
    public partial class UnoCardControl : UserControl
    {
        public UnoCardControl()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is Card card)
            {
                // Set card appearance based on card properties
                var brush = GetColorBrush(card);
                CardRoot.Background = brush;
            }
        }

        private Brush GetColorBrush(Card card)
        {
            // Map UnoGame.Core card color to WPF brush
            return card.Color switch
            {
                CardColor.Red => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                CardColor.Blue => new SolidColorBrush(Color.FromRgb(59, 130, 246)),
                CardColor.Green => new SolidColorBrush(Color.FromRgb(34, 197, 94)),
                CardColor.Yellow => new SolidColorBrush(Color.FromRgb(250, 204, 21)),
                _ => new SolidColorBrush(Color.FromRgb(31, 41, 55))
            };
        }
    }
}