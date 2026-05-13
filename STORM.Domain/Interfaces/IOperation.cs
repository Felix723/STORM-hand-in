namespace Domain.Interfaces;

/// <summary>Represents a single phase (Setup, Running, or Teardown) of a work order on the shopfloor.</summary>
/// <remarks>
/// This interface defines a read-only contract and only guarantees that you can read from it, how the data is
/// mutated is up to the implementation(ViewModels).
/// </remarks>
public interface IOperation
{
    /// <summary>Identifier of the work order this operation belongs to.</summary>
    public string WorkOrder { get; }
    /// <summary>Presentable name of the process being performed.</summary>
    public string Process { get; }
    /// <summary>The machine assigned to execute this operation.</summary>
    public string Machine { get; }
    /// <summary>The factory where this operation takes place.</summary>
    public string Factory { get; }
    /// <summary> The phase of the work order: Setup, Running, or Teardown and the list of sub-tasks for that phase</summary>
    public OperationTask Operation { get; }
    /// <summary>The current status based on the reported progress from the supervisor.</summary>
    public StatusCode Status { get; }
    /// <summary>A two part record holding the reported progress value and the corresponding measure derived from the Factory and Process</summary>
    public OperationMeasure Progress { get; }
}