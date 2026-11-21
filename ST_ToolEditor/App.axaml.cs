using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using ST_ToolEditor.Source.Common;
using ST_ToolEditor.ViewModels;
using ST_ToolEditor.Views;

namespace ST_ToolEditor;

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
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
    
}

public static class ServiceCollectionExtensions
{
    public static void AddImportantServices(this IServiceCollection collection)
    {
        var toolDataPath = FileUtils.GetToolDataDirectory();
        
        var secretsPath = Path.Combine(toolDataPath, "investigation_secrets_data.json");
        var evidencePath = Path.Combine(toolDataPath, "investigation_evidence_data.json");
        collection.AddSingleton(new AcademySecretsTabViewModel(secretsPath));
        collection.AddSingleton(new  EvidencesViewModel(evidencePath));
        //  collection.AddSingleton<OptionsViewModel>();
        collection.AddTransient<MainViewModel>();
    }
}