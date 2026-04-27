using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using Domain.Implementations;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationProgressViewModel : ObservableObject
{
    private readonly OperationDto _source;

    public OperationProgressViewModel(OperationDto source)
    {
        _source = source;
        _progress = source.Progress;
    }

    public string WorkOrder => _source.WorkOrder;
    public OperationCode Process => _source.Process;
    public string Machine => _source.Machine;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    private int _progress;

    public string Status => Progress switch
    {
        > 0 and < 100 => "Started",
        >= 100        => "Finished",
        _             => "Pending"
    };

    /// <summary>Returns an updated DTO with the current Progress for persistence.</summary>
    public OperationDto ToDto() => _source with { Progress = Progress };

    public override string ToString() => WorkOrder + Process + Machine + Status + Progress;
}
