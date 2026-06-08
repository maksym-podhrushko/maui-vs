using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class RequestDetailsPage : ContentPage
{
    public RequestDetailsPage(RequestDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}