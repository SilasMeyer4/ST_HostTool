using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ST_HostTool.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

    [ObservableProperty]
    public partial TabItemViewModel SelectedTab { get; set; }

    public MainViewModel(AcademySecretsTabViewModel academySecretsTabViewModel, EvidencesViewModel evidencesTabViewModel, AboutTabViewModel aboutTabViewModel)
    {
        Tabs.Add(academySecretsTabViewModel);
        Tabs.Add(evidencesTabViewModel);
        Tabs.Add(aboutTabViewModel);
    }
}