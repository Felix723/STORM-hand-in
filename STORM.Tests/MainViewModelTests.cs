using Domain;
using Infrastructure.Mock.Services;
using Logic;

namespace STORM.Tests;

/// <summary>
/// MainViewModel uses async void LoadDataAsync so we need a small delay to let it complete.
/// Using Task.Delay is acceptable here because MainViewModel is not designed for testability yet.
/// </summary>
public class MainViewModelTests
{
    [Fact]
    public async Task MainViewModel_LoadsAllOperationsFromService()
    {
        var service = new MockDatabaseService();
        var expectedCount = (await service.GetOperationsTableData()).Count;

        var vm = new MainViewModel(service);
        await Task.Delay(200); // allow async void LoadDataAsync to complete

        Assert.Equal(expectedCount, vm.FilteredOperations.Count);
    }

    [Fact]
    public async Task MainViewModel_FilterByWorkOrder_KeepsAllThreeProcessRows()
    {
        var service = new MockDatabaseService();
        var allOps = await service.GetOperationsTableData();
        var firstWorkOrder = allOps.First().WorkOrder;

        var vm = new MainViewModel(service);
        await Task.Delay(200);

        // Simulate clicking the first work order filter node
        var workOrderFilter = vm.FilterOptions
            .SelectMany(Flatten)
            .First(f => f.Title == firstWorkOrder);

        workOrderFilter.ClickCommand.Execute(null);
        await Task.Delay(50);

        Assert.Equal(3, vm.FilteredOperations.Count);
        Assert.Equal(0, vm.FilteredOperations.Count % 3);
    }

    private static IEnumerable<Domain.Implementations.FilterTreeItem> Flatten(
        Domain.Interfaces.IFilterOption node)
    {
        if (node is Domain.Implementations.FilterTreeItem f)
        {
            yield return f;
            foreach (var child in node.Children.SelectMany(Flatten))
                yield return child;
        }
    }
}
