using CommunityToolkit.Mvvm.ComponentModel;

namespace ST_HostTool.ViewModels;

public abstract partial class TabItemViewModel : ViewModelBase
{
    [ObservableProperty] private string _header;
}