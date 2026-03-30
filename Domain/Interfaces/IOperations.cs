namespace Domain.Interfaces;

public interface IOperations
{
    public string WorkOrder { get; set; }
    public string Process { get; set; }
    public string Machine { get; set; }
    public string Status { get; set; }
    public double Progress { get; set; }
}