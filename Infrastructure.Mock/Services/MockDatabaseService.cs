using Domain;
using Domain.Implementations;
using Domain.Interfaces;

namespace Infrastructure.Mock.Services;

public class MockDatabaseService : IDataService
{
    private readonly List<OperationDto> _operations =
    [
        new() { WorkOrder = "17517-PID-096 Rev.02", Process = OperationCode.Setup,    Machine = "Inner liner",      Progress = 0   },
        new() { WorkOrder = "17517-PID-096 Rev.02", Process = OperationCode.Running,  Machine = "Inner liner",      Progress = 42  },
        new() { WorkOrder = "17517-PID-096 Rev.02", Process = OperationCode.Teardown, Machine = "Inner liner",      Progress = 0   },
        new() { WorkOrder = "28340-CRC-011 Rev.01", Process = OperationCode.Setup,    Machine = "Carcass",          Progress = 0   },
        new() { WorkOrder = "28340-CRC-011 Rev.01", Process = OperationCode.Running,  Machine = "Carcass",          Progress = 75  },
        new() { WorkOrder = "28340-CRC-011 Rev.01", Process = OperationCode.Teardown, Machine = "Carcass",          Progress = 0   },
        new() { WorkOrder = "39201-TEN-007 Rev.03", Process = OperationCode.Setup,    Machine = "Tensil",           Progress = 100 },
        new() { WorkOrder = "39201-TEN-007 Rev.03", Process = OperationCode.Running,  Machine = "Tensil",           Progress = 33  },
        new() { WorkOrder = "39201-TEN-007 Rev.03", Process = OperationCode.Teardown, Machine = "Tensil",           Progress = 0   },
    ];

    public Task<List<FilterItemDto>> GetSidebarData()
    {
        var data = new List<FilterItemDto>
        {
            new()
            {
                Title = "Work orders",
                Children =
                [
                    new FilterItemDto { Title = "17517-PID-096 Rev.02" },
                    new FilterItemDto { Title = "28340-CRC-011 Rev.01" },
                    new FilterItemDto { Title = "39201-TEN-007 Rev.03" },
                ]
            },
            new()
            {
                Title = "Machines",
                Children =
                [
                    new FilterItemDto { Title = "Carcass" },
                    new FilterItemDto { Title = "Tensil" },
                    new FilterItemDto { Title = "Inner liner" },
                    new FilterItemDto { Title = "Pressure armor" }
                ]
            },
            new()
            {
                Title = "Process",
                Children =
                [
                    new FilterItemDto { Title = nameof(OperationCode.Setup) },
                    new FilterItemDto { Title = nameof(OperationCode.Running) },
                    new FilterItemDto { Title = nameof(OperationCode.Teardown) }
                ]
            },
        };

        return Task.FromResult(data);
    }

    public Task<List<OperationDto>> GetOperationsTableData() =>
        Task.FromResult(_operations.ToList());

    public Task UpdateShopFloorData(OperationDto op)
    {
        Console.WriteLine($"Mock: UpdateShopFloorData {op.WorkOrder} {op.Process} → {op.Progress}");
        return Task.CompletedTask;
    }

    public Task<List<OperationDto>> GetOperationsMissingShopFloorData() =>
        Task.FromResult(new List<OperationDto>());

    public void Init() { }

    public Task CreateShopFloorData(OperationDto op) => throw new NotImplementedException();
    public Task GetShopFloorData(OperationDto op)    => throw new NotImplementedException();
    public Task DeleteShopFloorData(OperationDto op) => throw new NotImplementedException();
}