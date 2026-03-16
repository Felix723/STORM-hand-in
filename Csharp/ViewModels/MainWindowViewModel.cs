using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Csharp.Interfaces;
using Csharp.Services;

namespace Csharp.ViewModels;
public partial class MainWindowViewModel : ViewModelBase // I ObservableObject
{
    public string Greeting { get; } = "Welcome to Avalonia!";
    private readonly IOperationService _service;

    [ObservableProperty]
    private ObservableCollection<string> _operations;

    public ICommand ButtonCommand { get; set; }
    public MainWindowViewModel(IOperationService service)
    {
        _service = service;
        LoadData();
        ButtonCommand = new RelayCommand(() => MainButtonClick("MainButton"));

    }

    private void MainButtonClick(object sender)
    {
        Console.WriteLine($"I was clicked from ${sender.ToString()}"); 
        var newOp = _service.AddOperation();
        Operations.Add(newOp); // ViewModel owns the ObservableCollection
    }

    public MainWindowViewModel() : this(new Mock())
    {
    }

    private void LoadData()
    {
        Operations = new ObservableCollection<string>(_service.GetOperations());}

}