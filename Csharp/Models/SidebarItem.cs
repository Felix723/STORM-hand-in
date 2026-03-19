using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace Csharp.Models;

public partial class SidebarItem : ObservableObject
{
    public string Title { get; set; }
    
    public ObservableCollection<SidebarItem> Children { get; set; } = new();

    [RelayCommand]
    private void Click()
    {
        if (this == null) return;
        
        WeakReferenceMessenger.Default.Send(new NavigationMessage(this));
    }
}