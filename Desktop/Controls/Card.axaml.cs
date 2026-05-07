using Avalonia;
using Avalonia.Controls;

namespace Desktop.Controls;

public partial class Card : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<Card, string>(nameof(Title));
    public static readonly StyledProperty<string> SubTitleProperty =
        AvaloniaProperty.Register<Card, string>(nameof(SubTitle));
    // public static readonly StyledProperty<object> CardControlProperty =
    //     AvaloniaProperty.Register<Card, string>(nameof(CardControl));
    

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
    
    public Card()
    {
        InitializeComponent();
    }
}
