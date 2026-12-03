using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ST_HostTool.Source.Common;

public static class FileUtils
{
    private static string? GetSteamPath()
    {
        if (OperatingSystem.IsWindows())
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        
            return key?.GetValue("SteamPath") as string;
        }
        
        return null;
    }

    private static List<string> GetSteamLibraries()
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

    private static string? GetGarrysModPath()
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


    public static string? GetToolDataDirectory()
    {
        try
        {
            var garrysModPath = GetGarrysModPath();

            if (garrysModPath is null)
            {
                return null;
            }

            return Path.Combine(garrysModPath, "garrysmod", "data", "danganronparp");
        }
        catch (Exception)
        {
            return null;
        }
    }
}