namespace Domain.Interfaces;

public interface IDataService
{
    /// <summary>Returns all active work orders, expecting 3 rows(Setup/Running/Teardown) for each work order.
    /// If a work order is missing </summary>
    Task<List<IOperation>> GetOperationsTableData();

    /// <summary>Returns the hierarchical tree items (factories, processes, operations, status') used to populate the sidebar.</summary>
    Task<List<IFilterOption>> GetSidebarData();

    /// <summary>Inserts a new ShopFloorData record for the given operation.</summary>
    Task CreateShopFloorData(IOperation op);

    /// <summary>Returns the matching ShopFloorData record for the given operation, or null if none exists.</summary>
    Task<IOperation?> GetShopFloorData(IOperation op);

    /// <summary>Persists progress and status changes for the given operation back to ShopFloorData.</summary>
    Task UpdateShopFloorData(IOperation op);

    /// <summary>Removes the ShopFloorData record associated with the given operation.</summary>
    Task DeleteShopFloorData(IOperation op);
}