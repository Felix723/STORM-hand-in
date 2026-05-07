namespace Domain.Interfaces;

public interface IOperation
{
    public string WorkOrder { get; }
    public string Process { get; }
    public string Machine { get; }
    public string Factory { get; }
    public OperationCode Operation { get; }
    public StatusCode Status { get; }
    public OperationMeasure Progress { get; }
}