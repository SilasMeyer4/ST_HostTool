using CommunityToolkit.Mvvm.ComponentModel;
using ST_HostTool.Source.Services;

namespace ST_HostTool.ViewModels;

public partial class AboutTabViewModel : TabItemViewModel
{
    private IApplicationServices _applicationServices;
    
    public AboutTabViewModel(IApplicationServices applicationServices)
    {
        _applicationServices = applicationServices;
        Version = applicationServices.Options.Version;
        Header = L10n.lang.Header_About;
    }

    [ObservableProperty] private string _version;
    [ObservableProperty] private string _repositoryLink = "https://github.com/SilasMeyer4/ST_HostTool";
}