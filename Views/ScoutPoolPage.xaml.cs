using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class ScoutPoolPage : ContentPage
{
    public ScoutPoolPage(ScoutPoolViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        this.Opacity = 0;
        this.TranslationY = 20;
        await Task.WhenAll(
            this.FadeTo(1, 300),
            this.TranslateTo(0, 0, 300, Easing.CubicOut)
        );
    }
}