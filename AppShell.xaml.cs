using AtelierCroitorie.Maui.Pages;

namespace AtelierCroitorie.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("LoginPage", typeof(LoginPage));
            Routing.RegisterRoute("ComenziPage", typeof(ComenziPage));
            Routing.RegisterRoute("AboutPage", typeof(AboutPage));
        }
    }
}
