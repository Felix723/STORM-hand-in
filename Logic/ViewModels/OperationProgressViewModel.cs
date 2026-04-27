using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using Opcenter.Database.Models;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationProgressViewModel : ObservableObject, IOperation
{

    public string WorkOrder { get; set; } = string.Empty;
    public OperationCode Process { get; set; } = OperationCode.None;
    public string Machine { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    private int _progress;

    public string Status => Progress switch
    {
        > 0 and < 100 => "Started",
        >= 100        => "Finished",
        _             => "Pending"
    };
    /// <summary>
    /// Factory method for the... if ShopFloorData is missing then 
    /// </summary>
    /// <param name="op"></param>
    /// <param name="sf"></param>
    /// <returns></returns>
    public static OperationProgressViewModel Build(Operation op, ShopFloorData? sf)
    {
        var sp = op.OperationName.Split(op.OperationDescription).First();
        OperationProgressViewModel build = new OperationProgressViewModel
        {
            WorkOrder = op.OrderNo.Trim(),
            Machine = sp.Trim(),
            Process = Enum.IsDefined(typeof(OperationCode), op.OperationNo)
            ? (OperationCode)op.OperationNo : OperationCode.None,
            Progress = sf?.OperationProgress ?? 0
        };
        return build;
    }


    public override string ToString() => WorkOrder + Process + Machine + Status + Progress;
}
