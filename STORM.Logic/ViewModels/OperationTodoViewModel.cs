using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Interfaces;

namespace Logic.ViewModels;

public partial class OperationTodoViewModel : ObservableObject, ITodo
{
    [ObservableProperty] private string _todo = string.Empty; // 
    [ObservableProperty] private bool _marked = false; //Marked

    [RelayCommand]
    public void Click()
    {
        Marked = true;
    }
}