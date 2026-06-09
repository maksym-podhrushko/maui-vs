using System.Collections.ObjectModel;
using System.Windows.Input;
using vote_and_scout.Models;
using vote_and_scout.Services;
using vote_and_scout.Views;

namespace vote_and_scout.ViewModels;

public class ScoutPoolViewModel: BaseViewModel
{
    private readonly MockDataService _mockDataService;

    public ObservableCollection<TalentRequest> TalentRequests { get; } = new();

    public ICommand ShowAllCommand { get; }
    public ICommand ShowPendingCommand { get; }
    public ICommand ShowScoutedCommand { get; }
    public ICommand OpenDetailsCommand { get; }
   
    public ScoutPoolViewModel(MockDataService mockDataService)
    {
        _mockDataService = mockDataService;

        Title = "Scout Pool";

        ShowAllCommand = new Command(LoadAll);
        ShowPendingCommand = new Command(LoadPending);
        ShowScoutedCommand = new Command(LoadScouted);
        
        OpenDetailsCommand = new Command<TalentRequest>(async talent => await OpenDetailsAsync(talent));
        
        LoadAll();
    }

    private void LoadAll()
    {
        LoadTalents(_mockDataService.GetTalentRequests());
    }
    private void LoadPending()
    {
        LoadTalents(_mockDataService.GetPendingTalents());
    }

    private void LoadScouted()
    {
        LoadTalents(_mockDataService.GetScoutedTalents());
    }

    private void LoadTalents(List<TalentRequest> talents)
    {
        TalentRequests.Clear();

        foreach (var talent in talents)
        {
            TalentRequests.Add(talent);
        }
    }

    private async Task OpenDetailsAsync(TalentRequest? talent)
    {
        if (talent == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(RequestDetailsPage)}?TalentId={talent.Id}");
    }

}