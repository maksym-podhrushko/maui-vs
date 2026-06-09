using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class AnalysisPage : ContentPage
{
    public AnalysisPage(AnalysisViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AnalysisViewModel vm)
            vm.Refresh();
    }
}