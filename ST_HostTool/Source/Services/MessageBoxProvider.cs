using System.Threading.Tasks;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace ST_HostTool.Source.Services;

public class MessageBoxProvider : IMessageBoxProvider
{
    public Task<ButtonResult> ShowAsync(string title, string message, ButtonEnum button = ButtonEnum.Ok, Icon icon = Icon.None)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(title, message, button, icon);
        return box.ShowAsync();
    }
}