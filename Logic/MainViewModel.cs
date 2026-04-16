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

    [ObservableProperty] private List<FilterTreeItem> _selectedFilters;
    
    [ObservableProperty]
    private string _searchText = "";

    // [ObservableProperty]
    // [NotifyPropertyChangedFor(nameof(FilteredTitle))]
    private string _preFix = "Table view ";
    public string FilteredTitle => $"{_preFix} › Home";
    
    
    
    
    private List<ITreeItem> _allFilterOptions;
    
    public ObservableCollection<FilterTreeItem> FilterOptions { get; } = [];   // Consideration: ItemsView of type CollectionViewSource


    private List<IOperation> _allOperations;
    
    public ObservableCollection<OperationProgress> FilteredOperations { get; } = [];   // Consideration: ItemsView of type CollectionViewSource
                                                                                            // instead of manually 
    



    public MainViewModel(IDataService mService)
    {
        LoadDataAsync(mService); // Initializes members remaining
    }

    public MainViewModel() : this(new MockDatabaseService())
    {
        
    }

    private async void LoadDataAsync(IDataService s)
    {
        var r = await s.GetSidebarItems();
        _allFilterOptions = await s.GetSidebarItems();
        foreach (var item in r)
        {
            var w = (FilterTreeItem)item;
            RegisterPropertyChanged(w);
            FilterOptions.Add(w);
        }
        var p = await s.GetOperationsTableData();
        _allOperations = p;
        foreach (var operations in p)
        {
            var w = (OperationProgress)operations;
            w.PropertyChanged += (o, e) =>
            {
                //TODO: only fire if property is relevant for the database. Example: progress gets set to 100 and updates the statues --> Fires 2 database updates.
                //s.UpdateOperation(w);
            };
            FilteredOperations.Add(w);
        }

    }
    
    void RegisterPropertyChanged(FilterTreeItem item)
    {
        item.PropertyChanged += (o, e) => ApplyItemFilter();
        foreach (var child in item.Children.Cast<FilterTreeItem>())
            RegisterPropertyChanged(child);
    }


    partial void OnSearchTextChanged(string value)
    {
        ApplyFilter();
    }
    
    partial void OnSelectedMenuItemChanged(ITreeItem? t)
    {
        Console.WriteLine("Yes");
        ApplyFilter();
    }
    
    private void ApplyItemFilter()
    {
        FilteredOperations.Clear();
        
        IEnumerable<FilterTreeItem> Flatten(IEnumerable<FilterTreeItem> nodes) =>
            nodes.SelectMany(n => new[] { n }.Concat(Flatten(n.Children.Cast<FilterTreeItem>())));

        SelectedFilters = Flatten(FilterOptions)
            .Where(op => op.Selected)
            .ToList();
        
        var filtered = SelectedFilters.Any(filter => filter.Title.Equals("Home"))
            ? _allOperations
            : _allOperations.Where(op =>
                SelectedFilters.Any(filter => op.ToString()!.Contains(filter.Title)));
        
        foreach (var operation in filtered)
        {
            var op = (OperationProgress)operation;
            FilteredOperations.Add(op);
        }
    }
    private void ApplyFilter()
    {
        System.Diagnostics.Debug.WriteLine("Are we even filtering?");
        FilteredOperations.Clear();
        var filtered = string.IsNullOrEmpty(SearchText)
            ? _allOperations
            : _allOperations.Where(o =>
                o.ToString()!.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase));

        foreach (var op in filtered)
        {
            System.Diagnostics.Debug.WriteLine(op.ToString());
            FilteredOperations.Add((OperationProgress)op);
        }
            
    }

}