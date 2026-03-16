using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Csharp.Implementations;
using Csharp.Interfaces;
using Csharp.Services;

namespace Csharp.ViewModels;

public class AppTableViewModel : ViewModelBase
{
    public ObservableCollection<WorkOrderMachine> Processes { get; set; }
    
    public AppTableViewModel()
    {
        // In line mocking without service
        Processes = new ObservableCollection<WorkOrderMachine>
        {
            new WorkOrderMachine { WorkOrder = "1001", Process = "Setup", Machine = "Carcass", Status = "Started", Progress = 20 },
            new WorkOrderMachine { WorkOrder = "1001", Process = "Production", Machine = "Carcass", Status = "Pending", Progress = 0 },
            new WorkOrderMachine { WorkOrder = "1001", Process = "Teardown", Machine = "Carcass", Status = "Pending", Progress = 0 },
            new WorkOrderMachine { WorkOrder = "1002", Process = "Setup", Machine = "Tensil", Status = "Started", Progress = 50 },
            new WorkOrderMachine { WorkOrder = "1002", Process = "Production", Machine = "Tensil", Status = "Pending", Progress = 0 },
            new WorkOrderMachine { WorkOrder = "1002", Process = "Teardown", Machine = "Tensil", Status = "Pending", Progress = 0 }
        };
        
    }
    
}