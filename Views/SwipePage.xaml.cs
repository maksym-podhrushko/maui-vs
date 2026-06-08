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

            case GestureStatus.Completed:
                if (e.TotalX > SwipeThreshold)
                {
                    // Fly out right → Scout
                    await TalentCard.TranslateToAsync(500, e.TotalY * 0.5, 220, Easing.CubicIn);
                    vm.ScoutCommand.Execute(null);
                    await ShowToastAsync(isScout: true);
                    await ResetCardAsync();
                }
                else if (e.TotalX < -SwipeThreshold)
                {
                    // Fly out left → Pass
                    await TalentCard.TranslateToAsync(-500, e.TotalY * 0.5, 220, Easing.CubicIn);
                    vm.PassCommand.Execute(null);
                    await ShowToastAsync(isScout: false);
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

    private async Task ShowToastAsync(bool isScout)
    {
        VoteToastLabel.TextColor = isScout
            ? Color.FromArgb("#00D084")
            : Color.FromArgb("#FF6B6B");
        await VoteToast.FadeToAsync(1, 150);
        await Task.Delay(900);
        await VoteToast.FadeToAsync(0, 300);
    }

    private async Task SnapBackAsync()
    {
        await Task.WhenAll(
            TalentCard.TranslateToAsync(0, 0, 200, Easing.SpringOut),
            TalentCard.RotateToAsync(0, 200)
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
        await TalentCard.FadeToAsync(1, 250);
    }

    private async void OnPassClicked(object sender, EventArgs e)
    {
        var vm = (SwipeViewModel)BindingContext;
        await TalentCard.TranslateToAsync(-500, 0, 220, Easing.CubicIn);
        vm.PassCommand.Execute(null);
        await ShowToastAsync(isScout: false);
        await ResetCardAsync();
    }

    private async void OnScoutClicked(object sender, EventArgs e)
    {
        var vm = (SwipeViewModel)BindingContext;
        await TalentCard.TranslateToAsync(500, 0, 220, Easing.CubicIn);
        vm.ScoutCommand.Execute(null);
        await ShowToastAsync(isScout: true);
        await ResetCardAsync();
    }
