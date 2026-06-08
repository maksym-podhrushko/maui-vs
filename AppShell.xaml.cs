using vote_and_scout.Views;

namespace vote_and_scout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ScoutPoolPage), typeof(ScoutPoolPage));
            Routing.RegisterRoute(nameof(SwipePage), typeof(SwipePage));
            Routing.RegisterRoute(nameof(RequestDetailsPage), typeof(RequestDetailsPage));
            Routing.RegisterRoute(nameof(VotePage), typeof(VotePage));
            Routing.RegisterRoute(nameof(AnalysisPage), typeof(AnalysisPage));
            Routing.RegisterRoute(nameof(DealConfirmedPage), typeof(DealConfirmedPage));
            Routing.RegisterRoute(nameof(InfoPage), typeof(InfoPage));
            Routing.RegisterRoute(nameof(FaqPage), typeof(FaqPage));
            Routing.RegisterRoute(nameof(InputFormPage), typeof(InputFormPage));
            Routing.RegisterRoute(nameof(SuccessPage), typeof(SuccessPage));
            Routing.RegisterRoute(nameof(ErrorPage), typeof(ErrorPage));
        }
    }
}
