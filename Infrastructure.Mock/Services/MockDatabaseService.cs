using Domain;
using Domain.Interfaces;

namespace Infrastructure.Mock.Services;

public class MockDatabaseService : IDataService
{
    public Task<List<ITreeItem>> GetSidebarData()
    {
        throw new NotImplementedException();
    }

    public Task<List<IOperation>> GetOperationsTableData()
    {
        throw new NotImplementedException();
    }

    public Task<List<IOperation>> GetOperationsMissingShopFloorData()
    {
        throw new NotImplementedException();
    }

    public Task CreateShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task<IOperation?> GetShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task UpdateShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public Task DeleteShopFloorData(IOperation op)
    {
        throw new NotImplementedException();
    }

    public void Init()
    {
        throw new NotImplementedException();
    }
}