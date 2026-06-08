using vote_and_scout.ViewModels;

namespace vote_and_scout.Views;

public partial class InputFormPage : ContentPage
{
    public InputFormPage(InputFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}