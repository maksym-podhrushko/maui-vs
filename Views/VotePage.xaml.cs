using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class VotePage : ContentPage
{
    public VotePage(VoteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        this.Opacity = 0;
        this.TranslationY = 30;
        await Task.WhenAll(
            this.FadeTo(1, 350),
            this.TranslateTo(0, 0, 350, Easing.CubicOut)
        );
    }
}