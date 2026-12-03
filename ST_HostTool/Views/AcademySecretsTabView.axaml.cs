using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ST_HostTool.ViewModels;

namespace ST_HostTool.Views;

public partial class AcademySecretsTabView : UserControl
{
    public AcademySecretsTabView()
    {
        InitializeComponent();
    }

    private void Control_OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is AcademySecretsTabViewModel vm)
        {
            vm.LoadAcademySecrets();
        }
    }
}