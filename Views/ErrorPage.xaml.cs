using System;
using Microsoft.Maui.Controls;

namespace vote_and_scout.Views;

[QueryProperty(nameof(ErrorTitle), "Title")]
[QueryProperty(nameof(Message), "Message")]
[QueryProperty(nameof(ReturnRoute), "ReturnRoute")]
public partial class ErrorPage : ContentPage
{
    private string _errorTitle = "Something went wrong";
    private string _message = "Please check your input and try again.";
    private string _returnRoute = "..";

    public string ErrorTitle
    {
        get => _errorTitle;
        set
        {
            _errorTitle = Uri.UnescapeDataString(value ?? string.Empty);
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
        set => _returnRoute = Uri.UnescapeDataString(value ?? "..");
    }

    public ErrorPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void BackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(_returnRoute);
    }
}