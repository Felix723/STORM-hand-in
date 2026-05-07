using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationProgressViewModel : ObservableObject, IOperation
{
    public string WorkOrder { get; set; } = string.Empty;
    public string Process { get; set; } = string.Empty;
    public string Machine { get; init; } = string.Empty;
    public string Factory { get; init; } = string.Empty;
    public OperationCode Operation { get; set; }= OperationCode.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    private OperationMeasure _progress = new(0, Measure.Piece);


    public StatusCode Status => Progress switch
    {
        { Measure: Measure.Percent, Value: >= 100 } => StatusCode.Finished,
        { Measure: Measure.Piece,   Value: >= 10 }  => StatusCode.Finished,
        { Measure: Measure.Meter,  Value: >= 5000 } => StatusCode.Finished,
        { Value: > 0 }                              => StatusCode.Started,
        _                                           => StatusCode.Pending
    };

    public override string ToString() => WorkOrder + Process + Factory + Operation + Status + Progress;

    private Dictionary<string, Measure> FactoryMeasure = new() //move to a utils folder or Core.Domain
    {
        { "KAL", Measure.Meter },
        { "ACU", Measure.Piece },
    };
    
    partial void OnProgressChanged(OperationMeasure value) // Wrong usage here. the goal is to update the Measure based on Factory, this does that but will fire on every update of progress. 
    {
        if (Operation == OperationCode.Running && FactoryMeasure.TryGetValue(Factory, out var m))
        {
            Progress = Progress with { Measure = m };
        }
    }
}
