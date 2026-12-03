using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MsBox.Avalonia.Enums;
using ST_HostTool.L10n;
using ST_HostTool.Source.Options;
using ST_HostTool.Source.Services;
using ST_HostTool.ViewModels;
using ST_HostTool.Views;

namespace ST_HostTool;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddImportantServices();
        
        var services = collection.BuildServiceProvider();
        
        var mainVm = services.GetRequiredService<MainViewModel>();
        var applicationServices = services.GetRequiredService<IApplicationServices>();
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm,
            };

            desktop.MainWindow.Opened += async (_, _) =>
            {
                if (!applicationServices.Options.TryFindingAndSetPaths())
                {
                    await applicationServices.MessageBoxProvider.ShowAsync(lang.Title_Application, lang.Warning_NotAbleToLocateGarrysMod, ButtonEnum.Ok, Icon.Info);
                }
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
    
}

public static class ServiceCollectionExtensions
{
    public static void AddImportantServices(this IServiceCollection collection)
    {
        var options = new OptionsData();
        options.InitializeApplicationFolder();
        collection.AddSingleton(options);
        
        collection.AddSingleton<IMessageBoxProvider, MessageBoxProvider>();
        collection.AddSingleton<IApplicationServices, ApplicationServices>();
        collection.AddSingleton<AboutTabViewModel>();
        collection.AddSingleton<AcademySecretsTabViewModel>();
        collection.AddSingleton<EvidencesViewModel>();
        collection.AddSingleton<OptionsTabViewModel>();
        collection.AddTransient<MainViewModel>();
    }
}