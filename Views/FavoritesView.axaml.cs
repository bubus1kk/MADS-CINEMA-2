using Avalonia;
using Avalonia.Controls;

namespace CinemaProjectt.Views;

public partial class FavoritesView : UserControl
{
    public FavoritesView()
    {
        InitializeComponent();
    }

    // —войство дл€ прив€зки поиска (вспомогательное)
    public string SearchQuery
    {
        get => GetValue(SearchQueryProperty);
        set => SetValue(SearchQueryProperty, value);
    }

    public static readonly StyledProperty<string> SearchQueryProperty =
        AvaloniaProperty.Register<FavoritesView, string>(nameof(SearchQuery));
}