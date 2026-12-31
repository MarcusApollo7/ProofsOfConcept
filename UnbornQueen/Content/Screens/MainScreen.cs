using Gum;
using Gum.Forms.Controls;

namespace UnbornQueen.Screens
{
    partial class MainScreen
    {
        partial void CustomInitialize()
        {
            FightButton.Click += (_, _) =>
            {
                GumService.Default.Root.Children.Clear();
                var screen = new GameScreen();
                screen.AddToRoot();
            };
        }
    }
}
