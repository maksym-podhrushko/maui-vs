using System;
using Microsoft.Maui.Controls;

namespace vote_and_scout.Views;

[QueryProperty(nameof(SuccessTitle), "Title")]
[QueryProperty(nameof(Message), "Message")]
[QueryProperty(nameof(ReturnRoute), "ReturnRoute")]
[QueryProperty(nameof(ButtonLabel), "ButtonLabel")]
public partial class SuccessPage : ContentPage
{
    private string _successTitle = "Success";
    private string _message = "The action was completed successfully.";
    private string _returnRoute = "//ScoutPoolPage";
    private string _buttonLabel = "Back to Scout Pool";

    public string SuccessTitle
    {
        get => _successTitle;
        set
        {
            _successTitle = Uri.UnescapeDataString(value ?? string.Empty);
            OnPropertyChanged();
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            _message = Uri.UnescapeDataString(value ?? string.Empty);
            OnPropertyChanged();
        }
    }

    public string ReturnRoute
    {
        get => _returnRoute;
        set
        {
            _returnRoute = Uri.UnescapeDataString(value ?? "//ScoutPoolPage");
            OnPropertyChanged();
        }
    }

    public string ButtonLabel
    {
        get => _buttonLabel;
        set
        {
            _buttonLabel = Uri.UnescapeDataString(value ?? "Continue");
            OnPropertyChanged();
        }
    }

    public SuccessPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void BackToPoolClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(_returnRoute);
    }
}