using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class ScoutPoolPage : ContentPage
{
    public ScoutPoolPage(ScoutPoolViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}