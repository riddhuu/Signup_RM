namespace UserProfile_RM;

public partial class AppShell : Shell
{
    public AppShell()
    {
        this.InitializeComponent();

        Routing.RegisterRoute("signup", typeof(UserProfile_RM.Views.SignupPage));
        Routing.RegisterRoute("profile", typeof(UserProfile_RM.Views.ProfilePage));
    }
}

