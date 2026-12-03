using ST_HostTool.Source.Common;
using ST_HostTool.Source.Options;

namespace ST_HostTool.Source.Services;

public class ApplicationServices : IApplicationServices
{
    public ApplicationServices(IMessageBoxProvider messageBoxProvider, OptionsData options)
    {
        MessageBoxProvider = messageBoxProvider;
        Options = options;
    }
    
    public IMessageBoxProvider MessageBoxProvider { get; }
    public OptionsData Options { get; }
}