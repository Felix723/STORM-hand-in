using System.Collections.ObjectModel;
using Csharp.Interfaces;

namespace Csharp.Services;

public class MockSidebarData : ITableColumnService
{
    private ObservableCollection<string> _items { get; } = new()
    {
        "Home",
        "Work Orders",
        "Machines",
        "Process",
        "Status"
    };
    
    public ObservableCollection<string> GetItems()
    {
        return _items;
    }
}