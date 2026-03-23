using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Csharp.Interfaces;
using Csharp.Services;

namespace Csharp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase // I ObservableObject
{
    public string AppName { get; set; } = "";
    public SideBarViewModel SideBarViewModel { get; } = new();
    public AppTableViewModel AppTableViewModel { get; }
    


    public MainWindowViewModel(IMainService s)
    {
        AppName = s.GetAppName();
        
        // AppTableViewModel aboner på on property viewmodel change
        AppTableViewModel = new();
        AppTableViewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(AppTableViewModel.NavTitle))
                Console.WriteLine("Kald en anden metode");
        };
    }

    public MainWindowViewModel() : this(new MainMock())
    {
    }
    
    // Event der kaldes

}