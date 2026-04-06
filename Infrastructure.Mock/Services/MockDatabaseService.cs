using Domain.Interfaces;
using Domain.Implementations;

namespace Infrastructure.Mock.Services;

public class MockDatabaseService : IDataService
{
    private readonly Dictionary<string, OperationProgress> _operations = new()
    {
        { "17517-PID-096-Setup", new (){ WorkOrder = "17517-PID-096", Process = "Setup", Machine = "Inner liner", Status = "Started", Progress = -1 } },
        { "17517-PID-096-Running", new (){ WorkOrder = "17517-PID-096", Process = "Production", Machine = "Inner liner", Status = "Active", Progress = -1 } },
        { "17517-PID-096-Teardown", new (){ WorkOrder = "17517-PID-096", Process = "Teardown", Machine = "Inner liner", Status = "Active", Progress = -1 } }
    };
    private string GetKey(IOperation op) => $"{op.WorkOrder}-{op.Process}"; 
    
    public Task<List<ITreeItem>> GetSidebarItems()
    {
        var data = new List<FilterTreeItem>
        {
            new (){ Title = "Home" },
            new () 
            { 
                Title = "Work orders",
                Children =
                {
                    new FilterTreeItem{ Title = "17517-PID-096" },
                    new FilterTreeItem
                    {
                        Title = "XXXXX-ABC-XXX Abc.XX-AbcDef-XX-AB-XX",
                        Children = { new FilterTreeItem{ Title = "Fun" } }
                    }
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
                    new FilterTreeItem { Title = "Setup" },
                    new FilterTreeItem { Title = "Production" }, 
                    new FilterTreeItem { Title = "Teardown" }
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
    
}