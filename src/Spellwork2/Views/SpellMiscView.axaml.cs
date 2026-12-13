using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Spellwork2.ViewModels;

namespace Spellwork2.Views;

public partial class SpellMiscView : UserControl
{
    public static readonly StyledProperty<SpellInfoViewModel> SpellInfoProperty = AvaloniaProperty.Register<SpellMiscView, SpellInfoViewModel>(nameof(SpellInfo));

    public SpellInfoViewModel SpellInfo
    {
        get => GetValue(SpellInfoProperty);
        set => SetValue(SpellInfoProperty, value);
    }
    
    public SpellMiscView()
    {
        InitializeComponent();
    }
}