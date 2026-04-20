using System.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using Domain.Interfaces;
using Opcenter.Database.Models;

namespace Domain.Implementations;

public partial class OperationProgress : ObservableObject, IOperation
{
    [ObservableProperty] public string _workOrder = "";
    public OperationCode Process { get; set; } = OperationCode.None;
    public string Machine { get; set; }
    [ObservableProperty] public string _status = "Pending";
    [ObservableProperty] public int _progress = -1;


    partial void OnProgressChanged(int oldV, int newV)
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


    public static OperationProgress BuildOperationProgress(string orderNo, string operationName, string? operationDescription, string progress)
    {
        // orderNo same
        // split operationName until it finds the operationDescription
        var sp = operationName.Split(operationDescription).First();

        OperationProgress build = new OperationProgress
        {
            WorkOrder = orderNo,
            Machine = sp,
            Process = OperationCode.None,
            Progress = 10
        };
        return build;
    }

    public static OperationProgress Build(Operation op, ShopFloorData? sf)
    { 
        var sp = op.OperationName.Split(op.OperationDescription).First();
        OperationProgress build = new OperationProgress
        {
            WorkOrder = op.OrderNo.Trim(),
            Machine = sp.Trim(),
            Process = Enum.IsDefined(typeof(OperationCode), op.OperationNo)
            ? (OperationCode)op.OperationNo : OperationCode.None,
            Progress = sf?.OperationProgress ?? 67
        };
        return build;
    }
    // Factory method to build based on what is given. 
}