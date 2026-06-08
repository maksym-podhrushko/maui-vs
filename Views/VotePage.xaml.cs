using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class VotePage : ContentPage
{
    public VotePage(VoteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}