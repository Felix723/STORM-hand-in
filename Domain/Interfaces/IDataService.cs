using Domain.Implementations;

namespace Domain.Interfaces;

public interface IDataService
{
    Task<List<FilterItemDto>> GetSidebarData();
    Task<List<OperationDto>> GetOperationsTableData();
    Task<List<OperationDto>> GetOperationsMissingShopFloorData();

    Task CreateShopFloorData(OperationDto op);
    Task GetShopFloorData(OperationDto op);
    Task UpdateShopFloorData(OperationDto op);
    Task DeleteShopFloorData(OperationDto op);

    void Init();
}