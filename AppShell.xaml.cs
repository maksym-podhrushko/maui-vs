using vote_and_scout.Views;

namespace vote_and_scout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Auth pages (not FlyoutItems — must be explicitly registered)
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));

            // Detail/flow pages (not FlyoutItems — must be explicitly registered)
            Routing.RegisterRoute(nameof(RequestDetailsPage), typeof(RequestDetailsPage));
            Routing.RegisterRoute(nameof(VotePage), typeof(VotePage));
            Routing.RegisterRoute(nameof(DealConfirmedPage), typeof(DealConfirmedPage));
            Routing.RegisterRoute(nameof(InputFormPage), typeof(InputFormPage));
            Routing.RegisterRoute(nameof(SuccessPage), typeof(SuccessPage));
            Routing.RegisterRoute(nameof(ErrorPage), typeof(ErrorPage));

            // NOTE: FlyoutItem pages (SwipePage, ScoutPoolPage, AnalysisPage, InfoPage, FaqPage)
            // are already routed by the Shell XAML — do NOT register them again here.
        }
    }
}
