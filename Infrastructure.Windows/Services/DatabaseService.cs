using Domain;
using Domain.Implementations;
using Domain.Interfaces;
using Opcenter.Database;
using Opcenter.Database.Models;
using System.Net.Mail;

namespace Infrastructure.Windows.Services;

public sealed class DatabaseService : IDataService
{
    private static DbHelper DbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;");
    private static DatabaseService instance = new DatabaseService();
    
    public readonly string relevant = "19603-PID-404";
    private MasterDbContext CreateContext => DbHelper.CreateMasterDbContext();


    private DatabaseService() { }
    public static DatabaseService Instance
    {
        get
        {
            instance ??= new DatabaseService(); // artifact, can be safely removed
            return instance;
        }
    }

    public async Task<List<ITreeItem>> GetSidebarData()
    {
        var tb = await this.GetOperationsTableData(); // TODO: optimize
        HashSet<string> workOrders = new(tb.Select(x => x.WorkOrder));
        HashSet<string> machines = new(tb.Select(x => x.Machine));
        HashSet<string> process = new();
        process.Add(nameof(OperationCode.Setup));
        process.Add(nameof(OperationCode.Running));
        process.Add(nameof(OperationCode.Teardown));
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
        using var ctx = CreateContext;
        List<OperationProgress> data = new();
        
        var ops = ctx.Operations.ToList().Where(x => x.OrderNo.Contains(relevant));
        
        foreach (Operation op in ops)
        {
            var _p = ctx.ShopFloorData.Where(x => x.OrderNo == op.OrderNo && x.OperationNo == op.OperationNo).FirstOrDefault(); // progress for a operation
            if (_p is null) continue;
            data.Add(OperationProgress.Build(op, _p));
        }

        return Task.FromResult<List<IOperation>>([.. data]);
    }
    public Task<ShopFloorData> GetShopFloorData(string orderNo) // add operationcode
    {
        using var ctx = CreateContext;
        var p = ctx.ShopFloorData.Where(x => x.OrderNo == orderNo).FirstOrDefault();
        if (p is null)
        {
            System.Diagnostics.Debug.WriteLine("There is not corresponding Shopfloor data. Run Init again");
            Init();
            //return Task.FromException<ShopFloorData>(new Exception($"order: ${orderNo} does not have ShopFloor data"));
        }
        return Task.FromResult<ShopFloorData>(p);
    }
    private async Task<ShopFloorData> CreateShopFloor(Operation operation)
    {
        using var ctx = CreateContext;
        // var resourceData =  ctx.OrdersResourceData
        //    .Where(r => r.OrderNo == operation.OrderNo && r.OperationNo == operation.OperationNo)
        //    .FirstOrDefault();

        var sfd = new ShopFloorData
        {
            OrderNo                  = operation.OrderNo,
            OperationNo              = operation.OperationNo,
            PlantID                  = operation.PlantID,
            OperationProgress        = 1,
            ActualOperationStartDate = new DateTime(1753, 1, 1),
            LastDeclarationDate      = new DateTime(1753, 1 ,1),
            TotalQuantityProduced    = 0.0,
            //ActualResource           = resourceData?.PrimaryResourceName ?? string.Empty,
            ActualResource = string.Empty,
            ActualFamilyReel = null,
            ActualReel = null,
            //Operation = operation
        };
        try
        {
            ctx.ShopFloorData.Add(sfd);
        } catch (Exception er)
        {
            System.Diagnostics.Debug.WriteLine("Hey!" + er);
        }
        var rows = -1;
        try
        {
            rows = await ctx.SaveChangesAsync();
        } catch (Exception e)
        {
            System.Diagnostics.Debug.WriteLine("Hey!!" + e);
        }
       

        if (rows == 0)
            throw new Exception($"Could not create ShopFloorData for order {operation.OrderNo}");

        return sfd;
    }
    public async Task UpdateShopFloorData(IOperation operation)
    {
        using var ctx = CreateContext;
        var sfd = ctx.ShopFloorData.FirstOrDefault(x =>
            x.OrderNo == operation.WorkOrder &&
            x.OperationNo == (int)operation.Progress);
        if (sfd is null) return;
        sfd.OperationProgress = operation.Progress;
        await ctx.SaveChangesAsync();
    }

    public async Task DeleteShopFloorData(IOperation operation)
    {
        using var ctx = CreateContext;
        var tbd = ctx.ShopFloorData.FirstOrDefault(x =>
            x.OrderNo == operation.WorkOrder &&
            x.OperationNo== (int)operation.Progress);

        ctx.Remove(tbd);
    }



    private Task<List<Operation>> GetOperationsMissingShopFloor()
    {
        using var ctx = CreateContext;
        List<Operation> data = new();

        var ops = ctx.Operations.ToList().Where(x => x.OrderNo.Contains(relevant));

        foreach (Operation op in ops)
        {
            var exists = ctx.ShopFloorData.Any(x => x.OrderNo == op.OrderNo && x.OperationNo == op.OperationNo && x.PlantID == op.PlantID);
            if (!exists)
            {
                data.Add(op);
            }

        }
        return Task.FromResult<List<Operation>>([.. data]);
    }
    public async Task<List<IOperation>> GetOperationsMissingShopFloorData()
    {
        List<IOperation> data = new();
        var missing = await this.GetOperationsMissingShopFloor();
        foreach (var op in missing)
        {
            data.Add(OperationProgress.Build(op, null));
        }
        return data;
    }


    private Task GetOrdersBy(string criteria)
    {
        using var ctx = CreateContext;
        var data = ctx.Orders.Where(o => o.OrderNo.StartsWith(criteria)).ToList();
       return Task.FromResult(data);
    }
    public async void Init()
    {
        var missing =  await this.GetOperationsMissingShopFloor();
        foreach(Operation op in missing)
        {
            var _p = await this.CreateShopFloor(op);

        }
        System.Diagnostics.Debug.WriteLine("Hey i am going to sync all the Orders and their Operations and Shopfloor data");
        //var count = 
        //Check Orders table --> see count

        // Check Operations --> check that count is above count times 3
            // if not check which order number is missing operations, add Setup and Teardown if missing or drop AKA make a method to "fix".
        
        //Check ShopFloor data has one for each 
    }

    public Task CreateShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task GetShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }
}