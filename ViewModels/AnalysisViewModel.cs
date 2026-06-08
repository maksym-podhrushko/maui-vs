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

    public ObservableCollection<TalentRequest> RankedTalents { get; } = new();

    public ICommand BackToPoolCommand { get; }
    public ICommand ContinueCommand { get; }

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
        SelectedTalent == null ? "0%" : $"{SelectedTalent.ApprovalPercentage}%";

    public double SelectedApprovalProgress =>
        SelectedTalent == null ? 0 : SelectedTalent.ApprovalPercentage / 100.0;

    public string DecisionStatus =>
        SelectedTalent == null
            ? "No data"
            : SelectedTalent.ApprovalPercentage >= 80
                ? "Majority reached"
                : "Waiting for more votes";

    public string SelectedVoteBreakdown =>
           SelectedTalent == null
               ? "No voting data available."
               : $"{SelectedTalent.YesVotes} Scout votes · {SelectedTalent.NoVotes} Pass votes · {SelectedTalent.OnHoldVotes} On Hold";

    public AnalysisViewModel(MockDataService mockDataServîce)
    {
        _mockDataService = mockDataServîce;
        Title = "Analysis";

        BackToPoolCommand = new Command(async () => await Shell.Current.GoToAsync("//ScoutPoolPage"));
        ContinueCommand = new Command(async () => await ContinueAsync());
    }

    private void LoadAnalysis(int talentId)
    {
        SelectedTalent = _mockDataService.GetTalentRequestById(talentId);

        RankedTalents.Clear();

        var ranked = _mockDataService
            .GetTalentRequests()
            .OrderByDescending(talent => talent.ApprovalPercentage)
            .ThenByDescending(talent => talent.MatchScore)
            .ToList();

        foreach (var talent in ranked)
        {
            RankedTalents.Add(talent);
        }

        OnPropertyChanged(nameof(ReviewedCount));
        OnPropertyChanged(nameof(ScoutedCount));
        OnPropertyChanged(nameof(AverageApproval));
        OnPropertyChanged(nameof(AverageApprovalText));
        OnPropertyChanged(nameof(SelectedApprovalText));
        OnPropertyChanged(nameof(SelectedApprovalProgress));
        OnPropertyChanged(nameof(DecisionStatus));
        OnPropertyChanged(nameof(SelectedVoteBreakdown));
    }

    private async Task ContinueAsync()
    {
        if (SelectedTalent == null)
            return;

        if (SelectedTalent.ApprovalPercentage >= 80)
        {
            await Shell.Current.GoToAsync($"{nameof(DealConfirmedPage)}?TalentId={SelectedTalent.Id}");
            return;
        }

        await Shell.Current.GoToAsync(
            $"{nameof(ErrorPage)}?Title=No%20majority%20yet&Message=This%20talent%20has%20not%20reached%20the%20required%20approval%20level%20yet.&ReturnRoute=%2F%2FScoutPoolPage"
        );
    }


}