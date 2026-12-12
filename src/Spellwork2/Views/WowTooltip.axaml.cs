using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Spellwork2.Views;

public partial class WowTooltip : UserControl
{
    public static readonly StyledProperty<string> HeaderProperty = AvaloniaProperty.Register<WowTooltip, string>(nameof(Header));

    public string Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly StyledProperty<string> TextProperty = AvaloniaProperty.Register<WowTooltip, string>(nameof(Text));
    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
    
    public WowTooltip()
    {
        InitializeComponent();
    }
}