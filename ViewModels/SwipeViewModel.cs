using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

public class SwipeViewModel : BaseViewModel
{
    private readonly MockDataService _mockDataService;
    private List<TalentRequest> _deck = new();
    private int _currentIndex;
    private TalentRequest? _currentTalent;
    private bool _isEmpty;
    private string _lastVoteFeedback = string.Empty;
    private double _lastApproval;

    public TalentRequest? CurrentTalent
    {
        get => _currentTalent;
        set => SetProperty(ref _currentTalent, value);
    }

    public bool IsEmpty
    {
        get => _isEmpty;
        set
        {
            SetProperty(ref _isEmpty, value);
            OnPropertyChanged(nameof(IsNotEmpty));
        }
    }

    public bool IsNotEmpty => !IsEmpty;

    public string ProgressText =>
        _deck.Count == 0 ? "–" : $"{Math.Min(_currentIndex + 1, _deck.Count)}/{_deck.Count}";

    // Feedback shown briefly after each vote
    public string LastVoteFeedback
    {
        get => _lastVoteFeedback;
        set => SetProperty(ref _lastVoteFeedback, value);
    }

    public double LastApproval
    {
        get => _lastApproval;
        set => SetProperty(ref _lastApproval, value);
    }

    public ICommand ScoutCommand { get; }
    public ICommand PassCommand { get; }
    public ICommand ViewDetailsCommand { get; }
    public ICommand ViewAllCommand { get; }
    public ICommand RestartCommand { get; }

    public SwipeViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Discover";

        ScoutCommand = new Command(VoteScout);
        PassCommand = new Command(PassCard);
        ViewDetailsCommand = new Command(async () => await ViewDetailsAsync());
        ViewAllCommand = new Command(async () => await Shell.Current.GoToAsync("//ScoutPoolPage"));
        RestartCommand = new Command(Reload);

        Reload();
    }

    public void Reload()
    {
        _deck = _mockDataService.GetTalentRequests().ToList();
        _currentIndex = 0;
        IsEmpty = _deck.Count == 0;
        CurrentTalent = IsEmpty ? null : _deck[0];
        LastVoteFeedback = string.Empty;
        LastApproval = 0;
        OnPropertyChanged(nameof(ProgressText));
    }

    public void AdvanceToNext()
    {
        _currentIndex++;
        if (_currentIndex >= _deck.Count)
        {
            IsEmpty = true;
            CurrentTalent = null;
        }
        else
        {
            CurrentTalent = _deck[_currentIndex];
        }
        OnPropertyChanged(nameof(ProgressText));
    }

    private void PassCard()
    {
        if (CurrentTalent == null) return;
        _mockDataService.RegisterVote(CurrentTalent.Id, VoteChoice.Pass);
        var talent = _mockDataService.GetTalentRequestById(CurrentTalent.Id);
        LastApproval = talent?.ApprovalPercentage ?? 0;
        LastVoteFeedback = $"✕ Pass · {LastApproval:F0}% approval";
        AdvanceToNext();
    }

    private void VoteScout()
    {
        if (CurrentTalent == null) return;
        _mockDataService.RegisterVote(CurrentTalent.Id, VoteChoice.Scout);
        var talent = _mockDataService.GetTalentRequestById(CurrentTalent.Id);
        LastApproval = talent?.ApprovalPercentage ?? 0;
        LastVoteFeedback = $"✓ Scouted · {LastApproval:F0}% approval";
        AdvanceToNext();
    }

    private async Task ViewDetailsAsync()
    {
        if (CurrentTalent == null) return;
        await Shell.Current.GoToAsync($"{nameof(RequestDetailsPage)}?TalentId={CurrentTalent.Id}");
    }
}

    public SwipeViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Discover";

        ScoutCommand = new Command(async () => await VoteScoutAsync());
        PassCommand = new Command(PassCard);
        ViewDetailsCommand = new Command(async () => await ViewDetailsAsync());
        ViewAllCommand = new Command(async () => await Shell.Current.GoToAsync("//ScoutPoolPage"));
        RestartCommand = new Command(Reload);

        Reload();
    }

    public void Reload()
    {
        _deck = _mockDataService.GetTalentRequests().ToList();
        _currentIndex = 0;
        IsEmpty = _deck.Count == 0;
        CurrentTalent = IsEmpty ? null : _deck[0];
        OnPropertyChanged(nameof(ProgressText));
    }

    public void AdvanceToNext()
    {
        _currentIndex++;
        if (_currentIndex >= _deck.Count)
        {
            IsEmpty = true;
            CurrentTalent = null;
        }
        else
        {
            CurrentTalent = _deck[_currentIndex];
        }
        OnPropertyChanged(nameof(ProgressText));
    }

    private void PassCard()
    {
        if (CurrentTalent == null) return;
        _mockDataService.RegisterVote(CurrentTalent.Id, VoteChoice.Pass);
        AdvanceToNext();
    }

    private async Task VoteScoutAsync()
    {
        if (CurrentTalent == null) return;
        var talentId = CurrentTalent.Id;
        _mockDataService.RegisterVote(talentId, VoteChoice.Scout);
        AdvanceToNext();
        await Shell.Current.GoToAsync($"{nameof(AnalysisPage)}?TalentId={talentId}");
    }

    private async Task ViewDetailsAsync()
    {
        if (CurrentTalent == null) return;
        await Shell.Current.GoToAsync($"{nameof(RequestDetailsPage)}?TalentId={CurrentTalent.Id}");
    }
}
