using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ListBoxCrudGit.ViewModels;

namespace ListBoxCrudGit.Views;

public partial class ConfirmationWindow : Window
{
    public ConfirmationWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        if (DataContext is not ConfirmationWindowViewModel vm) return;
        
        vm.ConfirmCommand.Subscribe(result => Close(result));
            
        vm.CancelCommand.Subscribe(result => Close(result));
        
    }
}