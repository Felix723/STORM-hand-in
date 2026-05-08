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
    public OperationCode Operation { get; set; } = OperationCode.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    [NotifyPropertyChangedFor(nameof(MaxProgress))]
    [NotifyPropertyChangedFor(nameof(MaxProgressLabel))]
    [NotifyPropertyChangedFor(nameof(Progress))]
    private int _value;

    public Measure Measure => 
        Operation == OperationCode.Running
        && FactoryConfiguration.MeasureByFactory.TryGetValue(Factory, out var m)
        ? m
        : Measure.Percent;
    
    public OperationMeasure Progress => new(Value, Measure);

    // This should be set by the database
    private int? _maxProgress;
    /// <summary>
    /// The target value at which this operation is considered finished.
    /// Set by the data service when known per-operation (e.g. batch size in meters).
    /// Falls back to a measure-based default when not explicitly set.
    /// </summary>
    public int MaxProgress
    {
        get => _maxProgress ?? Measure.DefaultMaximum();
        set
        {
            if (SetProperty(ref _maxProgress, value))
                OnPropertyChanged(nameof(Status));
        }
    }

    
    // To use in the datagrid for visual indication. Status is not reported to the db.
    public StatusCode Status => Progress switch // progress is a OperationMeasure to pattern match
    {
        { Measure: _ } measure when measure.Value == MaxProgress    => StatusCode.Finished,
        { Measure: _, Value: > 0 }                                  => StatusCode.Started,
        _                                                           => StatusCode.Pending
    };

    // To use in the dashboard
    public string MaxProgressLabel => Measure switch
    {
        Measure.Percent => $"{Value}/{MaxProgress}%",
        Measure.Piece   => $"{Value}/{MaxProgress} pcs",
        Measure.Meter   => $"{Value}/{MaxProgress} m",
        _               => Value.ToString()
    };

    // To use for filtereing in mainviewmodel
    public override string ToString() => WorkOrder + Process + Factory + Operation + Status + Value;
}
