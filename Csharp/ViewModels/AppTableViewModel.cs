using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Csharp.Implementations;
using Csharp.Interfaces;
using Csharp.Services;

namespace Csharp.ViewModels;

public partial class AppTableViewModel : ViewModelBase, IRecipient<NavigationMessage>
{

    private readonly List<WorkOrderMachine> _allProcesses;
    
    [ObservableProperty] private string? _navTitle = "Update progress to a work order";
    
    public ObservableCollection<WorkOrderMachine> FilteredProcesses { get; } = new();
    
    public AppTableViewModel()
    {
        WeakReferenceMessenger.Default.Register(this);
        // In line mocking without service
        _allProcesses = new List<WorkOrderMachine>
        {
            new WorkOrderMachine { WorkOrder = "1001", Process = "Setup", Machine = "Carcass", Status = "Started", Progress = 20 },
            new WorkOrderMachine { WorkOrder = "1001", Process = "Production", Machine = "Carcass", Status = "Pending", Progress = 0 },
            new WorkOrderMachine { WorkOrder = "1001", Process = "Teardown", Machine = "Carcass", Status = "Pending", Progress = 0 },
            new WorkOrderMachine { WorkOrder = "1002", Process = "Setup", Machine = "Tensil", Status = "Started", Progress = 60 },
            new WorkOrderMachine { WorkOrder = "1002", Process = "Production", Machine = "Tensil", Status = "Pending", Progress = 0 },
            new WorkOrderMachine { WorkOrder = "1002", Process = "Teardown", Machine = "Tensil", Status = "Pending", Progress = 0 }
        };
        foreach (var workOrderMachine in _allProcesses)
        {
           FilteredProcesses.Add(workOrderMachine);
        }
        Console.WriteLine("Constructed table");
        
    }

    public void Receive(NavigationMessage message)
    {
        var selectedItem  = message.Value;
        NavTitle = selectedItem.Title;
        
        FilteredProcesses.Clear();
        foreach (var workOrderMachine in _allProcesses.Where( p => p.WorkOrder == NavTitle || p.Machine == NavTitle) ) 
                      FilteredProcesses.Add(workOrderMachine);
    }
}