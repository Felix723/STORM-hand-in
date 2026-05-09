using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Domain.Interfaces;

namespace Desktop.Controls;

public partial class OperationsTodo : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<OperationsTodo, string>(nameof(Title));
    
    public static readonly StyledProperty<IOperation> WorkOrderProperty =
        AvaloniaProperty.Register<OperationsTodo, IOperation>(nameof(WorkOrder));
    
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
    
    public IOperation WorkOrder
    {
        get => GetValue(WorkOrderProperty);
        set => SetValue(WorkOrderProperty, value);
    }
    public OperationsTodo()
    {
        InitializeComponent();
    }
}