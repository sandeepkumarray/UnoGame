using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace UnoGame.Desktop.Services
{
    public class AnimationService
    {
        public void AnimateScreenTransition(ContentControl content)
        {
            var sb = new Storyboard();
            var fade = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(250)
            };
            Storyboard.SetTarget(fade, content);
            Storyboard.SetTargetProperty(fade, new PropertyPath("Opacity"));
            sb.Children.Add(fade);
            sb.Begin();
        }
    }
}