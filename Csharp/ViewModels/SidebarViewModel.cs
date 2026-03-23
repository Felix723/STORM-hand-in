using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Csharp.Interfaces;
using Csharp.Models;
using Csharp.Services;

namespace Csharp.ViewModels;
public partial class SideBarViewModel : ViewModelBase, IMessenger // I ObservableObject
{

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NavTitle))]
    private SidebarItem? _selectedMenuItem; // consider two-way binding

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NavTitle))]
    public string _preFix = "Table view: ";
    public string NavTitle => $"{PreFix} › {SelectedMenuItem?.Title ?? "Home"}";
    
    public ObservableCollection<SidebarItem> NavigationItems { get; set; }  
    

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
        SelectedMenuItem = item;
        WeakReferenceMessenger.Default.Send(new NavigationMessage(item));
    }
    partial void OnSelectedMenuItemChanged(SidebarItem? item)
    {
        if (item != null) WeakReferenceMessenger.Default.Send(new NavigationMessage(item));
    }

    public bool IsRegistered<TMessage, TToken>(object recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
    {
        throw new NotImplementedException();
    }

    public void Register<TRecipient, TMessage, TToken>(TRecipient recipient, TToken token, MessageHandler<TRecipient, TMessage> handler) where TRecipient : class where TMessage : class where TToken : IEquatable<TToken>
    {
        throw new NotImplementedException();
    }

    public void UnregisterAll(object recipient)
    {
        throw new NotImplementedException();
    }

    public void UnregisterAll<TToken>(object recipient, TToken token) where TToken : IEquatable<TToken>
    {
        throw new NotImplementedException();
    }

    public void Unregister<TMessage, TToken>(object recipient, TToken token) where TMessage : class where TToken : IEquatable<TToken>
    {
        throw new NotImplementedException();
    }

    public TMessage Send<TMessage, TToken>(TMessage message, TToken token) where TMessage : class where TToken : IEquatable<TToken>
    {
        throw new NotImplementedException();
    }

    public void Cleanup()
    {
        throw new NotImplementedException();
    }

    public void Reset()
    {
        throw new NotImplementedException();
    }
}