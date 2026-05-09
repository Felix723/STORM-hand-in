namespace Domain.Interfaces;

public interface IOperation // changing anything will require multiple refactors
{
    public string WorkOrder { get; }
    public string Process { get; }
    public string Machine { get; }
    public string Factory { get; }
    public OperationTask Operation { get; }
    public StatusCode Status { get; }
    public OperationMeasure Progress { get; }
}