using Domain;
using Logic.ViewModels;
using Opcenter.Database.Models;

namespace Infrastructure.Windows.Utils;

public static class VmFactoryBuilder
{
    
    /// <summary>
    /// Factory method for the... if ShopFloorData is missing then
    /// </summary>
    /// <param name="op"></param>
    /// <param name="sf"></param>
    /// <returns></returns>
    /// TODO: Update to fit the new OperationProgressViewModel
    public static OperationProgressViewModel Build(Operation op, ShopFloorData? sf)
    {
        var process = op.OperationName.Split(op.OperationDescription).First().Trim();
        return new OperationProgressViewModel
        {
            WorkOrder = op.OrderNo.Trim(),
            Process = process,
            Machine = sf?.ActualResource ?? string.Empty,
            Operation = Enum.IsDefined(typeof(OperationCode), op.OperationNo)
                ? (OperationCode)op.OperationNo : OperationCode.None,
            Progress = sf?.OperationProgress ?? 0
        };
    }
}