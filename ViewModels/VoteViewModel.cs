using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

[QueryProperty(nameof(TalentId), "TalentId")]
[QueryProperty(nameof(Choice), "Choice")]
public class VoteViewModel : BaseViewModel
{
    private readonly MockDataService _mockDataService;

    private int _talentId;
    private string _choice = string.Empty;
    private TalentRequest? _talent;

    public ICommand ConfirmVoteCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand PassSwipeCommand { get; }
    public ICommand ScoutSwipeCommand { get; }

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

    public string Choice
    {
        get => _choice;
        set
        {
            if (SetProperty(ref _choice, value))
            {
                OnPropertyChanged(nameof(VoteTitle));
                OnPropertyChanged(nameof(VoteDescription));
                OnPropertyChanged(nameof(ConfirmButtonText));
            }
        }
    }

    public TalentRequest? Talent
    {
        get => _talent;
        set => SetProperty(ref _talent, value);
    }

    public string VoteTitle => Choice == nameof(VoteChoice.Scout)
        ? "Scout this talent?"
        : "Pass this talent?";

    public string VoteDescription => Choice == nameof(VoteChoice.Scout)
        ? "Your vote supports starting the cooperation process."
        : "Your vote marks this request as not suitable for the campaign.";

    public string ConfirmButtonText => Choice == nameof(VoteChoice.Scout)
        ? "Confirm Scout"
        : "Confirm Pass";

    public VoteViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Cast Your Vote";

        ConfirmVoteCommand = new Command(async () => await ConfirmVoteAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        PassSwipeCommand = new Command(async () =>
        {
            Choice = nameof(VoteChoice.Pass);
            await ConfirmVoteAsync();
        });
        ScoutSwipeCommand = new Command(async () =>
        {
            Choice = nameof(VoteChoice.Scout);
            await ConfirmVoteAsync();
        });
    }

    private void LoadTalent(int talentId)
    {
        Talent = _mockDataService.GetTalentRequestById(talentId);
    }

    private async Task ConfirmVoteAsync()
    {
        if (Talent == null)
            return;

        var parsedChoice = Choice == nameof(VoteChoice.Scout)
            ? VoteChoice.Scout
            : VoteChoice.Pass;

        _mockDataService.RegisterVote(Talent.Id, parsedChoice);

        await Shell.Current.GoToAsync($"{nameof(AnalysisPage)}?TalentId={Talent.Id}");
    }
}