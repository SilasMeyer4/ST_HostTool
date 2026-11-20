using ST_ToolEditor.ViewModels;

namespace ST_ToolEditor.Models;

public record AcademySecret(string Time, string Title, string Text);

public class ModelConverter
{
    public static AcademySecret FromViewModel(AcademySecretViewModel viewModel)
    {
        var model = new AcademySecret(viewModel.Time.ToString("HH:mm:ss dd.MM.yyyy"), viewModel.Title, viewModel.Text);

        return model with
        {
            Text = model.Text.Replace("\r\n", "\n").Replace("\r", "\n")
        };
    }
    
}