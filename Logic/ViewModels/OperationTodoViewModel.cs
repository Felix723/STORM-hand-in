using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationTodoViewModel : ObservableObject, ITodo
{
    [ObservableProperty] private string _todo = string.Empty;
    [ObservableProperty] public bool _marked = false;

    [RelayCommand]
    public void Click()
    {
        Marked = true;
    }
}