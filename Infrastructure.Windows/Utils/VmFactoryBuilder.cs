using Domain;
using Domain.Interfaces;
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
    public static OperationProgressViewModel Build(Operation op, ShopFloorData? sf, IDataService service)
    {
        var process = op.OperationName.Split(op.OperationDescription).First().Trim();
        return new OperationProgressViewModel(service)
        {
            WorkOrder = op.OrderNo.Trim(),
            Process = process,
            Machine = sf?.ActualResource ?? string.Empty,
            Operation = {OpCode = Enum.IsDefined(typeof(OperationCode), op.OperationNo) 
                ? (OperationCode)op.OperationNo : OperationCode.None},
            Value = sf?.OperationProgress ?? 0,
            Measure = op == OperationCode.Running
                      && FactoryConfiguration.MeasureByFactory.TryGetValue("KAL", out var m)
                ? m : Measure.Percent,
        };
    }
}