using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Csharp.Interfaces;
using Csharp.Services;

namespace Csharp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase // I ObservableObject
{
    public string AppName { get; set; } = "";
    public SideBarViewModel SideBarViewModel { get; } = new();
    public AppTableViewModel AppTableViewModel { get; } = new();
    


    public MainWindowViewModel(IMainService s)
    {
        AppName = s.GetAppName();
    }

    public MainWindowViewModel() : this(new MainMock())
    {
    }

}