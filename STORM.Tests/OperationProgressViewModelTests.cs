using Domain;
using Domain.Interfaces;
using Logic.ViewModels;
using NSubstitute;

namespace STORM.Tests;

public class OperationProgressViewModelTests
{
    private readonly IDataService _service;
    // before each
    public OperationProgressViewModelTests()
    {
        _service = Substitute.For<IDataService>();
        _service.UpdateShopFloorData(Arg.Any<IOperation>()).Returns(Task.CompletedTask);
    }

    [Fact]
    public void Value_WhenChangedAfterInit_CallsUpdateShopFloorData()
    {
        var operationVm = new OperationProgressViewModel(_service);
        operationVm.Value = 0;   // first set: old value is -1, update is skipped (see OnValueChanged)
        operationVm.Value = 50;  // second set: triggers UpdateShopFloorData

        _service.Received(1).UpdateShopFloorData(operationVm);
        Assert.Equal(50, operationVm.Progress.Value);
        Assert.Equal(StatusCode.Started, operationVm.Status);
    }

    [Fact]
    public void Value_OnInitialSet_DoesNotCallUpdateShopFloorData()
    {
        var operationVm = new OperationProgressViewModel(_service);
        operationVm.Value = 75;

        _service.DidNotReceive().UpdateShopFloorData(Arg.Any<IOperation>());
    }

    [Fact]
    public void Value_AfterUpdateProgressClick_IsAdditive()
    {
        var operationVm = new OperationProgressViewModel(_service);

        var before = operationVm.Value;
        operationVm.UpdateProgressClickCommand.Execute(null);
        
        Assert.Equal(before, operationVm.Value);

        var todo1 = Substitute.For<ITodo>();
        todo1.Todo = "todo1";
        todo1.Marked = true;
        operationVm.Operation.OperationsTodos.Add(todo1);
        operationVm.Operation.OperationsTodos.Add(Substitute.For<ITodo>());
        operationVm.Operation.OperationsTodos.Add(Substitute.For<ITodo>());
        operationVm.Operation.OperationsTodos.Add(Substitute.For<ITodo>());
        
        operationVm.UpdateProgressClickCommand.Execute(null);
        Assert.True(operationVm.Value > before);
        
    }

    [Theory]
    [InlineData("KAL")]     
    [InlineData("Carcass")]
    [InlineData("Setup")]
    [InlineData("Pending")]
    // 
    public void ToString_ContainsSidebarFilterTitle(string sidebarTitle)
    {
        var vm = new OperationProgressViewModel(_service)
        {
            Factory = "KAL",
            Process = "Carcass",
            Operation = new OperationTask { OpCode = OperationCode.Setup },
        };

        Assert.Contains(sidebarTitle, vm.ToString(), StringComparison.CurrentCultureIgnoreCase);
    }

    [Fact]
    public void ToString_DoesNotContainMachine()
    {
        var vm = new OperationProgressViewModel(_service) { Machine = "Carcass-01" };

        Assert.DoesNotContain("Carcass-01", vm.ToString());
    }

    [Fact]
    public void Failing_UpdataShopFloor_IsUnhandled()
    {
        var operationVm = new OperationProgressViewModel(_service)
        {
            Value = 1
        };
        _service.UpdateShopFloorData(operationVm).Returns(Task.FromException(new Exception("db fail")));
        operationVm.Value = 50;  // second set: triggers UpdateShopFloorData
        
    }
}
