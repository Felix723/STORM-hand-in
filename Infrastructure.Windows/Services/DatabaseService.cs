using Domain.Implementations;
using Domain.Interfaces;
using Opcenter.Database;
using Opcenter.Database.Models;

namespace Infrastructure.Windows.Services;

public sealed class DatabaseService : IDataService
{
    private static DbHelper DbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;");
    private static DatabaseService instance = new DatabaseService();
    
    public readonly string relevant = "19603-PID-404";
    public MasterDbContext Context = DbHelper.CreateMasterDbContext();


    private DatabaseService() { }
    public static DatabaseService Instance
    {
        get
        {
            instance ??= new DatabaseService();
            return instance;
        }
    }

    public async Task<List<FilterItemDto>> GetSidebarData()
    {
        var tb = await this.GetOperationsTableData();
        HashSet<string> workOrders = new(tb.Select(x => x.WorkOrder));
        HashSet<string> machines = new(tb.Select(x => x.Machine));
        HashSet<string> process = new();
        process.Add(nameof(OperationCode.Setup));
        process.Add(nameof(OperationCode.Running));
        process.Add(nameof(OperationCode.Teardown));
        HashSet<string> status = new(tb.Select(x => x.Status));

        static FilterItemDto MakeGroup(string title, HashSet<string> uniques) =>
            new()
            {
                Title = title,
                Children = uniques
                    .Order()
                    .Select(v => (ITreeItem)new FilterItemDto { Title = v })
                    .ToList()
            };

        var data = new List<FilterItemDto>
        {
            MakeGroup("Work Orders", workOrders),
            MakeGroup("Machines", machines),
            MakeGroup("Processes", process),
            MakeGroup("Status", status)
        };

        return await Task.FromResult(data);
    }

    public Task<List<OperationDto>> GetOperationsTableData()
    {
        var data = new List<OperationDto>();
        
        var ops = Context.Operations.ToList().Where(x => x.OrderNo.Contains(relevant));
        
        foreach (Operation op in ops)
        {
            var shopFloor = Context.ShopFloorData
                .Where(x => x.OrderNo == op.OrderNo && x.OperationNo == op.OperationNo)
                .FirstOrDefault();

            if (shopFloor is null)
            {
                System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Run Init again");
                continue;
            }
            data.Add(Build(op, shopFloor));
        }

        return Task.FromResult(data);
    }

    private static OperationDto Build(Operation op, ShopFloorData sf)
    {
        var machine = op.OperationName.Split(op.OperationDescription).First();
        return new OperationDto
        {
            WorkOrder = op.OrderNo.Trim(),
            Machine   = machine.Trim(),
            Process   = Enum.IsDefined(typeof(OperationCode), op.OperationNo)
                        ? (OperationCode)op.OperationNo : OperationCode.None,
            Progress  = sf.OperationProgress
        };
    }

    public Task<ShopFloorData> GetShopFloorDataByOrder(string orderNo)
    {
        var p = Context.ShopFloorData.Where(x => x.OrderNo == orderNo).FirstOrDefault();
        if (p is null)
        {
            System.Diagnostics.Debug.WriteLine("There is no corresponding ShopFloor data. Run Init again");
            Init();
        }
        return Task.FromResult<ShopFloorData>(p);
    }

    private async Task<ShopFloorData> CreateShopFloor(Operation operation)
    {
        var alreadyTracked = Context.ChangeTracker.Entries<ShopFloorData>()
            .FirstOrDefault(e =>
                e.Entity.OrderNo == operation.OrderNo &&
                e.Entity.OperationNo == operation.OperationNo &&
                e.Entity.PlantID == operation.PlantID);

        if (alreadyTracked != null) return alreadyTracked.Entity;

        var sfd = new ShopFloorData
        {
            OrderNo                  = operation.OrderNo,
            OperationNo              = operation.OperationNo,
            PlantID                  = operation.PlantID,
            OperationProgress        = 1,
            ActualOperationStartDate = new DateTime(1753, 1, 1),
            LastDeclarationDate      = new DateTime(1753, 1, 1),
            TotalQuantityProduced    = 0.0,
            ActualResource           = string.Empty,
            ActualFamilyReel         = null,
            ActualReel               = null,
        };
        try
        {
            Context.ShopFloorData.Add(sfd);
        }
        catch (Exception er)
        {
            System.Diagnostics.Debug.WriteLine("Hey!" + er);
        }

        var rows = -1;
        try
        {
            rows = await Context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            System.Diagnostics.Debug.WriteLine("Hey!!" + e);
        }

        if (rows == 0)
            throw new Exception($"Could not create ShopFloorData for order {operation.OrderNo}");

        return sfd;
    }

    public async Task UpdateShopFloorData(OperationDto op)
    {
        if (op.Process == OperationCode.Running)
        {
            throw new Exception("STORM does not concern itself with running progress, only Setup and Teardown");
        }

        var alreadyTracked = Context.ChangeTracker.Entries<ShopFloorData>()
            .FirstOrDefault(e =>
                e.Entity.OrderNo == op.WorkOrder &&
                e.Entity.OperationNo == (int)op.Process);

        if (alreadyTracked != null)
        {
            try
            {
                alreadyTracked.Entity.OperationProgress = op.Progress;
                System.Diagnostics.Debug.WriteLine("We was tracking");
                await Context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine($"We was tracking but errored ${e}");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("We NO tracking");
        }
    }

    public async Task DeleteShopFloorData(OperationDto op)
    {
        var alreadyTracked = Context.ChangeTracker.Entries<ShopFloorData>()
            .FirstOrDefault(e => e.Entity.OrderNo == op.WorkOrder);

        if (alreadyTracked != null)
        {
            try
            {
                alreadyTracked.Entity.OperationProgress = op.Progress;
                System.Diagnostics.Debug.WriteLine("We was tracking");
                await Context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine($"We was tracking but errored ${e}");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("We NO tracking");
        }
    }

    private Task<List<Operation>> GetOperationsMissingShopFloor()
    {
        var data = new List<Operation>();
        var ops = Context.Operations.ToList().Where(x => x.OrderNo.Contains(relevant));

        foreach (Operation op in ops)
        {
            var exists = Context.ShopFloorData.Any(x =>
                x.OrderNo == op.OrderNo &&
                x.OperationNo == op.OperationNo &&
                x.PlantID == op.PlantID);

            if (!exists)
                data.Add(op);
        }
        return Task.FromResult(data);
    }

    public async Task<List<OperationDto>> GetOperationsMissingShopFloorData()
    {
        var missing = await this.GetOperationsMissingShopFloor();
        return missing
            .Select(op => Build(op, new ShopFloorData
            {
                OrderNo   = op.OrderNo,
                OperationNo = op.OperationNo,
                OperationProgress = 0
            }))
            .ToList();
    }

    public async void Init()
    {
        var missing = await this.GetOperationsMissingShopFloor();
        foreach (Operation op in missing)
            await this.CreateShopFloor(op);

        System.Diagnostics.Debug.WriteLine("Synced Orders, Operations and ShopFloor data");
    }

    public Task CreateShopFloorData(OperationDto op) => throw new NotImplementedException();
    public Task GetShopFloorData(OperationDto op)    => throw new NotImplementedException();
}