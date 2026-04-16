using Domain.Implementations;
using Domain.Interfaces;
using Domain;
using Opcenter.Database;
using Opcenter.Database.Models;

namespace Infrastructure.Windows.Services;

public class DatabaseService : IDataService
{
    private readonly string relavent = "19603-PID-404";
    public static DbHelper DbHelper { get; private set; }
    public MasterDbContext Context { get; private set; }
    
    public DatabaseService()
    {
        DbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;");
        Context = DbHelper.CreateMasterDbContext();
    }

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

        return Task.FromResult<List<ITreeItem>>([.. data]);
    }

    public Task<List<IOperation>> GetOperationsTableData()
    {
        var data = new List<OperationProgress>
        {
            new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = ProcessType.Setup, Machine = "Inner liner", Status = "", Progress = 0 },
            new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = ProcessType.Running, Machine = "Inner liner", Status = "", Progress = 0 },
            new (){ WorkOrder = "17517-PID-096 Rev.02-IdmRev-01-PB-01", Process = ProcessType.Teardown, Machine = "Inner liner", Status = "", Progress = 0 },
            new (){ WorkOrder = "20005-PID-096 Rev.02-IdmRev-01-PB-01", Process = ProcessType.Setup, Machine = "Carcass", Status = "", Progress = 100 },
            new (){ WorkOrder = "20005-PID-096 Rev.02-IdmRev-01-PB-01", Process = ProcessType.Running, Machine = "Carcass", Status = "", Progress = 67 },
            new (){ WorkOrder = "20005-PID-096 Rev.02-IdmRev-01-PB-01", Process = ProcessType.Teardown, Machine = "Carcass", Status = "", Progress = 0 },
        };
        var d = Context.Operations.ToList().Where(x => x.OrderNo.Contains(relavent));
        
        foreach (Operation op in d)
        {
            var _p = Context.ShopFloorData.Where(x => x.OrderNo == op.OrderNo).FirstOrDefault();
            if (_p is null)
            {
                System.Diagnostics.Debug.WriteLine("There is not corresponding Shopfloor data. Run Init again");
                Init();
            }
            data.Add(OperationProgress.Build(op, _p));
        }

        return Task.FromResult<List<IOperation>>([.. data]);
    }

    public Task UpdateOperation(IOperation missing_name)
    {
        throw new NotImplementedException();
    }

    private Task GetOrdersBy(string criteria)
    {
       var data = Context.Orders.Where(o => o.OrderNo.StartsWith(criteria)).ToList();
       return Task.FromResult(data);
    }
    public void Init()
    {
        System.Diagnostics.Debug.WriteLine("Hey i am going to sync all the Orders and their Operations and Shopfloor data");
        //var count = 
        //Check Orders table --> see count

        // Check Operations --> check that count is above count times 3
            // if not check which order number is missing operations, add Setup and Teardown if missing or drop AKA make a method to "fix".
        
        //Check ShopFloor data has one for each 
    }
}