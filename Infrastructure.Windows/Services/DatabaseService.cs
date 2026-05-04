using Domain;
using Domain.Interfaces;
using Logic.ViewModels;
using Microsoft.EntityFrameworkCore;
using Opcenter.Database;
using Opcenter.Database.Models;
using System.Collections.Specialized;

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
        //HashSet<string> workOrders = new(tb.Select(x => x.WorkOrder));
        SortedSet<string> factories = new(); // todo make hashset and use makegroup
        factories.Add("ACU");
        factories.Add("KAL");
        factories.Add("THI");
        SortedSet<ProcessCode> processes = new(tb.Select(x => x.Process));
        SortedSet<OperationCode> operations = new(tb.Select(x => x.Operation));
        SortedSet<StatusCode> status = new(tb.Select(x => x.Status));

        static FilterTreeItemViewModel MakeGroup<T>(string title, SortedSet<T> uniques) =>
            new()
            {
                Title = title,
                Children = uniques
                    .Select(v => (ITreeItem)new FilterTreeItemViewModel { Title = v.ToString() })
                    .ToList()
            };

        var data = new List<FilterTreeItemViewModel>
        {
            MakeGroup("Factories", factories),
            MakeGroup("Processes", processes),
            MakeGroup("Operations", operations),
            MakeGroup("Status", status)
        };

        return [.. data];
    }

    public async Task<List<IOperation>> GetOperationsTableData()
    {
        using var ctx = CreateContext;
        var data = new List<IOperation>();
        
        var ops =  await ctx.Operations
            .Where(x => x.OrderNo.Contains(relevant))
            .ToListAsync();

        var orderNums = ops.Select(x => x.OrderNo).ToList();
        var shopFloorRows = await ctx.ShopFloorData
            .Where(x => orderNums.Contains(x.OrderNo))
            .ToListAsync();
        
        foreach (Operation op in ops)
        {
            var _spf = shopFloorRows.FirstOrDefault(x =>
                 x.OrderNo == op.OrderNo &&
                 x.OperationNo == op.OperationNo);

            if (_spf is null)
            {
                System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Run Init again");
                data.Add(OperationProgressViewModel.Build(op, null));
                continue;
            }
            data.Add(OperationProgressViewModel.Build(op, _spf));
        }

        return data;
    }

    public async Task UpdateShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var sfd = await ctx.ShopFloorData.FirstOrDefaultAsync(x =>
            x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Operation);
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

        var tbd = await ctx.ShopFloorData.FirstOrDefaultAsync(x =>
            x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Operation);
        if(tbd is null) return;
        ctx.Remove(tbd);
        await ctx.SaveChangesAsync();
    }

    private async Task<List<Operation>> GetOperationsMissingShopFloor()
    {
        using var ctx = CreateContext;
        var data = new List<Operation>();
        var ops = await ctx.Operations.Where(x => x.OrderNo.Contains(relevant)).ToListAsync();

        foreach (Operation op in ops)
        {
            var exists = await ctx.ShopFloorData.AnyAsync(x =>
                x.OrderNo == op.OrderNo &&
                x.OperationNo == op.OperationNo &&
                x.PlantID == op.PlantID);

            if (!exists)
                data.Add(op);
        }
        return data;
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
        var tbc = await ctx.Operations.Where(x => x.OrderNo == op.WorkOrder).FirstOrDefaultAsync();
        if (tbc == null) throw new Exception("Could not create new shopfloor data from existing view model");
        var sfd = new ShopFloorData
        {
            OrderNo = tbc.OrderNo,
            OperationNo = tbc.OperationNo,
            PlantID = tbc.PlantID,
            OperationProgress = op.Progress,
            ActualOperationStartDate = DateTime.Now,
            LastDeclarationDate = DateTime.Now,
            TotalQuantityProduced = 0.0,
            ActualResource = string.Empty,
            ActualFamilyReel = null,
            ActualReel = null,
        };

        await ctx.ShopFloorData.AddAsync(sfd);
        await ctx.SaveChangesAsync();
    }
    /// <summary>
    ///  Gives a single row of ShopFloorData for a given operation
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    public async Task<IOperation?> GetShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var sfd = await ctx.ShopFloorData
            .Where(x => x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Operation)
            .FirstOrDefaultAsync();
        if (sfd is null) return null;
        var dbOp = await GetOperation(op);
        if (dbOp is null) return null;
        return OperationProgressViewModel.Build(dbOp, sfd);
    }


    /// <summary>
    /// returns a single Operation matching OrderNo and OperationNo match with the given IOperation
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    private async Task<Operation?> GetOperation(IOperation op)
    {
        using var ctx = CreateContext;
        var data = await ctx.Operations
            .Where(x => x.OrderNo == op.WorkOrder && x.OperationNo == (int)op.Operation)
            .FirstOrDefaultAsync();
        return data;
    }
    /// <summary>
    /// Returns 1 or more (up to 3 operations) rows of ShopFloorData for a given order
    /// </summary>
    /// <param name="orderNo"></param>
    /// <returns></returns>
    private async Task<List<ShopFloorData?>> GetShopFloor(string orderNo)
    {
        using var ctx = CreateContext;
        var p = await ctx.ShopFloorData.Where(x => x.OrderNo == orderNo).ToListAsync();
        if (p is null)
        {
            System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data");
        }
        return p;
    }
    public async void Init()
    {
        //var missing = await this.GetOperationsMissingShopFloor();
        //foreach (Operation op in missing)
        //    await this.CreateShopFloorData(op);
        // make a foreach for the Orders that are missing Operations
        System.Diagnostics.Debug.WriteLine("Synced Orders, Operations and ShopFloor data");
    }
}