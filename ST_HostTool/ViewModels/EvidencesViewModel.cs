using ST_HostTool.L10n;
using ST_HostTool.Source.Services;

namespace ST_HostTool.ViewModels;

public class EvidencesViewModel : TabItemViewModel
{
    private string _evidencePath;
    
    public EvidencesViewModel(IApplicationServices applicationServices)
    {
        Header = lang.Header_Evidences;
        _evidencePath = applicationServices.Options.EvidenceFilePath;
    }
}