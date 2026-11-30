using Avalonia.Controls;
namespace Modern.Avalonia.Template.Windows
{
    public class MainWindow : Window
    {
        public MainWindow()
        {
            this.Content = new HostView();
        }
    }
}