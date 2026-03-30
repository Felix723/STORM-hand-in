namespace Domain.Interfaces;

public interface IDataService
{
   Task<List<ITreeItem>> GetSidebarItems();
   Task<List<IOperations>> GetOperationsTableData();
   // Task<void> PostWorkOrderMachineProgress();
}