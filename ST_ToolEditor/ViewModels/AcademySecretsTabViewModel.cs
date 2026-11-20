using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ST_ToolEditor.Models;

namespace ST_ToolEditor.ViewModels;

public partial class AcademySecretsTabViewModel : TabItemViewModel
{
    public AcademySecretsTabViewModel(string path)
    {
        Header = "Academy Secrets";
        _secretsPath = path;
        
        LoadAcademySecrets();
    }

    private void LoadAcademySecrets()
    {
        var dictionary = JsonSerializer.Deserialize<Dictionary<string, AcademySecret>>(File.ReadAllText(_secretsPath),   new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (dictionary is null)
        {
            dictionary = [];
        }

        var viewModels = dictionary.Select(x => new AcademySecretViewModel(x.Key, x.Value)).ToList();
        
        AcademySecrets = new ObservableCollection<AcademySecretViewModel>(viewModels ?? []);
    }
    
    private readonly string _secretsPath;
    
    [ObservableProperty]
    private ObservableCollection<AcademySecretViewModel> _academySecrets = new();
    
    [ObservableProperty] 
    private AcademySecretViewModel? _selectedAcademySecret;

    [RelayCommand]
    private void SaveAllSecrets()
    {
        var secrets = AcademySecrets.ToDictionary(
            x => x.Id,
            x => ModelConverter.FromViewModel(x)
        );

        var json = JsonSerializer.Serialize(secrets, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });

            
        File.WriteAllText(_secretsPath, json);
    }

    [RelayCommand]
    private void CreateNewSecret()
    {
        var id = GenerateNewKey();
        if (id is null)
        {
            return;
        }
        
        AcademySecrets.Add(new AcademySecretViewModel(id)
        {
            Title = "New Secret",
        });
    }

    [RelayCommand]
    private void ReloadSecrets()
    {
        LoadAcademySecrets();
    }

    private string? GenerateNewKey()
    {
        UInt32 newId = 0;
        var ids = AcademySecrets.Select(x => UInt32.Parse(x.Id));

        while (newId != int.MaxValue)
        {
            if (ids.Contains(newId))
            {
                newId++; 
            }
            else
            {
                return newId.ToString();
            }
        }
        return null;
    }

    [RelayCommand]
    private void DeleteSecret()
    {
        if (SelectedAcademySecret is null) return;
         AcademySecrets.Remove(SelectedAcademySecret);
    }

    [RelayCommand]
    private void CreateBackup()
    {
        File.Copy(_secretsPath, $"{_secretsPath}_{DateTime.Now:yyyy-MM-yy_HH-mm-ss}.bak");
    }
}