using MauiApp12.ViewModels;

namespace MauiApp12.Views;

public partial class AddEditPage : ContentPage
{
    public AddEditPage()
    {
        InitializeComponent();
        BindingContext = new AddEditViewModel();
    }
}