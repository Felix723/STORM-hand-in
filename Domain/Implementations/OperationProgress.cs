using System.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using Domain.Interfaces;

namespace Domain.Implementations;

public partial class OperationProgress : ObservableObject, IOperation
{
    [ObservableProperty] public string _workOrder = "";
    public string Process { get; set; }
    public string Machine { get; set; }
    [ObservableProperty] public string _status = "";
    [ObservableProperty] public double _progress = 0.0;


    partial void OnProgressChanged(double oldV, double newV)
    {
        if (newV is > 0 and < 100)
        {
            Status = "Started";
        } else if (newV >= 100)
        {
            Status = "Finished";
        }
        else
        {
            Status = "Pending";
        }

    }

    public override string ToString()
    {
        return WorkOrder + Process + Machine + Status + Process;
    }
}