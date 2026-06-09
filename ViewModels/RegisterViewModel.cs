using System.Windows.Input;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _department = string.Empty;
    private DateTime _startDate = DateTime.Today;
    private bool _acceptTerms;
    private string _errorMessage = string.Empty;

    public string FullName
    {
        get => _fullName;
        set { if (SetProperty(ref _fullName, value)) ClearError(); }
    }

    public string Email
    {
        get => _email;
        set { if (SetProperty(ref _email, value)) ClearError(); }
    }

    public string Password
    {
        get => _password;
        set { if (SetProperty(ref _password, value)) ClearError(); }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set { if (SetProperty(ref _confirmPassword, value)) ClearError(); }
    }

    public string Department
    {
        get => _department;
        set { if (SetProperty(ref _department, value)) ClearError(); }
    }

    // Bound to DatePicker — labelled "Date of birth" in the UI
    public DateTime StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }

    public bool AcceptTerms
    {
        get => _acceptTerms;
        set { if (SetProperty(ref _acceptTerms, value)) ClearError(); }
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

    public List<string> Departments { get; } = new()
    {
        "Creative", "Marketing", "Talent Scouting", "Production", "Management"
    };

    public ICommand RegisterCommand { get; }
    public ICommand BackToLoginCommand { get; }

    public RegisterViewModel()
    {
        Title = "Register";
        RegisterCommand = new Command(async () => await RegisterAsync());
        BackToLoginCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    private async Task RegisterAsync()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(FullName) || FullName.Trim().Length < 3)
            errors.Add("Full name must be at least 3 characters.");

        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
            errors.Add("A valid email address is required.");

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
            errors.Add("Password must be at least 4 characters.");

        if (Password != ConfirmPassword)
            errors.Add("Passwords do not match.");

        if (string.IsNullOrWhiteSpace(Department))
            errors.Add("Please select a department.");

        if (!AcceptTerms)
            errors.Add("You must accept the terms and conditions.");

        if (errors.Count > 0)
        {
            ErrorMessage = string.Join("\n", errors);
            return;
        }

        ErrorMessage = string.Empty;

        var summary =
            $"Name: {FullName}\n" +
            $"Email: {Email}\n" +
            $"Department: {Department}\n" +
            $"Date of birth: {StartDate:dd.MM.yyyy}\n" +
            $"Terms accepted: Yes";

        var encoded = Uri.EscapeDataString(summary);
        var returnRoute = Uri.EscapeDataString("//SwipePage");
        var buttonLabel = Uri.EscapeDataString("Go to Discover");
        await Shell.Current.GoToAsync(
            $"{nameof(SuccessPage)}?Title=Account%20created&Message={encoded}&ReturnRoute={returnRoute}&ButtonLabel={buttonLabel}");
    }

    private void ClearError()
    {
        if (HasError)
            ErrorMessage = string.Empty;
    }
}
