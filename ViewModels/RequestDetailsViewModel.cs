using System.Collections.ObjectModel;
using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;
using vote_and_scout.Views;


namespace vote_and_scout.ViewModels;

[QueryProperty(nameof(TalentId), "TalentId")]
[QueryProperty(nameof(Mode), "Mode")]
public class RequestDetailsViewModel : BaseViewModel
{
    private readonly MockDataService _mockDataService;

    private int _talentId;
    private TalentRequest? _talent;
    private string _mode = "scout";

    public ObservableCollection<RatingCategory> Ratings { get; } = new();

    public ICommand ScoutCommand { get; }
    public ICommand CancelCommand { get; }

    public int TalentId
    {
        get => _talentId;
        set
        {
            if (SetProperty(ref _talentId, value))
            {
                LoadTalent(value);
            }
        }
    }

    public string Mode
    {
        get => _mode;
        set
        {
            if (SetProperty(ref _mode, value))
            {
                OnPropertyChanged(nameof(ShowActions));
            }
        }
    }

    // Scout/Cancel buttons only shown when reached from the Analysis page.
    public bool ShowActions => string.Equals(_mode, "scout", StringComparison.OrdinalIgnoreCase);

    public TalentRequest? Talent
    {
        get => _talent;
        set => SetProperty(ref _talent, value);
    }

    public RequestDetailsViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Request Details";

        ScoutCommand = new Command(async () => await ScoutAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    private void LoadTalent(int talentId)
    {
        Talent = _mockDataService.GetTalentRequestById(talentId);

        Ratings.Clear();

        if (Talent == null)
            return;

        Ratings.Add(new RatingCategory { Name = "Creativity", Score = Talent.CreativityScore });
        Ratings.Add(new RatingCategory { Name = "Reach", Score = Talent.ReachScore });
        Ratings.Add(new RatingCategory { Name = "Brand Fit", Score = Talent.BrandFitScore });
    }

    private async Task ScoutAsync()
    {
        if (Talent == null)
            return;

        await Shell.Current.GoToAsync($"//SwipePage/{nameof(DealConfirmedPage)}?TalentId={Talent.Id}");
    }
}