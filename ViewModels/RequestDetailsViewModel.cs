using System.Collections.ObjectModel;
using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;
using vote_and_scout.Views;


namespace vote_and_scout.ViewModels;

[QueryProperty(nameof(TalentId), "TalentId")]
public class RequestDetailsViewModel : BaseViewModel
{
    private readonly MockDataService _mockDataService;

    private int _talentId;
    private TalentRequest? _talent;

    public ObservableCollection<RatingCategory> Ratings { get; } = new();

    public ICommand PassCommand { get; }
    public ICommand ScoutCommand { get; }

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

    public TalentRequest? Talent
    {
        get => _talent;
        set => SetProperty(ref _talent, value);
    }

    public RequestDetailsViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Request Details";

        PassCommand = new Command(async () => await GoToVoteAsync(VoteChoice.Pass));
        ScoutCommand = new Command(async () => await GoToVoteAsync(VoteChoice.Scout));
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

    private async Task GoToVoteAsync(VoteChoice choice)
    {
        if (Talent == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(VotePage)}?TalentId={Talent.Id}&Choice={choice}");
    }
}