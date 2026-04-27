namespace Domain.Interfaces;

public interface IDataService
{
    Task<List<ITreeItem>> GetSidebarData();
    Task<List<IOperation>> GetOperationsTableData();
    Task<List<IOperation>> GetOperationsMissingShopFloorData();

    Task CreateShopFloorData(IOperation op);
    Task<IOperation?> GetShopFloorData(IOperation op); // not really sure about this one
    Task UpdateShopFloorData(IOperation op);
    Task DeleteShopFloorData(IOperation op);

    void Init();
}