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
    [NotifyPropertyChangedFor(nameof(MaxProgress))]
    [NotifyPropertyChangedFor(nameof(MaxProgressLabel))]
    private OperationMeasure _progress = new(0, Measure.Piece);

    public StatusCode Status { get; set; } = StatusCode.None;
    private int? _maxProgress;
    /// <summary>
    /// The target value at which this operation is considered finished.
    /// Set by the data service when the value is known per-operation (e.g. batch size in meters).
    /// Falls back to a measure-based default when not explicitly set.
    /// </summary>
    public int MaxProgress
    {
        get => _maxProgress ?? MeasureDefault;
        set
        {
            if (SetProperty(ref _maxProgress, value))
                OnPropertyChanged(nameof(Status));
        }
    }

    private int MeasureDefault => Progress.Measure switch
    {
        Measure.Percent => 100,
        Measure.Piece   => 10,
        Measure.Meter   => 5000,
        _               => 100
    };

    public string MaxProgressLabel => Progress.Measure switch
    {
        Measure.Percent => $"{Progress.Value}/{MaxProgress}%",
        Measure.Piece   => $"{Progress.Value}/{MaxProgress} pcs",
        Measure.Meter   => $"{Progress.Value}/{MaxProgress} m",
        _               => Progress.Value.ToString()
    };



    public override string ToString() => WorkOrder + Process + Factory + Operation + Status + Progress;

    private Dictionary<string, Measure> FactoryMeasure = new() //move to a utils folder or Core.Domain
    {
        { "KAL", Measure.Meter },
        { "GLR", Measure.Piece },
    };
    
    partial void OnProgressChanged(OperationMeasure value) // Wrong usage here. the goal is to update the Measure based on Factory, this does that but will fire on every update of progress. 
    {
        if (Operation == OperationCode.Running && FactoryMeasure.TryGetValue(Factory, out var m))
        {
            Progress = Progress with { Measure = m };
        }
        Status = Progress switch // progress is a OperationMeasure to pattern match
        {
                { Measure: _ } measure when measure.Value == MeasureDefault => StatusCode.Finished,
                { Measure: _, Value: > 0 }                                  => StatusCode.Started,
                _                                                           => StatusCode.Pending
        };
    }
}
