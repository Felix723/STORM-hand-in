using Domain;
using Domain.Interfaces;
using Logic.ViewModels;
using Opcenter.Database.Models;

namespace Infrastructure.Windows.Utils;

public static class VmFactoryBuilder
{
    /// <summary>
    /// Factory method for the OperationsProgressViewModel.
    /// Given the Models from Opcenter.Database convert that to the ViewModel with these considerations:
    /// 1. OrderNo is displayed as WorkOrder
    /// 2. Process is taken from the OperationDescription, which not all Factories might follow TODO: change to ActualResource table
    /// 3. Machine is stored but not used on the view
    /// 4. Operation is recieved as a code 10, 20, 30 etc.
    ///     and if the code is Defined in @STORM.Domain/OperationCode.cs sort based on that and use the EnumName else display the code
    /// 5. Value and Measure go hand in hand, together they form the outward facing OperationMeasureProgress.
    ///     If ShopFloorData is null, init the ViewModel progress to 0 and populate ShopFloorData on first update
    ///     Measure is by default Percent(%) used for Setup and Teardown operations, special cases can be set here in the Factory
    /// </summary>
    /// <param name="op"></param>
    /// <param name="sf"></param>
    /// <param name="service"></param>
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