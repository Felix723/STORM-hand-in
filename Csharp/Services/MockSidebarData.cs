using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Csharp.Interfaces;
using Csharp.Models;

namespace Csharp.Services;

public class MockSidebarData : ITableColumnService
{
    public Dictionary<string, string[]> GetExpander()
    {
        throw new System.NotImplementedException();
    }

    public List<string> GetItems()
    {
        throw new System.NotImplementedException();
    }

    public List<string> GetNestsedItems(string key)
    {
        throw new System.NotImplementedException();
    }
    public ObservableCollection<SidebarItem> GetNavigationItems()
    {
        var NavigationItems = new ObservableCollection<SidebarItem>();
        
        var home = new SidebarItem { Title = "Home" };
        
        var workOrders = new SidebarItem { Title = "Work Orders" };
        workOrders.Children.Add(new SidebarItem{Title = "1001"});
        workOrders.Children.Add(new SidebarItem{Title = "1002"});

        var machines = new SidebarItem { Title = "Machines" };
        machines.Children.Add(new SidebarItem{Title = "Carcass"});
        machines.Children.Add(new SidebarItem{Title = "Liner"});
        
        NavigationItems.Add(home);
        NavigationItems.Add(workOrders);
        NavigationItems.Add(machines);
        return NavigationItems;
    }
}