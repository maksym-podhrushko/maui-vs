using System;
using Microsoft.Maui.Controls;

namespace vote_and_scout.Views;

[QueryProperty(nameof(SuccessTitle), "Title")]
[QueryProperty(nameof(Message), "Message")]
public partial class SuccessPage : ContentPage
{
    private string _successTitle = "Success";
    private string _message = "The action was completed successfully.";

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

    public SuccessPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void BackToPoolClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ScoutPoolPage");
    }
}