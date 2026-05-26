namespace vote_and_scout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ScoutPoolPage), typeof(ScoutPoolPage));
        }
    }
}
