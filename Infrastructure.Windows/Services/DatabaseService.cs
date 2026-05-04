using Domain;
using Domain.Interfaces;
using Logic.ViewModels;
using Infrastructure.Windows.Utils;
using Microsoft.EntityFrameworkCore;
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
        using var ctx = CreateContext;

        var ops = await ctx.Operations
            .Where(x => x.OrderNo.Contains(relevant))
            .ToListAsync();
        
        SortedSet<string> factories = new() { "KAL", "ACU", "THI" };
        SortedSet<string> status = new (new EnumNameComparer<StatusCode>()) { "Pending", "Started", "Finished" };

        // Raw process names from DB, sorted by ProcessCode enum order where known, else alphabetically
        var rawProcesses = ops
            .Select(x => x.OperationName.Split(x.OperationDescription).First().Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x)); // TODO: GET THIS FROM THE ACTURALRESOURCE COLUMN!!!
        SortedSet<string> processes = new(rawProcesses, new EnumNameComparer<ProcessCode>());

        // Operations sorted by OperationNo integer value and casted to a known OperationCode or the default code
        var operations = ops
            .Select(x => x.OperationNo)
            .Distinct()
            .OrderBy(x => x)
            .Select(n => Enum.IsDefined(typeof(OperationCode), n) ? ((OperationCode)n).ToString() : n.ToString())
            .ToList();

        static FilterTreeItemViewModel MakeGroup(string title, IEnumerable<string> values) =>
            new()
            {
                Title = title,
                Children = values
                    .Select(v => (ITreeItem)new FilterTreeItemViewModel { Title = v })
                    .ToList()
            };

        return
        [
            MakeGroup("Factories", factories),
            MakeGroup("Processes", processes),
            MakeGroup("Operations", operations),
            MakeGroup("Status", status)
        ];
    }

    /// Sorts process name strings by their ProcessCode enum value when recognized,
    /// falling back to alphabetical order for unknown names.
    private sealed class EnumNameComparer<T> : IComparer<string> where T : struct, Enum
    {
        public int Compare(string? x, string? y)
        {
            int Rank(string? s){
                if (s is null) return int.MaxValue;
                foreach(var code in Enum.GetValues<T>())
                {
                    var value = Convert.ToInt32(code);
                    if (value == 0) continue;
                    if (s.Contains(code.ToString(), StringComparison.OrdinalIgnoreCase))
                        return value;
                }
                //else
                return int.MaxValue;
            }
            int rx = Rank(x), ry = Rank(y);
            return rx != ry ? rx.CompareTo(ry) : StringComparer.Ordinal.Compare(x, y);// in case of a maxvalue tie sort alphabetically
        }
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
                System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Run Init again");

            data.Add(VmFactoryBuilder.Build(op, _spf));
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
            data.Add(VmFactoryBuilder.Build(op, null));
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
        return VmFactoryBuilder.Build(dbOp, sfd);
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