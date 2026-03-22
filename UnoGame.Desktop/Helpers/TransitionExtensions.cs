using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace UnoGame.Desktop.Helpers
{
    public static class TransitionExtensions
    {
        public static readonly DependencyProperty EnableTransitionsProperty =
            DependencyProperty.RegisterAttached(
                "EnableTransitions",
                typeof(bool),
                typeof(TransitionExtensions),
                new PropertyMetadata(false, OnEnableTransitionsChanged));

        public static bool GetEnableTransitions(DependencyObject obj)
            => (bool)obj.GetValue(EnableTransitionsProperty);

        public static void SetEnableTransitions(DependencyObject obj, bool value)
            => obj.SetValue(EnableTransitionsProperty, value);

        private static void OnEnableTransitionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ContentControl control && (bool)e.NewValue)
            {
                control.Loaded += (s, _) =>
                {
                    var sb = new Storyboard();
                    var fade = new DoubleAnimation
                    {
                        From = 0,
                        To = 1,
                        Duration = System.TimeSpan.FromMilliseconds(250)
                    };
                    Storyboard.SetTarget(fade, control);
                    Storyboard.SetTargetProperty(fade, new PropertyPath("Opacity"));
                    sb.Children.Add(fade);
                    sb.Begin();
                };
            }
        }
    }
}
