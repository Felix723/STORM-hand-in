using Avalonia;
using Avalonia.Controls;
using Logic.ViewModels;

namespace Desktop.Controls;

public partial class OperationsTodo : UserControl
{
    
    public static readonly StyledProperty<OperationProgressViewModel?> WorkOrderProperty =
        AvaloniaProperty.Register<OperationsTodo, OperationProgressViewModel?>(nameof(WorkOrder));
    
    public OperationProgressViewModel? WorkOrder
    {
        get => GetValue(WorkOrderProperty);
        set => SetValue(WorkOrderProperty, value);
    }
    public OperationsTodo()
    {
        InitializeComponent();
    }
}