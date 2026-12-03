using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ST_HostTool.Models;
using ST_HostTool.L10n;
using ST_HostTool.Source.Services;

namespace ST_HostTool.ViewModels;

public partial class AcademySecretsTabViewModel : TabItemViewModel
{
    private IApplicationServices _applicationServices;
    public bool IsDataLoaded { get; set; } = false;
    
    public AcademySecretsTabViewModel(IApplicationServices applicationServices)
    {
        Header = lang.Header_AcademySecrets;
        _applicationServices = applicationServices;
        
        LoadAcademySecrets();
    }

    public void LoadAcademySecrets()
    {
        var secretsPath = _applicationServices.Options.AcademySecretFilePath;
        if (string.IsNullOrWhiteSpace(secretsPath) || IsDataLoaded)
        {
            return;
        }
        
        var dictionary = JsonSerializer.Deserialize<Dictionary<string, AcademySecret>>(File.ReadAllText(secretsPath),   new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (dictionary is null)
        {
            dictionary = [];
        }

        var viewModels = dictionary.Select(x => new AcademySecretViewModel(x.Key, x.Value)).ToList();
        
        AcademySecrets = new ObservableCollection<AcademySecretViewModel>(viewModels ?? []);

        IsDataLoaded = true;
    }
    
    [ObservableProperty]
    private ObservableCollection<AcademySecretViewModel> _academySecrets = new();
    
    [ObservableProperty] 
    private AcademySecretViewModel? _selectedAcademySecret;

    [RelayCommand]
    private void SaveAllSecrets()
    {
        var path = _applicationServices.Options.AcademySecretFilePath;

        if (string.IsNullOrWhiteSpace(path))
        {
            _applicationServices.MessageBoxProvider.ShowAsync(lang.Label_Warning, lang.Message_NotAbleToSave);
            return;
        }
        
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

            
        File.WriteAllText(path, json);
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
        var appFolder = _applicationServices.Options.ApplicationFolder;
        var backupFolder = Path.Combine(appFolder, "academy_secrets", "backups");
        
        File.Copy(backupFolder, $"{backupFolder}_{DateTime.Now:yyyy-MM-yy_HH-mm-ss}.bak");
    }
}