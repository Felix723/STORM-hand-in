using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Csharp.Interfaces;
using Csharp.Models;
using Csharp.Services;

namespace Csharp.ViewModels;
public partial class SideBarViewModel : ViewModelBase // I ObservableObject
{
    [ObservableProperty]
    private SidebarItem? _selectedMenuItem; // consider two-way binding
    
    public ObservableCollection<SidebarItem> NavigationItems { get; } = new();   
    

    public SideBarViewModel(ITableColumnService tService)
    {
        NavigationItems = tService.GetNavigationItems();
    }

    public SideBarViewModel() : this(new MockSidebarData())
    {
    }
    
    [RelayCommand]
    private void Navigate(SidebarItem item)
    {
        if (item == null) return;
        
        SelectedMenuItem = item;
        WeakReferenceMessenger.Default.Send(new NavigationMessage(item));
    }

}