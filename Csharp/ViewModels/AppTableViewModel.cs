using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Csharp.Implementations;
using Csharp.Services;

namespace Csharp.ViewModels;

public partial class AppTableViewModel : ViewModelReceiver, IRecipient<NavigationMessage>
{
    private readonly List<WorkOrderMachine> _allProcesses;
    
    [ObservableProperty]
    private string? _navTitle = "Home";
    
    
    public ObservableCollection<WorkOrderMachine> FilteredProcesses { get; } = new();
    
    // private readonly IMessenger _messenger;
    
    public AppTableViewModel()
    {
        WeakReferenceMessenger.Default.Register(this);

        // _messenger = messenger;
        // IsActive = true;  

        // In line mocking without service
        //_allProcesses = new List<WorkOrderMachine>
        //{
        //    new WorkOrderMachine { WorkOrder = "1001", Process = "Setup", Machine = "Carcass", Status = "Started", Progress = 20 },
        //    new WorkOrderMachine { WorkOrder = "1001", Process = "Production", Machine = "Carcass", Status = "Pending", Progress = 0 },
        //    new WorkOrderMachine { WorkOrder = "1001", Process = "Teardown", Machine = "Carcass", Status = "Pending", Progress = 0 },
        //    new WorkOrderMachine { WorkOrder = "1002", Process = "Setup", Machine = "Tensil", Status = "Started", Progress = 60 },
        //    new WorkOrderMachine { WorkOrder = "1002", Process = "Production", Machine = "Tensil", Status = "Pending", Progress = 0 },
        //    new WorkOrderMachine { WorkOrder = "1002", Process = "Teardown", Machine = "Tensil", Status = "Pending", Progress = 0 }
        //};
        _allProcesses = DatabaseService.LoadData();
        foreach (var workOrderMachine in _allProcesses)
        {
           FilteredProcesses.Add(workOrderMachine);
        }
    }

    public void Receive(NavigationMessage message)
    {
        var selectedItem  = message.Value;
        NavTitle = selectedItem.Title;
        
        FilteredProcesses.Clear();
        foreach (var workOrderMachine in _allProcesses.Where( p => p.WorkOrder == NavTitle || p.Machine == NavTitle || "Home" == NavTitle) ) 
                      FilteredProcesses.Add(workOrderMachine);
    }
    // protected override void OnActivated()
    // {
    //     Messenger.Register<AppTableViewModel,NavigationMessage>(this, (recipient, message) => // Strongly typed recipient
    //     {
    //         recipient.NavTitle2 = message.Value.Title; // raises PropertyChanged automatically
    //     });
    // }
}