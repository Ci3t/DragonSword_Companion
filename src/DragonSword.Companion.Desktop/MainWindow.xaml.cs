using System.Windows;
using DragonSword.Companion.Desktop.ViewModels;

namespace DragonSword.Companion.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
