using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Interfaces;
using Logic.ViewModels;

namespace Logic;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _searchText = "";

    private List<OperationProgressViewModel> _allOperations = [];

    public ObservableCollection<FilterTreeItemViewModel> FilterOptions { get; } = [];

    public ObservableCollection<OperationProgressViewModel> FilteredOperations { get; } = [];

    private readonly IDataService _service;

    public MainViewModel(IDataService service)
    {
        _service = service;
        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        _allOperations.Clear();
        FilteredOperations.Clear();

        var operations = await _service.GetOperationsTableData();
        foreach (var dto in operations)
        {
            var vm = new OperationProgressViewModel(dto);
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(OperationProgressViewModel.Progress))
                {
                    System.Diagnostics.Debug.WriteLine("Persisting progress change");
                    _service.UpdateShopFloorData(vm.ToDto());
                }
            };
            _allOperations.Add(vm);
            FilteredOperations.Add(vm);
        }

        FilterOptions.Clear();
        var sidebarItems = await _service.GetSidebarData();
        foreach (var dto in sidebarItems)
        {
            var node = new FilterTreeItemViewModel(dto);
            RegisterPropertyChanged(node);
            FilterOptions.Add(node);
        }
    }

    private void RegisterPropertyChanged(FilterTreeItemViewModel item)
    {
        item.PropertyChanged += (_, _) => ApplyFilter();
        foreach (var child in item.Children)
            RegisterPropertyChanged(child);
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var selectedLeaves = FilterOptions
            .SelectMany(p => p.Children)
            .Where(c => c.Selected)
            .ToList();

        IEnumerable<OperationProgressViewModel> filtered = selectedLeaves.Count == 0
            ? _allOperations
            : _allOperations.Where(op =>
                selectedLeaves.Any(f => op.ToString()!.Contains(f.Title, StringComparison.CurrentCultureIgnoreCase)));

        if (!string.IsNullOrEmpty(SearchText))
            filtered = filtered.Where(op =>
                op.ToString()!.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase));

        FilteredOperations.Clear();
        foreach (var op in filtered)
            FilteredOperations.Add(op);
    }

    [RelayCommand]
    private void ClearAll()
    {
        SearchText = "";
        foreach (var node in FilterOptions)
        {
            node.Selected = false;
            foreach (var child in node.Children)
                child.Selected = false;
        }
        ApplyFilter();
    }

    [RelayCommand]
    private void ClickInit()
    {
        _service.Init();
        LoadDataAsync();
    }
}