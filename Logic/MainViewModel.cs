using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Domain.Implementations;
using Domain.Interfaces;
using Infrastructure.Mock.Services;

namespace Logic;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredTitle))]
    private ITreeItem? _selectedMenuItem; 

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredTitle))]
    private string _preFix = "Table view ";
    public string FilteredTitle => $"{PreFix} › {SelectedMenuItem?.Title ?? "Home"}";
    
    
    
    
    public List<ITreeItem> NavigationItems { get; set; } // Might want this to be an observable collection


    public List<IOperations> AllOperations { get; set; }
    
    public ObservableCollection<OperationsProgress> FilteredOperations { get; set; } = [];





    public MainViewModel(IDataService mService)
    {
        LoadDataAsync(mService);
    }

    public MainViewModel() : this(new MockDatabaseService())
    {
        
    }

    private async void LoadDataAsync(IDataService s)
    {
        var r = await s.GetSidebarItems();
        NavigationItems = r;
        var p = await s.GetOperationsTableData();
        AllOperations = p;
        foreach (var operations in p)
        {
            var w = (OperationsProgress)operations;
            FilteredOperations.Add(w);
        }

    }

}