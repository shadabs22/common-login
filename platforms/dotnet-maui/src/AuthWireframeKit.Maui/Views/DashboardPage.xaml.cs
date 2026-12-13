using AuthWireframeKit.Maui.ViewModels;

namespace AuthWireframeKit.Maui.Views;

public partial class DashboardPage : AuthPageBase
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.PageChanged += OnPageChanged;
    }

    protected override void OnDisappearing()
    {
        _viewModel.PageChanged -= OnPageChanged;
        base.OnDisappearing();
    }

    private bool? _isWideLayout;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width <= 0 || height <= 0) return;

        // Wide and short (phone landscape): stacking everything leaves no room for the items.
        var wide = width > height && height < 600;
        ApplyLayout(wide);

        // Responsive grid, based on the width the items actually get.
        var itemsWidth = wide ? width * 0.62 : width;
        var span = itemsWidth >= 900 ? 4 : itemsWidth >= 560 ? 3 : 2;
        if (GridLayout.Span != span) GridLayout.Span = span;
    }

    private void ApplyLayout(bool wide)
    {
        if (_isWideLayout == wide) return;
        _isWideLayout = wide;

        RootGrid.ColumnDefinitions.Clear();
        RootGrid.RowDefinitions.Clear();
        RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
        RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        if (wide)
        {
            // Left: greeting + view switch. Right: top pager · items · bottom pager.
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(0.38, GridUnitType.Star)));
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(0.62, GridUnitType.Star)));

            Place(TopSection, row: 0, column: 0, rowSpan: 3);
            TopSection.VerticalOptions = LayoutOptions.Start;
            Place(WideTopPagerBar, row: 0, column: 1);
            Place(ItemsArea, row: 1, column: 1);
            Place(BottomBar, row: 2, column: 1);

            HeaderGrid.Remove(TopPager);
            HeaderGrid.RowSpacing = 0; // its second row is empty now
            WideTopPagerBar.Content = TopPager;
            WideTopPagerBar.IsVisible = true;
        }
        else
        {
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            Place(TopSection, row: 0, column: 0);
            TopSection.VerticalOptions = LayoutOptions.Fill;
            Place(ItemsArea, row: 1, column: 0);
            Place(BottomBar, row: 2, column: 0);

            WideTopPagerBar.IsVisible = false;
            if (WideTopPagerBar.Content == TopPager)
            {
                WideTopPagerBar.Content = null;
                HeaderGrid.Add(TopPager, column: 0, row: 1);
            }
            HeaderGrid.RowSpacing = 8;
        }
    }

    private static void Place(BindableObject view, int row, int column, int rowSpan = 1)
    {
        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
        Grid.SetRowSpan(view, rowSpan);
    }

    private void OnPageChanged(object? sender, EventArgs e)
    {
        if (_viewModel.PagedItems.Count == 0) return;
        var view = _viewModel.IsGridView ? GridItemsView : ListItemsView;
        view.ScrollTo(0, position: ScrollToPosition.Start, animate: false);
    }
}
