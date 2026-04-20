using Domain.Interfaces;
using Domain.Implementations;

namespace Infrastructure.Mock.Services;

public class MockDatabaseService : IDataService
{
    private readonly Dictionary<string, OperationProgress> _operations = new()
    {
        //{ "17517-PID-096-Setup", new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = OperationCode.Setup, Machine = "Inner liner", Status = "", Progress = 0 } },
        //{ "17517-PID-096-Running", new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = OperationCode.Running, Machine = "Inner liner", Status = "", Progress = 42 } },
        //{ "17517-PID-096-Teardown", new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = OperationCode.Teardown, Machine = "Inner liner", Status = "", Progress = 0 } },
        //{ "28340-CRC-011-Setup", new (){ WorkOrder = "28340-CRC-011 Rev.01-IdmRev-02-PA-03", Process = OperationCode.Setup, Machine = "Carcass", Status = "", Progress = 0 } },
        //{ "28340-CRC-011-Running", new (){ WorkOrder = "28340-CRC-011 Rev.01-IdmRev-02-PA-03", Process = OperationCode.Running, Machine = "Carcass", Status = "", Progress = 75 } },
        //{ "28340-CRC-011-Teardown", new (){ WorkOrder = "28340-CRC-011 Rev.01-IdmRev-02-PA-03", Process = OperationCode.Teardown, Machine = "Carcass", Status = "", Progress = 0 } },
        //{ "39201-TEN-007-Setup", new (){ WorkOrder = "39201-TEN-007 Rev.03-IdmRev-01-PB-02", Process = OperationCode.Setup, Machine = "Tensil", Status = "", Progress = 100 } },
        //{ "39201-TEN-007-Running", new (){ WorkOrder = "39201-TEN-007 Rev.03-IdmRev-01-PB-02", Process = OperationCode.Running, Machine = "Tensil", Status = "", Progress = 33 } },
        //{ "39201-TEN-007-Teardown", new (){ WorkOrder = "39201-TEN-007 Rev.03-IdmRev-01-PB-02", Process = OperationCode.Teardown, Machine = "Tensil", Status = "", Progress = 0 } }
    };
    private string GetKey(IOperation op) => $"{op.WorkOrder}-{op.Process}"; 
    
    public Task<List<ITreeItem>> GetSidebarData()
    {
        var data = new List<FilterTreeItem>
        {
            new ()
            {
                Title = "Work orders",
                Children =
                {
                    new FilterTreeItem{ Title = "17517-PID-096 Rev.02-IdmRev-01-PB-01" },
                    new FilterTreeItem{ Title = "28340-CRC-011 Rev.01-IdmRev-02-PA-03" },
                    new FilterTreeItem{ Title = "39201-TEN-007 Rev.03-IdmRev-01-PB-02" },
                },
            },
            new ()
            {
                Title = "Machines",
                Children =
                {
                    new FilterTreeItem { Title = "Carcass" },
                    new FilterTreeItem { Title = "Tensil" },
                    new FilterTreeItem { Title = "Liner" },
                    new FilterTreeItem { Title = "Pressure armor"}
                }
            },
            new ()
            {
                Title = "Process",
                Children =
                {
                    //new FilterTreeItem { Title = OperationCode.Setup },
                    //new FilterTreeItem { Title = OperationCode.Running },
                    //new FilterTreeItem { Title = OperationCode.Teardown }
                }
            },
        };

        return Task.FromResult<List<ITreeItem>>([..data]);
    }

    public Task<List<IOperation>> GetOperationsTableData()
    {
        return Task.FromResult(_operations.Values.Cast<IOperation>().ToList());
    }
    

    public Task UpdateOperation(IOperation updatedOperation)
    {
        Console.WriteLine("Updating database :)");
        var key = GetKey(updatedOperation);

        if (_operations.ContainsKey(key))
        {
            var existing = _operations[key];
            existing.Machine = updatedOperation.Machine;
            existing.Status = updatedOperation.Status;
            existing.Progress = updatedOperation.Progress;
        }
        
        return Task.CompletedTask;
    }

    public void Init()
    {
        throw new NotImplementedException();
    }

    public Task UpdateShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task<List<IOperation>> GetOperationsMissingShopFloorData()
    {
        throw new NotImplementedException();
    }

    public Task CreateShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task GetShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task DeleteShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }
}