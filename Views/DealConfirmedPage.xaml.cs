using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class DealConfirmedPage : ContentPage
{
    public DealConfirmedPage(DealConfirmedViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}