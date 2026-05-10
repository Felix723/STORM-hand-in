using System.Collections.ObjectModel;
using Domain.Interfaces;

namespace Domain;

public class OperationTask
{
    public OperationCode OpCode { get; set; } = OperationCode.None;
    public ObservableCollection<ITodo> OperationsTodos { get; set; } = [];
    
    
    
    
}