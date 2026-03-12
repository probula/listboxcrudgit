using Avalonia.Controls;
using ListBoxCrudGit.ViewModels;
using ReactiveUI.Avalonia;

namespace ListBoxCrudGit.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
    }
}