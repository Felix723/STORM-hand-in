using System.Collections.Generic;
using System.Collections.ObjectModel;
using Csharp.Models;

namespace Csharp.Interfaces;

public interface ITableColumnService
{
    Dictionary<string, string[]> GetExpander();
    List<string> GetItems();
    List<string> GetNestsedItems(string key);
    ObservableCollection<SidebarItem> GetNavigationItems(); 

}