using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationProgressViewModel : ObservableObject, IOperation
{
    private readonly IDataService _service;
    public OperationProgressViewModel(IDataService service) 
    {
        _service = service;
    }
    
    public string WorkOrder { get; set; } = string.Empty;
    public string Process { get; set; } = string.Empty;
    public string Machine { get; init; } = string.Empty;
    public string Factory { get; init; } = string.Empty;

    public OperationTask Operation { get; set; } = new OperationTask()
    {
        OpCode = OperationCode.None, OperationsTodos =
            new(Enumerable.Range(0, 6).Select(_ => new OperationTodoViewModel()))
    };
    public OperationMeasure Progress => new(Value, Measure);
    
    [ObservableProperty]
    private Measure _measure;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    [NotifyPropertyChangedFor(nameof(MaxProgress))]
    [NotifyPropertyChangedFor(nameof(MaxProgressLabel))]
    [NotifyPropertyChangedFor(nameof(Progress))]
    private int _value = -1;



    /// TODO: This should be set by the database
    public int MaxProgress => Measure.DefaultMaximum();
    public int ProgressIncrement => Math.Max(1, MaxProgress / 10);
    
    // NOTE: Status is not reported to the db.
    public StatusCode Status => Progress switch // progress is an OperationMeasure to pattern match
    {
        { Measure: _ } measure when measure.Value == MaxProgress    => StatusCode.Finished,
        { Measure: _, Value: > 0 }                                  => StatusCode.Started,
        _                                                           => StatusCode.Pending
    };

    public string MaxProgressLabel => Measure switch
    {
        Measure.Percent => $"{Value}/{MaxProgress}%",
        Measure.Piece   => $"{Value}/{MaxProgress} pcs",
        Measure.Meter   => $"{Value}/{MaxProgress} m",
        _               => Value.ToString()
    };
    public string ProgressLabel => Measure switch
    {
        Measure.Percent => $"{Value}%",
        Measure.Piece   => $"{Value}pcs",
        Measure.Meter   => $"{Value}m",
        _               => Value.ToString()
    };
    
    // To use for filtereing in mainviewmodel
    public override string ToString() => WorkOrder + Process + Factory + Operation.OpCode + Status + Value;


    partial void OnValueChanged(int oldValue, int newValue)
    {
        if (oldValue == -1)
        {
            return;
        }
        _service.UpdateShopFloorData(this);
        
    }

    /// <summary>
    /// Each completed to do fills the remaining amount of progress left
    /// </summary>
    [RelayCommand]
    private void UpdateProgressClick()
    {
        double createdTodos = Operation.OperationsTodos.Count(x => x.Todo.Length > 0);
        int todosFilled = Operation.OperationsTodos.Count(x => x.Marked);
        
        if (createdTodos < todosFilled) createdTodos = todosFilled;
        if (createdTodos*todosFilled == 0) return;

        double _progress = todosFilled / createdTodos; // percentage of completed tasks
        var remaining = MaxProgress - Value;
        var completedOfRemaining = _progress * remaining;
        Value = (int)completedOfRemaining + Value;
    }
}
