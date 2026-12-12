using System.Windows;
using Taskly.Infrastructure;
using Taskly.Presentation.ViewModels;

namespace Taskly.Presentation.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new CompositionRoot(), new DialogService());
    }
}
