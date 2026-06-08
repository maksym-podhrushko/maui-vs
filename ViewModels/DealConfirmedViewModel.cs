using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;

namespace vote_and_scout.ViewModels;

[QueryProperty(nameof(TalentId), "TalentId")]
public class DealConfirmedViewModel : BaseViewModel
{
    private readonly MockDataService _mockDataService;

    private int _talentId;
    private TalentRequest? _talent;

    public ICommand BackToPoolCommand { get; }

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

    public string ApprovalText =>
        Talent == null ? "0%" : $"{Talent.ApprovalPercentage}%";

    public string DealSummary =>
        Talent == null
            ? string.Empty
            : $"Confirmed by {ApprovalText} of the Swiss Studios team.";

    public DealConfirmedViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Deal Initiated";

        BackToPoolCommand = new Command(async () => await Shell.Current.GoToAsync("//ScoutPoolPage"));
    }

    private void LoadTalent(int talentId)
    {
        Talent = _mockDataService.GetTalentRequestById(talentId);

        OnPropertyChanged(nameof(ApprovalText));
        OnPropertyChanged(nameof(DealSummary));
    }
}