using Domain.Interfaces;
using Infrastructure.Mock.Services;
using Logic;
using Logic.ViewModels;
using NSubstitute;

namespace STORM.Tests;

// LoadDataAsync is async void, so each test builds the VM then waits for it to settle.
public class MainViewModelTests
{
    private static async Task<MainViewModel> BuildAsync()
    {
        var vm = new MainViewModel(new MockDatabaseService());
        await vm.InitAsync;
        return vm;
    }

    [Fact]
    public async Task SearchText_FiltersOperations_CaseInsensitive()
    {
        var vm = await BuildAsync();
        var totalCount = vm.FilteredOperations.Count;

        vm.SearchText = "carcass";

        Assert.True(vm.FilteredOperations.Count < totalCount);
        Assert.All(vm.FilteredOperations, op =>
            Assert.Contains("carcass", op.ToString(), StringComparison.CurrentCultureIgnoreCase));
    }

    [Fact]
    public async Task SearchText_WhenCleared_RestoresFullList()
    {
        var vm = await BuildAsync();
        var totalCount = vm.FilteredOperations.Count;
        vm.SearchText = "Carcass";

        vm.SearchText = "";

        Assert.Equal(totalCount, vm.FilteredOperations.Count);
    }

    [Fact]
    public async Task SidebarFilter_SingleGroup_ShowsOnlyMatchingOperations()
    {
        var vm = await BuildAsync();
        var totalCount = vm.FilteredOperations.Count;
        var carcassFilter = vm.FilterOptions
            .First(f => f.Title == "Processes").Children
            .Cast<FilterOptionViewModel>()
            .First(c => c.Title == "Carcass");

        carcassFilter.SelectCommand.Execute(null);

        Assert.True(vm.FilteredOperations.Count < totalCount);
        Assert.All(vm.FilteredOperations, op =>
            Assert.Contains("Carcass", op.ToString(), StringComparison.CurrentCultureIgnoreCase));
    }

    [Fact]
    public async Task SidebarFilter_TwoGroups_ANDsConditions()
    {
        var vm = await BuildAsync();
        var carcassFilter = vm.FilterOptions
            .First(f => f.Title == "Processes").Children
            .Cast<FilterOptionViewModel>()
            .First(c => c.Title == "Carcass");
        var setupFilter = vm.FilterOptions
            .First(f => f.Title == "Operations").Children
            .Cast<FilterOptionViewModel>()
            .First(c => c.Title == "Setup");

        carcassFilter.SelectCommand.Execute(null);
        setupFilter.SelectCommand.Execute(null);

        Assert.All(vm.FilteredOperations, op =>
        {
            Assert.Contains("Carcass", op.ToString(), StringComparison.CurrentCultureIgnoreCase);
            Assert.Contains("Setup",   op.ToString(), StringComparison.CurrentCultureIgnoreCase);
        });
    }

    [Fact]
    public async Task ClearAllCommand_ResetsFiltersAndSearch()
    {
        var vm = await BuildAsync();
        var before = vm.FilteredOperations.Count;
        vm.SearchText = "Carcass";
        vm.FilterOptions
            .First(f => f.Title == "Processes").Children
            .Cast<FilterOptionViewModel>()
            .First(c => c.Title == "Carcass")
            .SelectCommand.Execute(null);

        vm.ClearAllCommand.Execute(null);

        Assert.Equal(vm.FilteredOperations.Count, before);
        Assert.Equal(string.Empty, vm.SearchText);
    }

    [Fact]
    public async Task LoadData_WhenServiceThrows_SetsErrorState()
    {
        var service = Substitute.For<IDataService>();
        service.GetOperationsTableData()
            .Returns(Task.FromException<List<IOperation>>(new Exception("DB unavailable")));
        service.GetSidebarData()
            .Returns(Task.FromResult(new List<IFilterOption>()));

        var vm = new MainViewModel(service);
        await vm.InitAsync;

        Assert.True(vm.ErrorState);
    }
}
