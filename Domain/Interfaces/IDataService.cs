namespace Domain.Interfaces;

public interface IDataService
{
   Task<List<ITreeItem>> GetSidebarItems();
   
   Task<List<IOperation>> GetOperationsTableData();
   Task UpdateOperation(IOperation op);
   Task UpdateShopFloorData(IOperation op);
    // Task<void> PostWorkOrderMachineProgress();
   public void Init();
}