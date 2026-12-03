using System.Threading.Tasks;
using MsBox.Avalonia.Enums;

namespace ST_HostTool.Source.Services;

public interface IMessageBoxProvider
{
    Task<ButtonResult> ShowAsync(string title, string message, ButtonEnum button = ButtonEnum.Ok, Icon icon = Icon.None);
}