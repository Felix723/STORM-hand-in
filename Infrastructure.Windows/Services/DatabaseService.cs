using Domain.Interfaces;
using Opcenter.Database;

namespace Infrastructure.Windows.Services;

public class DatabaseService : IDataService
{
    public static DbHelper DbHelper { get; private set; }
    public MasterDbContext Context { get; private set; }
    
    DatabaseService(string connectioString)
    {
        DbHelper = new DbHelper(connectioString);
        Context = DbHelper.CreateMasterDbContext();
            
        
    }
    
    public Task<List<ITreeItem>> GetSidebarItems()
    {
        throw new NotImplementedException();
    }

    public Task<List<WorkOrderMachine>> GetWorkOrderMachines()
    {
        throw new NotImplementedException();
    }
}