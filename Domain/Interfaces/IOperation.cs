namespace Domain.Interfaces;

public interface IOperation
{
    public string WorkOrder { get; }    
    public OperationCode Process { get; }
    public string Machine { get; }
    public string Status { get; }
    public int Progress { get; }
}