using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Implementations;
using Domain.Interfaces;
using Infrastructure.Mock.Services;
using Infrastructure.Windows.Services;

namespace Logic;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _searchText = "";

    private List<IOperation> _allOperations = [];

    public ObservableCollection<FilterTreeItem> FilterOptions { get; } = [];

    public ObservableCollection<OperationProgress> FilteredOperations { get; } = [];

    private readonly IDataService _service;


    public MainViewModel(IDataService service)
    {
        _service = service;
        LoadDataAsync();
    }
    public MainViewModel() : this(new MockDatabaseService()) { }

    private async void LoadDataAsync()
    {
        _allOperations.Clear();
        FilteredOperations.Clear();
        var operations = await _service.GetOperationsTableData();
        _allOperations = operations;
        foreach (var op in operations) // TODO: make Register
        {
            var w = (OperationProgress)op;
            w.PropertyChanged += (_, _) =>
            {
                //TODO: only fire if property is relevant for the database.
                System.Diagnostics.Debug.WriteLine("The delegate fires services operation");
                _service.UpdateShopFloorData(w);
            };
            FilteredOperations.Add(w);
        }
        FilterOptions.Clear();
        var sidebarItems = await _service.GetSidebarData();
        foreach (var item in sidebarItems)
        {
            var node = (FilterTreeItem)item;
            RegisterPropertyChanged(node);
            FilterOptions.Add(node);
        }
    }

    private void RegisterPropertyChanged(FilterTreeItem item)
    {
        item.PropertyChanged += (_, _) => ApplyFilter();
        foreach (var child in item.Children.Cast<FilterTreeItem>())
            RegisterPropertyChanged(child);
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var selectedLeaves = FilterOptions
            .SelectMany(p => p.Children.Cast<FilterTreeItem>())
            .Where(c => c.Selected)
            .ToList();

        IEnumerable<IOperation> filtered = selectedLeaves.Count == 0
            ? _allOperations
            : _allOperations.Where(op =>
                selectedLeaves.Any(f => op.ToString()!.Contains(f.Title, StringComparison.CurrentCultureIgnoreCase)));

        if (!string.IsNullOrEmpty(SearchText))
            filtered = filtered.Where(op =>
                op.ToString()!.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase));

        FilteredOperations.Clear();
        foreach (var op in filtered)
            FilteredOperations.Add((OperationProgress)op);
    }

    [RelayCommand]
    private void ClearAll()
    {
        SearchText = "";
        foreach (var node in FilterOptions)
        {
            node.Selected = false;
            foreach (var child in node.Children.Cast<FilterTreeItem>())
                child.Selected = false;
        }
        ApplyFilter();
    }
    [RelayCommand]
    public void ClickInit(IDataService s)
    {
        _service.Init();
        LoadDataAsync();
    }
}