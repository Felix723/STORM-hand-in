using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationTodoViewModel : ObservableObject, ITodo
{
    [ObservableProperty] private string _todo = string.Empty; 
    [ObservableProperty] private bool _marked = false;

    [RelayCommand]
    public void Click()
    {
        Marked = true; //TODO: the intended behaviour is Marked = !Marked, however it seems to disable the toggle effect of the checkbox
    }
}