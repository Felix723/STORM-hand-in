namespace Domain.Interfaces;

public interface IOperation
{
    public string WorkOrder { get; }    
    public OperationCode Operation { get; }
    public ProcessCode Process { get; }
    public StatusCode Status { get; }
    public int Progress { get; }
}