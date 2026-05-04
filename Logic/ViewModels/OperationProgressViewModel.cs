using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using Opcenter.Database.Models;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationProgressViewModel : ObservableObject, IOperation
{

    public string WorkOrder { get; set; } = string.Empty;
    public OperationCode Operation { get; set; } = OperationCode.None;
    public ProcessCode Process { get; set; } = ProcessCode.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    private int _progress;

    public StatusCode Status => Progress switch
    {
        > 0 and < 100 => StatusCode.Started,
        >= 100        => StatusCode.Finished,
        _             => StatusCode.Pending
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
            Process = Enum.TryParse<ProcessCode>(sp.Trim(), out var parsed) ? parsed : ProcessCode.None,
            Operation = Enum.TryParse<OperationCode>(op.OperationNo.ToString(), out var parsed2) ? parsed2 : OperationCode.None,
            Progress = sf?.OperationProgress ?? 0
        };
        return build;
    }


    public override string ToString() => WorkOrder + Operation + Process + Status + Progress;
}
