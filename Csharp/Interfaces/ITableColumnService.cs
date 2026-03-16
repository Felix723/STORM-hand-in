using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Csharp.Interfaces;

public interface ITableColumnService
{
    ObservableCollection<string> GetItems();
}