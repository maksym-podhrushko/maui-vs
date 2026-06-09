using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class SwipePage : ContentPage
{
    private const double SwipeThreshold = 80;
    private static bool _hasShownPopup = false;

    // Track pan position manually — Android reports e.TotalX=0 at GestureStatus.Completed
    private double _panX;
    private double _panY;

    public SwipePage(SwipeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPanUpdated;
        TalentCard.GestureRecognizers.Add(pan);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        TalentCard.TranslationX = 0;
        TalentCard.TranslationY = 0;
        TalentCard.Rotation = 0;
        TalentCard.Opacity = 1;
        ScoutBadge.Opacity = 0;
        PassBadge.Opacity = 0;

        if (!_hasShownPopup)
        {
            _hasShownPopup = true;
            var vm = (SwipeViewModel)BindingContext;
            WelcomeMessageLabel.Text =
                $"You have {vm.TotalCount} new talent requests waiting for your vote.";
            WelcomeOverlay.Opacity = 0;
            WelcomeOverlay.IsVisible = true;
            await WelcomeOverlay.FadeToAsync(1, 250);
        }
    }

    private async void OnDismissWelcomeClicked(object sender, EventArgs e)
    {
        await WelcomeOverlay.FadeToAsync(0, 200);
        WelcomeOverlay.IsVisible = false;
    }

    private async void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
    {
        var vm = (SwipeViewModel)BindingContext;

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _panX = 0;
                _panY = 0;
                break;

            case GestureStatus.Running:
                _panX = e.TotalX;
                _panY = e.TotalY;
                TalentCard.TranslationX = _panX;
                TalentCard.Rotation = _panX / 25.0;
                ScoutBadge.Opacity = _panX > 20 ? Math.Min(1.0, _panX / SwipeThreshold) : 0;
                PassBadge.Opacity = _panX < -20 ? Math.Min(1.0, Math.Abs(_panX) / SwipeThreshold) : 0;
                break;

            case GestureStatus.Completed:
                var totalX = _panX;
                var totalY = _panY;
                _panX = 0;
                _panY = 0;

                if (totalX > SwipeThreshold)
                {
                    await TalentCard.TranslateToAsync(500, totalY * 0.5, 200, Easing.CubicIn);
                    await CommitVoteAsync(vm, isScout: true);
                }
                else if (totalX < -SwipeThreshold)
                {
                    await TalentCard.TranslateToAsync(-500, totalY * 0.5, 200, Easing.CubicIn);
                    await CommitVoteAsync(vm, isScout: false);
                }
                else
                {
                    await SnapBackAsync();
                }
                break;
        }
    }

    // Hide card → advance VM (image swap while invisible) → fade in new talent
    private async Task CommitVoteAsync(SwipeViewModel vm, bool isScout)
    {
        // 1. Hide instantly so the binding swap is never seen
        TalentCard.Opacity = 0;
        TalentCard.TranslationX = 0;
        TalentCard.TranslationY = 0;
        TalentCard.Rotation = 0;
        ScoutBadge.Opacity = 0;
        PassBadge.Opacity = 0;

        // 2. Register vote and advance to next talent while card is hidden
        if (isScout)
            vm.ScoutCommand.Execute(null);
        else
            vm.PassCommand.Execute(null);

        // 3. Fade in with the new talent already bound
        await TalentCard.FadeToAsync(1, 200);

        // 4. Show toast in background
        _ = ShowToastAsync(isScout);
    }

    private async Task ShowToastAsync(bool isScout)
    {
        VoteToastLabel.TextColor = isScout
            ? (Color)Application.Current!.Resources["VsSuccessGreen"]
            : (Color)Application.Current!.Resources["VsWarningCoral"];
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

    private async void OnPassClicked(object sender, EventArgs e)
    {
        var vm = (SwipeViewModel)BindingContext;
        await TalentCard.TranslateToAsync(-500, 0, 200, Easing.CubicIn);
        await CommitVoteAsync(vm, isScout: false);
    }

    private async void OnScoutClicked(object sender, EventArgs e)
    {
        var vm = (SwipeViewModel)BindingContext;
        await TalentCard.TranslateToAsync(500, 0, 200, Easing.CubicIn);
        await CommitVoteAsync(vm, isScout: true);
    }
}
