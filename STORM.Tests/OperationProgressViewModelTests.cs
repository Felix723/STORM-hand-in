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
    public void Value_AfterTodoCompleted_CallsUpdateShopFloorData()
    {
        var
    }
}
