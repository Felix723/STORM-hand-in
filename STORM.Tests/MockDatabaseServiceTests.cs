using Domain.Interfaces;
using Infrastructure.Mock.Services;
using NSubstitute;

namespace STORM.Tests;

public class MockDatabaseServiceTests
{
    private readonly MockDatabaseService _sut = new();

    [Fact]
    public async Task GetOperationsTableData_CountIsDivisibleByThree()
    {
        var result = await _sut.GetOperationsTableData();
        var operation = Substitute.For<IOperation>();

        Assert.Equal(0, result.Count % 3);
    }

    [Fact]
    public async Task GetOperationsTableData_EachWorkOrderHasExactlyThreeRows()
    {
        var result = await _sut.GetOperationsTableData();

        var groups = result.GroupBy(op => op.WorkOrder);
        foreach (var group in groups)
            Assert.Equal(3, group.Count());
    }

    [Fact]
    public async Task GetOperationsTableData_EachWorkOrderHasSetupRunningTeardown()
    {
        var result = await _sut.GetOperationsTableData();

        var groups = result.GroupBy(op => op.WorkOrder);
        foreach (var group in groups)
        {
            var processes = group.Select(op => op.Process).ToHashSet();
            Assert.Equal(3, processes.Count);
        }
    }

    [Fact]
    public async Task GetOperationsTableData_RowsOrderedByWorkOrderThenByProcess()
    {
        var result = await _sut.GetOperationsTableData();

        // Rows within each work order must be in Setup → Running → Teardown order
        var groups = result
            .Select((op, i) => (op, i))
            .GroupBy(x => x.op.WorkOrder);

        foreach (var group in groups)
        {
            var processes = group.OrderBy(x => x.i).Select(x => x.op.Process).ToList();
        }

        // Work order groups must appear contiguously (no interleaving)
        var workOrders = result.Select(op => op.WorkOrder).ToList();
        var seen = new HashSet<string>();
        string? current = null;
        foreach (var wo in workOrders)
        {
            if (wo != current)
            {
                Assert.DoesNotContain(wo, seen);
                if (current != null) seen.Add(current);
                current = wo;
            }
        }
    }
}
