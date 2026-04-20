namespace Domain.Interfaces;

public interface IDataService
{
   Task<List<ITreeItem>> GetSidebarData();
   Task<List<IOperation>> GetOperationsTableData();
   Task<List<IOperation>> GetOperationsMissingShopFloorData();



    Task CreateShopFloorData(IOperation op);
    Task GetShopFloorData(IOperation op);
    Task UpdateShopFloorData(IOperation op);
    Task DeleteShopFloorData(IOperation op);

    // Task<void> PostWorkOrderMachineProgress();
   public void Init();
}