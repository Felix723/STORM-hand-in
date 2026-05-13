using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;
using Domain.Interfaces;
using Logic.ViewModels;

namespace Logic;

public partial class MainViewModel : ObservableObject
{

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FirstWorkOrder))]
    [NotifyPropertyChangedFor(nameof(FirstThreeItems))]
    [NotifyPropertyChangedFor(nameof(LastWorkOrder))]
    [NotifyPropertyChangedFor(nameof(showTeardownTodos))]
    [NotifyPropertyChangedFor(nameof(showSetupTodos))]
    private string _searchText = "";
    
    [ObservableProperty]
    public bool _errorState = false;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHomeView))]
    [NotifyPropertyChangedFor(nameof(IsDashboardView))]
    [NotifyPropertyChangedFor(nameof(FirstWorkOrder))]
    [NotifyPropertyChangedFor(nameof(LastWorkOrder))]
    [NotifyPropertyChangedFor(nameof(FirstThreeItems))]
    [NotifyPropertyChangedFor(nameof(showTeardownTodos))]
    [NotifyPropertyChangedFor(nameof(showSetupTodos))]
    public ActiveView _activeView = ActiveView.Home;

    private List<IOperation> _allOperations = [];

    public ObservableCollection<FilterFilterOptionViewModel> FilterOptions { get; } = [];
    
    public ObservableCollection<OperationProgressViewModel> FilteredOperations { get; } = [];
    

    public bool IsHomeView => ActiveView == ActiveView.Home;
    public bool IsDashboardView => ActiveView == ActiveView.Dashboard;

    public OperationProgressViewModel? FirstWorkOrder => FilteredOperations.FirstOrDefault();
    public IEnumerable<IOperation>? FirstThreeItems => 
        _allOperations
            .Where(x => x.WorkOrder == FirstWorkOrder?.WorkOrder)
            .Take(3) ?? null;
    public OperationProgressViewModel? LastWorkOrder => (OperationProgressViewModel)FirstThreeItems.LastOrDefault();
    // if firstthree.first().Status !=StaVtusCodeFinisehd 
    //      bool show Setup = true ? false
    //if  firstthreee.[2].Status !=StatusCodeFinsished
    public bool showSetupTodos => FirstThreeItems != null && FirstThreeItems.First().Status != StatusCode.Finished;
    public bool showTeardownTodos => FirstThreeItems != null && FirstThreeItems.Last().Status != StatusCode.Finished;
    
    private readonly IDataService _service;

    public MainViewModel(IDataService service)
    {
        _service = service;
        LoadDataAsync();
    }

    //public MainViewModel() : this(new MockDatabaseService()) { }

    private async void LoadDataAsync()
    {
        _allOperations.Clear();
        FilteredOperations.Clear();
        FilterOptions.Clear();
        var operations = await _service.GetOperationsTableData();
        var sidebarItems = await _service.GetSidebarData();
        
        await RunGracefully(async () =>
        {
            operations = await _service.GetOperationsTableData();
            sidebarItems = await _service.GetSidebarData();
        });


        _allOperations = operations;
        foreach (var op in operations)
        { 
            var vm = (OperationProgressViewModel)op;
            FilteredOperations.Add(vm);
        }

        // Populate the FilterOpetions
        // When a FilterOption is selected, run the filtered list re-applies
        foreach (var item in sidebarItems)
        {
            var node = (FilterFilterOptionViewModel) item;
            RegisterPropertyChanged(node);
            FilterOptions.Add(node);
        }
    }

    private void RegisterPropertyChanged(FilterFilterOptionViewModel item)
    {
        item.PropertyChanged += (_, _) => ApplyFilter();
        foreach (var child in item.Children)
            RegisterPropertyChanged((FilterFilterOptionViewModel)child);
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        // Group selected children by their parent.
        // Within a group: OR (additive). Between groups: AND (eliminatory).
        var selectedByParent = FilterOptions
            .Select(parent => parent.Children.Where(c => c.Selected?? false).ToList())
            .Where(group => group.Count > 0)
            .ToList();

        IEnumerable<IOperation> filtered = selectedByParent.Count == 0
            ? _allOperations
            : _allOperations.Where(op =>
                selectedByParent.All(group =>
                    group.Any(f => op.ToString()!.Contains(f.Title, StringComparison.CurrentCultureIgnoreCase))));

        if (!string.IsNullOrEmpty(SearchText))
            filtered = filtered.Where(op =>
                op.ToString()!.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase));

        FilteredOperations.Clear();
        foreach (var op in filtered)
            FilteredOperations.Add((OperationProgressViewModel)op);
    }
    
    private async Task RunGracefully(Func<Task> deleg, [CallerMemberName] String methodName = "")
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"Running ${methodName}");
            await deleg();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in {methodName}: {ex.Message}");
            ErrorState = true;
        }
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
    private void Dashboard()
    {
        ActiveView = ActiveView.Dashboard;
        System.Diagnostics.Debug.WriteLine($"active view is now: ${ActiveView} and {LastWorkOrder}" );
    }
    [RelayCommand]
    private void Home()
    {
        ActiveView = ActiveView.Home;
        System.Diagnostics.Debug.WriteLine($"active view is now: ${ActiveView}");
    }
}