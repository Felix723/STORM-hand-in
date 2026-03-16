using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Csharp.Interfaces;

public interface IOperationService
{
    List<string> GetOperations();
    string AddOperation();
}