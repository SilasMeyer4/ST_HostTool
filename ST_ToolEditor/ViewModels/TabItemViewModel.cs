using CommunityToolkit.Mvvm.ComponentModel;

namespace ST_ToolEditor.ViewModels;

public abstract partial class TabItemViewModel : ViewModelBase
{
    [ObservableProperty] private string _header;
}