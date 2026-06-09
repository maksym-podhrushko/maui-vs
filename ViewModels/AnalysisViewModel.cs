using System.Collections.ObjectModel;
using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

[QueryProperty(nameof(TalentId), "TalentId")]
public class AnalysisViewModel : BaseViewModel
{

    private readonly MockDataService _mockDataService;

    private int _talentId;
    private TalentRequest? _selectedTalent;
    private TalentRequest? _topTalent;

    public ObservableCollection<TalentRequest> RankedTalents { get; } = new();

    public ICommand BackToPoolCommand { get; }
    public ICommand ScoutTalentCommand { get; }
    public ICommand ViewDetailsCommand { get; }

    public int TalentId
    {
        get => _talentId;
        set
        {
            if (SetProperty(ref _talentId, value))
            {
                LoadAnalysis(value);
            }
        }
    }

    public TalentRequest? SelectedTalent
    {
        get => _selectedTalent;
        set => SetProperty(ref _selectedTalent, value);
    }

    public TalentRequest? TopTalent
    {
        get => _topTalent;
        set => SetProperty(ref _topTalent, value);
    }

    public bool HasTopTalent => _topTalent != null;

    public int ReviewedCount => _mockDataService.GetTalentRequests().Sum(talent => talent.TotalVotes);
    public int ScoutedCount => _mockDataService.GetTalentRequests().Sum(talent => talent.YesVotes);

    public double AverageApproval
    {
        get
        {
            var talents = _mockDataService.GetTalentRequests();

            if (talents.Count == 0)
                return 0;

            return Math.Round(talents.Average(talent => talent.ApprovalPercentage), 0);
        }
    }

    public string AverageApprovalText => $"{AverageApproval}%";

    public string SelectedApprovalText =>
        TopTalent == null ? "0%" : $"{TopTalent.ApprovalPercentage}%";

    public double SelectedApprovalProgress =>
        TopTalent == null ? 0 : TopTalent.ApprovalPercentage / 100.0;

    public string DecisionStatus =>
        TopTalent == null
            ? "No data"
            : TopTalent.ApprovalPercentage >= 80
                ? "Majority reached"
                : "Waiting for more votes";

    public string SelectedVoteBreakdown =>
           TopTalent == null
               ? "No voting data available."
               : $"{TopTalent.YesVotes} Scout votes · {TopTalent.NoVotes} Pass votes · {TopTalent.OnHoldVotes} On Hold";

    public AnalysisViewModel(MockDataService mockDataServîce)
    {
        _mockDataService = mockDataServîce;
        Title = "Analysis";

        BackToPoolCommand = new Command(async () => await Shell.Current.GoToAsync("//ScoutPoolPage"));
        ScoutTalentCommand = new Command<int>(async id => await ScoutTalentAsync(id));
        ViewDetailsCommand = new Command<int>(async id => await ViewDetailsAsync(id));
    }

    public void Refresh() => LoadAnalysis(_talentId);

    private void LoadAnalysis(int talentId)
    {
        SelectedTalent = _mockDataService.GetTalentRequestById(talentId);

        RankedTalents.Clear();

        var ranked = _mockDataService
            .GetTalentRequests()
            .Where(talent => !talent.IsScouted)
            .OrderByDescending(talent => talent.ApprovalPercentage)
            .ThenByDescending(talent => talent.MatchScore)
            .ToList();

        foreach (var talent in ranked)
        {
            RankedTalents.Add(talent);
        }

        TopTalent = ranked.FirstOrDefault();

        OnPropertyChanged(nameof(ReviewedCount));
        OnPropertyChanged(nameof(ScoutedCount));
        OnPropertyChanged(nameof(AverageApproval));
        OnPropertyChanged(nameof(AverageApprovalText));
        OnPropertyChanged(nameof(HasTopTalent));
        OnPropertyChanged(nameof(SelectedApprovalText));
        OnPropertyChanged(nameof(SelectedApprovalProgress));
        OnPropertyChanged(nameof(DecisionStatus));
        OnPropertyChanged(nameof(SelectedVoteBreakdown));
    }

    private async Task ScoutTalentAsync(int talentId)
    {
        // Use absolute route so DealConfirmedPage replaces the current stack
        // and the Android back button cannot return to Analysis mid-deal.
        await Shell.Current.GoToAsync($"//SwipePage/{nameof(DealConfirmedPage)}?TalentId={talentId}");
    }

    private async Task ViewDetailsAsync(int talentId)
    {
        // Reached from Analysis → details page shows Scout/Cancel actions.
        await Shell.Current.GoToAsync($"{nameof(RequestDetailsPage)}?TalentId={talentId}&Mode=scout");
    }

}