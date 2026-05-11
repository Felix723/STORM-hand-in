using Avalonia;
using Avalonia.Controls;

namespace Desktop.Controls;

public partial class Card : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<Card, string>(nameof(Title));

    public static readonly StyledProperty<string> SubTitleProperty =
        AvaloniaProperty.Register<Card, string>(nameof(SubTitle));
    
    public static readonly StyledProperty<string> ItaliaTitleProperty =
        AvaloniaProperty.Register<Card, string>(nameof(ItaliaTitle));
    
    public static readonly StyledProperty<string> TooltipProperty =
        AvaloniaProperty.Register<Card, string>(nameof(ToolTip));

    public static readonly StyledProperty<Control?> CardContentProperty =
        AvaloniaProperty.Register<Card, Control?>(nameof(CardContent));

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string SubTitle
    {
        get => GetValue(SubTitleProperty);
        set => SetValue(SubTitleProperty, value);
    }
    public string ItaliaTitle
    {
        get => GetValue(ItaliaTitleProperty);
        set => SetValue(ItaliaTitleProperty, value);
    }
    public string ToolTip
    {
        get => GetValue(TooltipProperty);
        set => SetValue(TooltipProperty, value);
    }

    public Control? CardContent
    {
        get => GetValue(CardContentProperty);
        set => SetValue(CardContentProperty, value);
    }

    public Card()
    {
        InitializeComponent();
    }
}
