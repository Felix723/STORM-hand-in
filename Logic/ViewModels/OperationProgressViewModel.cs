using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationProgressViewModel : ObservableObject, IOperation
{
    public string WorkOrder { get; set; } = string.Empty;
    public string Process { get; set; } = string.Empty;
    public string Machine { get; set; } = string.Empty;
    public OperationCode Operation { get; set; } = OperationCode.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    private int _progress;

    public StatusCode Status => Progress switch
    {
        > 0 and < 100 => StatusCode.Started,
        >= 100        => StatusCode.Finished,
        _             => StatusCode.Pending
    };

    public override string ToString() => WorkOrder + Process + Machine + Operation + Status + Progress;
}
