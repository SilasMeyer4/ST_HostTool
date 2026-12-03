using CommunityToolkit.Mvvm.ComponentModel;
using ST_HostTool.Source.Options;

namespace ST_HostTool.ViewModels;

public partial class OptionsTabViewModel : ViewModelBase
{
    private OptionsData _options;
    
    [ObservableProperty]
    public partial string EvidencePathFilePath { get; set; }
    
    [ObservableProperty]
    public partial string AcademySecretsFilePath { get; set; }
    
    

    public OptionsTabViewModel(OptionsData options)
    {
        this._options = options;
        EvidencePathFilePath = options.EvidenceFilePath;
        AcademySecretsFilePath = options.AcademySecretFilePath;
    }

    partial void OnEvidencePathFilePathChanged(string value)
    {
        _options.EvidenceFilePath = value;
    }

    partial void OnAcademySecretsFilePathChanged(string value)
    {
        _options.AcademySecretFilePath = value;
    }
}