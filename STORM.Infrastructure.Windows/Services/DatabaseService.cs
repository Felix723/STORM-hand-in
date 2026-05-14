using Domain;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Opcenter.Database;
using Opcenter.Database.Models;
using STORM.Infrastructure.Windows.Utils;

namespace STORM.Infrastructure.Windows.Services;

/// <summary>
/// A data access wrapper around the Opcenter MasterDb
/// Can only live as a singleton, and is used by a number of ViewModels[VM]
/// Converts raw Models to the desired VM following the @STORM.Domain/Interfaces
/// There are a few private methods that return data of type Opcenter.Database.Models
/// which are then used by the outer facing, public methods.
/// </summary>
public sealed class DatabaseService : IDataService
{
    /// <value>
    /// Connection to a test database, also used by other developers
    /// and therefor is limited to the relevant entries based on the 'relevant*' attributes below
    /// </value>>
    private static DbHelper DbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;");
    private static DatabaseService instance = new DatabaseService();
    private readonly string relevant = "19603-PID-404";
    private readonly string relevantPlantId = "KAL";
    
    /// <returns>
    /// A new database scoped to a single database interaction
    /// </returns>>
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
    
    /// <summary>
    /// Fetches all process names, derives the operations related to that process,
    /// hard-codes factories and statuses.
    /// TODO: fetch factory names and process names from the 'ActualResource column'
    /// </summary>
    /// <returns>A parent/child structure of ITreeItem compatible ViewModels,
    /// sorted based on Enum president in @STORM.Domain/EnumNameComparer.cs.
    /// </returns>
    public async Task<List<IFilterOption>> GetSidebarData()
    {
        using var ctx = CreateContext;

        List<IOperation> ops = []; 
        try
        {
            ops = await ctx.Operations
                .Where(x => x.OrderNo.Contains(relevant) && x.PlantID.Contains(relevantPlantId))
                .ToListAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"An error occurred while fetching sidebar data: {ex.Message}");
            throw;
        }

        SortedSet<string> factories = new() { "KAL", "ACU", "GLR" };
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

        return
        [
            VmFactoryBuilder.Build("Factories", factories),
            VmFactoryBuilder.Build("Processes", processes),
            VmFactoryBuilder.Build("Operations", operations),
            VmFactoryBuilder.Build("Status", status)
        ];
    }



    /// <summary>
    /// Uses the Operations table and the ShopFloorData table to build ViewModels
    /// for the @Infrastructure.STORM.Windows and STORM.Prototype data grids
    /// </summary>
    /// <returns>Returns STORM related active work orders, expecting 3 Operations (Setup/Running/Teardown) for each work order.
    /// </returns>
    public async Task<List<IOperation>> GetOperationsTableData()
    {
        using var ctx = CreateContext;
        List<IOperation> data = [];

        try
        {
            var ops = await ctx.Operations
                .Where(x => x.OrderNo.Contains(relevant) && x.PlantID.Contains(relevantPlantId))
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
                    System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Building with ShopFloor data as null");

                data.Add(VmFactoryBuilder.Build(op, _spf, this));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"An error occurred while fetching operations table data: {ex.Message}");
            throw;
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
            OperationProgress = op.Progress.Value,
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
    /// Finds the progress previous progress and updates it to that of the param "op".
    /// If null creates the ShopFloorData(ShopFloorData is usually not created alongside an Operation or an Order,
    /// creates that link on the first call of this method).
    /// NOTE: could be re-named to UpsertShopFloorData to reflect the duality of what it does.
    /// </summary>
    /// <param name="op">An IOperation that must contain the primary keys to find its corresponding ShopFloorData</param>
    public async Task UpdateShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var sfd = await ctx.ShopFloorData.FirstOrDefaultAsync(x =>
            x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Operation.OpCode);
        if (sfd is null)
        {
            await CreateShopFloorData(op);
            return;
        }
        sfd.OperationProgress = op.Progress;
        sfd.LastDeclarationDate = DateTime.Now;
        await ctx.SaveChangesAsync();
    }
    
    /// <summary>
    /// Deletes a ShopFloorData column entry if found from the param "op".
    /// </summary>
    /// <param name="op">An IOperation that must contain the primary keys to find its corresponding ShopFloorData.</param>
    public async Task DeleteShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;

        var tbd = await ctx.ShopFloorData.FirstOrDefaultAsync(x =>
            x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Operation.OpCode);
        if(tbd is null) return;
        ctx.Remove(tbd);
        await ctx.SaveChangesAsync();
    }

    /// <summary>
    ///  
    /// </summary>
    /// <param name="op">An IOpe</param>
    /// <returns>An IOperation compatible ViewModel</returns>
    public async Task<IOperation?> GetShopFloorData(IOperation op)
    {
        using var ctx = CreateContext;
        var sfd = await ctx.ShopFloorData
            .Where(x => x.OrderNo == op.WorkOrder &&
            x.OperationNo == (int)op.Operation.OpCode)
            .FirstOrDefaultAsync();
        if (sfd is null) return null;
        var dbOp = await GetOperation(op);
        if (dbOp is null) return null;
        return VmFactoryBuilder.Build(dbOp, sfd, this);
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
            .Where(x => x.OrderNo == op.WorkOrder && x.OperationNo == (int)op.Operation.OpCode)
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
}