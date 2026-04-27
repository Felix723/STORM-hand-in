using Domain;
using Domain.Interfaces;
using Logic.ViewModels;
using Opcenter.Database;
using Opcenter.Database.Models;

namespace Infrastructure.Windows.Services;

public sealed class DatabaseService : IDataService
{
    private static DbHelper DbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;");
    private static DatabaseService instance = new DatabaseService();
    
    public readonly string relevant = "19603-PID-404";
    private MasterDbContext CreateContext => DbHelper.CreateDefaultMasterDbContext();


    private DatabaseService() { }
    public static DatabaseService Instance
    {
        get
        {
            instance ??= new DatabaseService();
            return instance;
        }
    }

    public async Task<List<ITreeItem>> GetSidebarData()
    {
        var tb = await this.GetOperationsTableData();
        HashSet<string> workOrders = new(tb.Select(x => x.WorkOrder));
        HashSet<string> machines = new(tb.Select(x => x.Machine));
        HashSet<string> process = new();
        process.Add(nameof(OperationCode.Setup));
        process.Add(nameof(OperationCode.Running));
        process.Add(nameof(OperationCode.Teardown));
        HashSet<string> status = new(tb.Select(x => x.Status));

        static FilterTreeItemViewModel MakeGroup(string title, HashSet<string> uniques) =>
            new()
            {
                Title = title,
                Children = uniques
                    .Order()
                    .Select(v => (ITreeItem)new FilterTreeItemViewModel { Title = v })
                    .ToList()
            };

        var data = new List<FilterTreeItemViewModel>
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
        var data = new List<IOperation>();
        
        var ops = ctx.Operations.Where(x => x.OrderNo.Contains(relevant)).ToList();
        
        foreach (Operation op in ops)
        {
            var _spf = ctx.ShopFloorData
                .Where(x => x.OrderNo == op.OrderNo && x.OperationNo == op.OperationNo)
                .FirstOrDefault();

            if (_spf is null)
            {
                System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Run Init again");
                data.Add(OperationProgressViewModel.Build(op, null));
                continue;
            }
            data.Add(OperationProgressViewModel.Build(op, _spf));
        }

        return Task.FromResult(data);
    }


    

    private async Task<ShopFloorData> CreateShopFloor(Operation operation, int? progress)
    {
        using var ctx = CreateContext;

        var sfd = new ShopFloorData
        {
            OrderNo                  = operation.OrderNo,
            OperationNo              = operation.OperationNo,
            PlantID                  = operation.PlantID,
            OperationProgress        = progress?? 0,
            ActualOperationStartDate = DateTime.Now,
            LastDeclarationDate      = DateTime.Now,
            TotalQuantityProduced    = 0.0,
            ActualResource           = string.Empty,
            ActualFamilyReel         = null,
            ActualReel               = null,
        };
            
        ctx.ShopFloorData.Add(sfd);
        await ctx.SaveChangesAsync();

        return sfd;
    }

    public async Task UpdateShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var sfd = ctx.ShopFloorData.FirstOrDefault(x =>
            x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Process);
        if (sfd is null)
        {
            await CreateShopFloorData(op);
            return;
        }
        sfd.OperationProgress = op.Progress;
        sfd.LastDeclarationDate = DateTime.Now;
        await ctx.SaveChangesAsync();
    }

    public async Task DeleteShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;

        var tbd = ctx.ShopFloorData.FirstOrDefault(x =>
        x.OrderNo == op.WorkOrder &&
        x.OperationNo == (int)op.Process);
        if(tbd is null) return;
        ctx.Remove(tbd);
        await ctx.SaveChangesAsync();
    }

    private Task<List<Operation>> GetOperationsMissingShopFloor()
    {
        using var ctx = CreateContext;
        var data = new List<Operation>();
        var ops = ctx.Operations.ToList().Where(x => x.OrderNo.Contains(relevant));

        foreach (Operation op in ops)
        {
            var exists = ctx.ShopFloorData.Any(x =>
                x.OrderNo == op.OrderNo &&
                x.OperationNo == op.OperationNo &&
                x.PlantID == op.PlantID);

            if (!exists)
                data.Add(op);
        }
        return Task.FromResult(data);
    }

    public async Task<List<IOperation>> GetOperationsMissingShopFloorData()
    {
        List<IOperation> data = new();
        var missing = await this.GetOperationsMissingShopFloor();
        foreach (var op in missing)
        {
            data.Add(OperationProgressViewModel.Build(op, null));
        }
        return data;
    }

    public async Task CreateShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var existing = await GetShopFloorData(op);
        if (existing != null) throw new Exception($"ShopFloorData for work order, ${op.WorkOrder}, already exists");
        var tbc = ctx.Operations.Where(x => x.OrderNo == op.WorkOrder).FirstOrDefault();
        if (tbc == null) throw new Exception("Could not create new shopfloor data from existing view model");
        await CreateShopFloor(tbc, op.Progress);
    }
    /// <summary>
    ///  Gives a single row of ShopFloorData for a given operation
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    public Task<ShopFloorData>? GetShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var p = ctx.ShopFloorData
            .Where(x => x.OrderNo == op.WorkOrder && x.OperationNo == (int)op.Process)
            .FirstOrDefault();
        if (p is null) return (null);

        return Task.FromResult<ShopFloorData>(p);
    }
    /// <summary>
    /// Returns 1 or more (up to 3 operations) rows of ShopFloorData for a given order
    /// </summary>
    /// <param name="orderNo"></param>
    /// <returns></returns>
    public Task<ShopFloorData>? GetShopFloorDataByOrder(string orderNo)
    {
        using var ctx = CreateContext;
        var p = ctx.ShopFloorData.Where(x => x.OrderNo == orderNo).FirstOrDefault();
        if (p is null)
        {
            System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Run Init again");
            return null;
        }
        return Task.FromResult<ShopFloorData>(p);
    }
    public async void Init()
    {
        var missing = await this.GetOperationsMissingShopFloor();
        foreach (Operation op in missing)
            await this.CreateShopFloor(op, null);
        // make a foreach for the Orders that are missing Operations
        System.Diagnostics.Debug.WriteLine("Synced Orders, Operations and ShopFloor data");
    }
}