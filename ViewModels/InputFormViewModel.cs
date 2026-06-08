using System.Windows.Input;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

public class InputFormViewModel : BaseViewModel
{
    private string _talentName = string.Empty;
    private string _category = string.Empty;
    private string _location = string.Empty;
    private string _campaignName = string.Empty;
    private string _targetGroup = string.Empty;
    private string _budgetText = string.Empty;
    private DateTime _deadline = DateTime.Today;
    private double _engagementRate;
    private int _followers;
    private string _brandAlignment = string.Empty;
    private string _comment = string.Empty;
    private bool _isVerified;

    public string TalentName
    {
        get => _talentName;
        set => SetProperty(ref _talentName, value);
    }

    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public string Location
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    public string CampaignName
    {
        get => _campaignName;
        set => SetProperty(ref _campaignName, value);
    }

    public string TargetGroup
    {
        get => _targetGroup;
        set => SetProperty(ref _targetGroup, value);
    }

    public string BudgetText
    {
        get => _budgetText;
        set => SetProperty(ref _budgetText, value);
    }

    public DateTime Deadline
    {
        get => _deadline;
        set => SetProperty(ref _deadline, value);
    }

    public double EngagementRate
    {
        get => _engagementRate;
        set => SetProperty(ref _engagementRate, value);
    }

    public int Followers
    {
        get => _followers;
        set => SetProperty(ref _followers, value);
    }

    public string BrandAlignment
    {
        get => _brandAlignment;
        set => SetProperty(ref _brandAlignment, value);
    }

    public string Comment
    {
        get => _comment;
        set => SetProperty(ref _comment, value);
    }

    public bool IsVerified
    {
        get => _isVerified;
        set => SetProperty(ref _isVerified, value);
    }

    public List<string> Categories { get; } = new()
    {
        "Music", "Sports", "Fashion", "Gaming", "Fitness",
        "Food", "Travel", "Technology", "Comedy", "Lifestyle"
    };

    public ICommand SubmitCommand { get; }
    public ICommand ResetCommand { get; }

    public InputFormViewModel()
    {
        Title = "New Request";
        SubmitCommand = new Command(async () => await SubmitAsync());
        ResetCommand = new Command(ResetForm);
    }

    private List<string> Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(TalentName))
            errors.Add("Talent name is required.");

        if (string.IsNullOrWhiteSpace(Category))
            errors.Add("Category is required.");

        if (string.IsNullOrWhiteSpace(CampaignName))
            errors.Add("Campaign name is required.");

        if (!double.TryParse(BudgetText, out double budget) || budget <= 0)
            errors.Add("Budget must be a number greater than 0.");

        if (Deadline < DateTime.Today)
            errors.Add("Deadline must be today or in the future.");

        if (Comment.Length < 10)
            errors.Add("Comment must be at least 10 characters.");

        if (Followers < 0)
            errors.Add("Followers cannot be negative.");

        if (EngagementRate < 0 || EngagementRate > 100)
            errors.Add("Engagement rate must be between 0 and 100.");

        return errors;
    }

    private async Task SubmitAsync()
    {
        var errors = Validate();

        if (errors.Count == 0)
        {
            await Shell.Current.GoToAsync(
                $"{nameof(SuccessPage)}?Title=Request%20created&Message=Talent%20request%20was%20successfully%20created."
            );
        }
        else
        {
            var message = string.Join(" ", errors);
            var encoded = Uri.EscapeDataString(message);
            await Shell.Current.GoToAsync(
                $"{nameof(ErrorPage)}?Title=Validation%20failed&Message={encoded}"
            );
        }
    }

    private void ResetForm()
    {
        TalentName = string.Empty;
        Category = string.Empty;
        Location = string.Empty;
        CampaignName = string.Empty;
        TargetGroup = string.Empty;
        BudgetText = string.Empty;
        Deadline = DateTime.Today;
        EngagementRate = 0;
        Followers = 0;
        BrandAlignment = string.Empty;
        Comment = string.Empty;
        IsVerified = false;
    }
}
