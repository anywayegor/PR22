using MauiApp12.Views;

namespace MauiApp12;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(AddEditPage),
            typeof(AddEditPage));
    }
}