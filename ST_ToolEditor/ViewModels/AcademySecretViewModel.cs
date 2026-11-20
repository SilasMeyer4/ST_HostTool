using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using ST_ToolEditor.Models;

namespace ST_ToolEditor.ViewModels;

public partial class AcademySecretViewModel : ViewModelBase
{
    public string Id { get; }

    [ObservableProperty] public partial string Title { get; set; } = string.Empty;
    [ObservableProperty] public partial string Text { get; set; } = string.Empty;
    public DateTime Time { get; }

    public AcademySecretViewModel(string id, AcademySecret model)
    {
        Id = id;
        Title = model.Title;
        Text = model.Text;
        Time = DateTime.ParseExact(model.Time, "HH:mm:ss dd.MM.yyyy", CultureInfo.InvariantCulture);
    }

    public AcademySecretViewModel(string id)
    {
        Id = id;
        Time = DateTime.Now;
    }
}