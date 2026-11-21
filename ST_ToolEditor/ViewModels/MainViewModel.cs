using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Win32;
using ST_ToolEditor.Source.Common;

namespace ST_ToolEditor.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

    [ObservableProperty]
    public partial TabItemViewModel SelectedTab { get; set; }
    
    
    [ObservableProperty]
    public partial string ToolDataPath { get; set; }

    public MainViewModel(AcademySecretsTabViewModel academySecretsTabViewModel, EvidencesViewModel evidencesTabViewModel)
    {
        Tabs.Add(academySecretsTabViewModel);
        Tabs.Add(evidencesTabViewModel);
    }
}