using CommunityToolkit.Mvvm.ComponentModel;
using ST_ToolEditor.ViewModels;

namespace ST_ToolEditor.Source.Options;

public partial class OptionsViewModel : ViewModelBase
{
    private OptionsData _options;
    
    [ObservableProperty]
    public partial string EvidencePathFilePath { get; set; }
    
    [ObservableProperty]
    public partial string AcademySecretsFilePath { get; set; }
    
    

    public OptionsViewModel(OptionsData options)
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