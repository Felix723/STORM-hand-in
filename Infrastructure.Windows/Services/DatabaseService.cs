using Domain.Implementations;
using Domain.Interfaces;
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

    public async Task<List<ITreeItem>> GetSidebarItems()
    {
        var tb = await this.GetOperationsTableData(); // TODO: optimize
        HashSet<string> workOrders = new(tb.Select(x => x.WorkOrder));
        HashSet<string> machines = new(tb.Select(x => x.Machine));
        HashSet<string> process = new(tb.Select(x => x.Process));
        HashSet<string> status = new(tb.Select(x => x.Status));
        //In case of duplicates in any of the above, check for case sensitivity or whitespace


        static FilterTreeItem MakeGroup(string title, HashSet<string> uniques) =>
            new() { Title = title,
                    Children = uniques
                    .Order()
                    .Select(v => (ITreeItem)new FilterTreeItem { Title = v })
                    .ToList()};

        var data = new List<FilterTreeItem>
        {
            MakeGroup("Work Orders", workOrders),
            MakeGroup("Machines", machines),
            MakeGroup("Processes", process),
            MakeGroup("Status", status)
        };

        return await Task.FromResult<List<ITreeItem>>([.. data]);
    }

    public Task<List<IOperation>> GetOperationsTableData()
    {
        List<OperationProgress> data = new();
        
        var ops = Context.Operations.ToList().Where(x => x.OrderNo.Contains(relavent));
        
        foreach (Operation op in ops)
        {
            var _p = Context.ShopFloorData.Where(x => x.OrderNo == op.OrderNo).FirstOrDefault(); // progress for a operation
            if (_p is null)
            {
                System.Diagnostics.Debug.WriteLine("There is not corresponding Shopfloor data. Run Init again");
                Init();
            }
            data.Add(OperationProgress.Build(op, _p));
        }

        return Task.FromResult<List<IOperation>>([.. data]);
    }
    public Task<ShopFloorData> GetShopFloorData(string orderNo)
    {

        var p = Context.ShopFloorData.Where(x => x.OrderNo == orderNo).FirstOrDefault();
        if (p is null)
        {
            System.Diagnostics.Debug.WriteLine("There is not corresponding Shopfloor data. Run Init again");
            Init();
            //return Task.FromException<ShopFloorData>(new Exception($"order: ${orderNo} does not have ShopFloor data"));
        }
        return Task.FromResult<ShopFloorData>(p);
    }
    public async Task<ShopFloorData> CreateShopFloorData(Operation operation)
    {
        var resourceData = Context.OrdersResourceData
            .Where(r => r.OrderNo == operation.OrderNo && r.OperationNo == operation.OperationNo)
            .FirstOrDefault();

        var sfd = new ShopFloorData
        {
            OrderNo                  = operation.OrderNo,
            OperationNo              = operation.OperationNo,
            PlantID                  = operation.PlantID,
            OperationProgress        = 0,
            ActualOperationStartDate = null,
            LastDeclarationDate      = null,
            TotalQuantityProduced    = 0.0,
            ActualResource           = resourceData?.PrimaryResourceName ?? string.Empty,
            Operation                = operation
        };

        Context.ShopFloorData.Add(sfd);
        var rows = await Context.SaveChangesAsync();

        if (rows == 0)
            throw new Exception($"Could not create ShopFloorData for order {operation.OrderNo}");

        return sfd;
    }


    public Task<List<Operation>> GetOperationsMissingShopFloorData()
    {
        List<Operation> data = new();

        var ops = Context.Operations.ToList().Where(x => x.OrderNo.Contains(relavent));

        foreach (Operation op in ops)
        {
            var _p = Context.ShopFloorData.Where(x => x.OrderNo == op.OrderNo).FirstOrDefault(); // progress for a operation
            if (_p is null)
            {
                data.Add(op);
            }

        }
        return Task.FromResult<List<Operation>>([.. data]);
    }




    public Task UpdateOperation(IOperation missing_name)
    {
        //Given some IOperation, make it compatible with Opcenter.database.models.ShopFloorData
        //Context.Update
        throw new NotImplementedException();
    }

    private Task GetOrdersBy(string criteria)
    {
       var data = Context.Orders.Where(o => o.OrderNo.StartsWith(criteria)).ToList();
       return Task.FromResult(data);
    }
    public async void Init()
    {
        var missing =  await this.GetOperationsMissingShopFloorData();
        foreach(Operation op in missing)
        {
            var _p = CreateShopFloorData(op);

        }
        System.Diagnostics.Debug.WriteLine("Hey i am going to sync all the Orders and their Operations and Shopfloor data");
        //var count = 
        //Check Orders table --> see count

        // Check Operations --> check that count is above count times 3
            // if not check which order number is missing operations, add Setup and Teardown if missing or drop AKA make a method to "fix".
        
        //Check ShopFloor data has one for each 
    }
}