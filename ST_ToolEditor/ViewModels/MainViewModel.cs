using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Win32;

namespace ST_ToolEditor.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

    [ObservableProperty]
    public partial TabItemViewModel SelectedTab { get; set; }
    
    
    [ObservableProperty]
    public partial string ToolDataPath { get; set; }

    public MainViewModel()
    {
        ToolDataPath = GetToolDataDirectory();
        
        var secretsPath = Path.Combine(ToolDataPath, "investigation_secrets_data.json");
        var evidencePath = Path.Combine(ToolDataPath, "investigation_evidence_data.json");
        
        Tabs.Add(new AcademySecretsTabViewModel(secretsPath));
        Tabs.Add(new EvidencesViewModel(evidencePath));
    }


    public static string? GetSteamPath()
    {
        if (OperatingSystem.IsWindows())
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        
            return key?.GetValue("SteamPath") as string;
        }
        
        return null;
    }

    public static List<string> GetSteamLibraries()
    {
        var libs = new List<string>();
        var steamPath = GetSteamPath();
        
        if (steamPath is null) return libs;
        
        libs.Add(steamPath);
        
        var vdfPath = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
        if (File.Exists(vdfPath))
        {
            var lines = File.ReadAllLines(vdfPath);
            foreach (var line in lines)
            {
                var match = Regex.Match(line, @"""(?<path>[A-Z]:\\[^""]*)""");
                if (match.Success && Directory.Exists(match.Groups["path"].Value))
                    libs.Add(match.Groups["path"].Value);
            }
        }
        return libs;
    }

    public static string? GetGarrysModPath()
    {
        var libFolders = GetSteamLibraries();

        foreach (var libFolder in libFolders)
        {
            var installationFolder = Path.Combine(libFolder, "steamapps", "common");


            foreach (var path in Directory.EnumerateDirectories(installationFolder))
            {
                if (path.EndsWith("GarrysMod", StringComparison.OrdinalIgnoreCase))
                {
                    return path;
                }
            }
        
        }
        
        return null;
    }


    public static string GetToolDataDirectory()
    {
        var garrysModPath = GetGarrysModPath();

        if (garrysModPath is null)
        {
            return "Was not able to locate garry's mod";
        }

        return Path.Combine(garrysModPath, "garrysmod", "data", "danganronparp");
    }
    
}