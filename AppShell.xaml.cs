namespace MauiBug1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Page41), typeof(Page41));
            Routing.RegisterRoute(nameof(Page51), typeof(Page51));
        }
    }
}
