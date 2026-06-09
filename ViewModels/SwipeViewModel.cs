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

    private TalentRequest? _nextTalent;
    public TalentRequest? NextTalent
    {
        get => _nextTalent;
        set
        {
            if (SetProperty(ref _nextTalent, value))
                OnPropertyChanged(nameof(HasNextTalent));
        }
    }

    public bool HasNextTalent => _nextTalent != null;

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

    public int TotalCount => _deck.Count;

    public string ProgressText =>
        _deck.Count == 0 ? "–" : $"{Math.Min(_currentIndex + 1, _deck.Count)}/{_deck.Count}";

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
    public ICommand ViewResultsCommand { get; }
    public ICommand RestartCommand { get; }

    public SwipeViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;
        Title = "Discover";

        ScoutCommand = new Command(VoteScout);
        PassCommand = new Command(PassCard);
        ViewDetailsCommand = new Command(async () => await ViewDetailsAsync());
        ViewAllCommand = new Command(async () => await Shell.Current.GoToAsync("//ScoutPoolPage"));
        ViewResultsCommand = new Command(async () => await ViewResultsAsync());
        RestartCommand = new Command(Reload);

        Reload();
    }

    public void Reload()
    {
        _deck = _mockDataService.GetTalentRequests().ToList();
        _currentIndex = 0;
        IsEmpty = _deck.Count == 0;
        CurrentTalent = IsEmpty ? null : _deck[0];
        NextTalent = _deck.Count > 1 ? _deck[1] : null;
        LastVoteFeedback = string.Empty;
        LastApproval = 0;
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(TotalCount));
    }

    public void AdvanceToNext()
    {
        _currentIndex++;
        if (_currentIndex >= _deck.Count)
        {
            IsEmpty = true;
            CurrentTalent = null;
            NextTalent = null;
        }
        else
        {
            CurrentTalent = _deck[_currentIndex];
            NextTalent = _currentIndex + 1 < _deck.Count ? _deck[_currentIndex + 1] : null;
        }
        OnPropertyChanged(nameof(ProgressText));
    }

    private void PassCard()
    {
        if (CurrentTalent == null) return;
        _mockDataService.RegisterVote(CurrentTalent.Id, VoteChoice.Pass);
        var updated = _mockDataService.GetTalentRequestById(CurrentTalent.Id);
        LastApproval = updated?.ApprovalPercentage ?? 0;
        LastVoteFeedback = $"✕ Pass · {LastApproval:F0}% approval";
        AdvanceToNext();
    }

    private void VoteScout()
    {
        if (CurrentTalent == null) return;
        _mockDataService.RegisterVote(CurrentTalent.Id, VoteChoice.Scout);
        var updated = _mockDataService.GetTalentRequestById(CurrentTalent.Id);
        LastApproval = updated?.ApprovalPercentage ?? 0;
        LastVoteFeedback = $"✓ Scout · {LastApproval:F0}% approval";
        AdvanceToNext();
    }

    private async Task ViewDetailsAsync()
    {
        if (CurrentTalent == null) return;
        // Reached from Discover → read-only details (no Scout/Cancel actions).
        await Shell.Current.GoToAsync($"{nameof(RequestDetailsPage)}?TalentId={CurrentTalent.Id}&Mode=read");
    }

    private async Task ViewResultsAsync()
    {
        var top = _mockDataService.GetTalentRequests()
            .OrderByDescending(t => t.ApprovalPercentage)
            .ThenByDescending(t => t.MatchScore)
            .FirstOrDefault();

        if (top == null) return;
        await Shell.Current.GoToAsync($"{nameof(AnalysisPage)}?TalentId={top.Id}");
    }
}
