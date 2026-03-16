using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Csharp.Interfaces;

namespace Csharp.Services;

public class Mock : IOperationService
{
    private List<string> _ops { get; set; } = new()
    {
        "hello",
        "world!"
    };


    public List<string> GetOperations()
    {
        return _ops;
    }

    public string AddOperation()
    {
        return "Goodbye!";
    }

    private void printAll()
    {
        GetOperations().ToList().ForEach(Console.WriteLine);
    }
    
}