using Domain;
using Domain.Interfaces;
using Logic.ViewModels;
using Opcenter.Database.Models;

namespace STORM.Infrastructure.Windows.Utils;

public static class VmFactoryBuilder
{
    /// <summary>Maps Opcenter <see cref="Operation"/> + optional <see cref="ShopFloorData"/> to an <see cref="OperationProgressViewModel"/>.</summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><c>Process</c> is parsed from <c>OperationName</c> — not all factories follow this convention. TODO: switch to ActualResource table.</item>
    /// <item><c>OpCode</c> falls back to <see cref="OperationCode.None"/> when <c>OperationNo</c> is not a defined enum value.</item>
    /// <item><c>Value</c> defaults to 0 when <c>sf</c> is null; the first update will create the ShopFloorData row.</item>
    /// <item><c>Measure</c> is <see cref="Measure.Percent"/> except for Running ops on KAL factory, which use <see cref="FactoryConfiguration.MeasureByFactory"/>.</item>
    /// </list>
    /// </remarks>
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
                ? m : Measure.Percent, //TODO: If the more cases arise where the measure is different, move away from this ternary operator
        };
    }
    
    /// <summary>
    /// Build a single branch of a FilterTreeViewModel from only the title of a parent node and its children
    /// </summary>
    /// <param name="parentTitle"></param>
    /// <param name="childrenTitles"></param>
    /// <returns>A single</returns>
    public static FilterFilterOptionViewModel Build(string parentTitle, IEnumerable<string> childrenTitles)
    {
        return new FilterFilterOptionViewModel()
        {

            Title = parentTitle,
            Children = childrenTitles
                .Select(v => (IFilterOption)new FilterFilterOptionViewModel { Title = v })
                .ToList()
        };
    }
}