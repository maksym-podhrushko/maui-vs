using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class SwipePage : ContentPage
{
    private const double SwipeThreshold = 80;

    public SwipePage(SwipeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPanUpdated;
        TalentCard.GestureRecognizers.Add(pan);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Reset card visual state when returning from any navigation
        TalentCard.TranslationX = 0;
        TalentCard.TranslationY = 0;
        TalentCard.Rotation = 0;
        TalentCard.Opacity = 1;
        ScoutBadge.Opacity = 0;
        PassBadge.Opacity = 0;
    }

    private async void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
    {
        var vm = (SwipeViewModel)BindingContext;

        switch (e.StatusType)
        {
            case GestureStatus.Running:
                TalentCard.TranslationX = e.TotalX;
                TalentCard.Rotation = e.TotalX / 25.0;
                ScoutBadge.Opacity = e.TotalX > 20 ? Math.Min(1.0, e.TotalX / SwipeThreshold) : 0;
                PassBadge.Opacity = e.TotalX < -20 ? Math.Min(1.0, Math.Abs(e.TotalX) / SwipeThreshold) : 0;
                break;

            case GestureStatus.Ended:
                if (e.TotalX > SwipeThreshold)
                {
                    // Fly out right → Scout
                    await TalentCard.TranslateTo(500, e.TotalY * 0.5, 220, Easing.CubicIn);
                    vm.ScoutCommand.Execute(null);
                    // OnAppearing resets visual state when returning
                }
                else if (e.TotalX < -SwipeThreshold)
                {
                    // Fly out left → Pass
                    await TalentCard.TranslateTo(-500, e.TotalY * 0.5, 220, Easing.CubicIn);
                    vm.PassCommand.Execute(null);
                    await ResetCardAsync();
                }
                else if (Math.Abs(e.TotalX) < 10 && Math.Abs(e.TotalY) < 10)
                {
                    // Minimal movement = tap → go to details
                    vm.ViewDetailsCommand.Execute(null);
                    await SnapBackAsync();
                }
                else
                {
                    // Not enough to trigger → snap back
                    await SnapBackAsync();
                }
                break;
        }
    }

    private async Task SnapBackAsync()
    {
        await Task.WhenAll(
            TalentCard.TranslateTo(0, 0, 200, Easing.SpringOut),
            TalentCard.RotateTo(0, 200)
        );
        ScoutBadge.Opacity = 0;
        PassBadge.Opacity = 0;
    }

    private async Task ResetCardAsync()
    {
        TalentCard.TranslationX = 0;
        TalentCard.TranslationY = 0;
        TalentCard.Rotation = 0;
        ScoutBadge.Opacity = 0;
        PassBadge.Opacity = 0;
        TalentCard.Opacity = 0;
        await TalentCard.FadeTo(1, 250);
    }
}
