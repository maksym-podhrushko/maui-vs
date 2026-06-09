using System.Windows.Input;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private string _email = string.Empty;
    private string _password = string.Empty;
    private bool _rememberMe = true;
    private string _errorMessage = string.Empty;

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
                ClearError();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
                ClearError();
        }
    }

    public bool RememberMe
    {
        get => _rememberMe;
        set => SetProperty(ref _rememberMe, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public LoginViewModel()
    {
        Title = "Login";
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(RegisterPage)));
    }

    private async Task LoginAsync()
    {
        // Admin shortcut
        if (Email == "admin" && Password == "admin")
        {
            ErrorMessage = string.Empty;
            await Shell.Current.GoToAsync("//SwipePage");
            return;
        }

        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
        {
            ErrorMessage = "Please enter a valid email address.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
        {
            ErrorMessage = "Password must be at least 4 characters.";
            return;
        }

        ErrorMessage = string.Empty;
        await Shell.Current.GoToAsync("//SwipePage");
    }

    private void ClearError()
    {
        if (HasError)
            ErrorMessage = string.Empty;
    }
}
