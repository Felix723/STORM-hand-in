using Domain.Interfaces;
using Domain.Implementations;

namespace Infrastructure.Mock.Services;

public class MockDatabaseService : IDataService
{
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
                    new FilterTreeItem{ Title = "17517-PID-096 Rev.02-IdmRev-01-PB-01" },
                    new FilterTreeItem
                    {
                        Title = "XXXXX-ABC-XXX Abc.XX-AbcDef-XX-AB-XX",
                        Children =
                        {
                            new FilterTreeItem{ Title = "Fun" },
                        }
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

    public Task<List<IOperations>> GetOperationsTableData()
    {
         var data = new List<OperationsProgress>
        {
            new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = "Setup", Machine = "Inner liner", Status = "", Progress = -1 },
            new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = "Running", Machine = "Inner liner", Status = "", Progress = -1 },
            new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = "Teardown", Machine = "Inner liner", Status = "", Progress = -1 },
        };
        return Task.FromResult<List<IOperations>>([..data]);
    }
}
