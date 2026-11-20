namespace ST_ToolEditor.ViewModels;

public class EvidencesViewModel : TabItemViewModel
{
    private string _evidencePath;
    public EvidencesViewModel(string path)
    {
        Header = "Evidences";
        _evidencePath = path;
    }
}