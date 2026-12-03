using System;
using System.IO;
using ST_HostTool.Source.Common;
using ST_HostTool.Source.Services;

namespace ST_HostTool.Source.Options;

public class OptionsData
{
    public string AcademySecretFilePath { get; set; } = string.Empty;
    public string EvidenceFilePath { get; set; } = string.Empty;
    public string ItemTemplateFilePath { get; set; } = string.Empty;
    public string ApplicationFolder { get; private set; } = string.Empty;
    
    public string AcademySecretsBackupFolder { get;private set; } = string.Empty;
    
    public string Version { get; private set; }

    public OptionsData()
    {
        Version = typeof(OptionsData).Assembly.GetName().Version?.ToString(3) ?? "Unknown";
    }

    public bool TryFindingAndSetPaths()
    {
        var toolDataPath = FileUtils.GetToolDataDirectory();

        if (toolDataPath is null)
        {
            return false;
        }
        
        AcademySecretFilePath = Path.Combine(toolDataPath, "investigation_secrets_data.json");
        EvidenceFilePath = Path.Combine(toolDataPath, "investigation_evidence_data.json");
        return true;
    }

    public void InitializeApplicationFolder()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appDirectory = Path.Combine(appDataPath, "n4ght", "ST_HostTool");
        Directory.CreateDirectory(appDirectory);
        ApplicationFolder = appDirectory;
        
        var backupFolder = Path.Combine(ApplicationFolder, "academy_secrets", "backups");
        Directory.CreateDirectory(backupFolder);
        AcademySecretsBackupFolder = backupFolder;
    }
}