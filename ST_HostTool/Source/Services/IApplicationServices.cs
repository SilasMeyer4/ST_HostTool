using ST_HostTool.Source.Common;
using ST_HostTool.Source.Options;

namespace ST_HostTool.Source.Services;

public interface IApplicationServices
{
    public IMessageBoxProvider MessageBoxProvider { get; }
    public OptionsData Options { get; }
}