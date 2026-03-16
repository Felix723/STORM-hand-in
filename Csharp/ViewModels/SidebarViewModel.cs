using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Csharp.Interfaces;
using Csharp.Services;

namespace Csharp.ViewModels;
public partial class SideBarViewModel : ViewModelBase // I ObservableObject
{
    public string SelectedItem { set; get; } = "";

    [ObservableProperty]
    private ObservableCollection<string> _MyItems;

    public SideBarViewModel(ITableColumnService tService)
    {
        _MyItems = tService.GetItems();
    }

    public SideBarViewModel() : this(new MockSidebarData())
    {
    }

}