using Microsoft.Maui.Controls;

namespace UserProfile_RM.Views;

[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Email), "email")]
public partial class ProfilePage : ContentPage
{
    private string username = string.Empty;
    private string email = string.Empty;

    public string Username
    {
        get => username;
        set
        {
            username = Uri.UnescapeDataString(value ?? string.Empty);
            UsernameLabel.Text = username;
        }
    }

    public string Email
    {
        get => email;
        set
        {
            email = Uri.UnescapeDataString(value ?? string.Empty);
            EmailLabel.Text = email;
        }
    }


    async void OnSignOutClicked(object sender, EventArgs e)
    {
        // Navigate back to signup using URI-based navigation
        await Shell.Current.GoToAsync("//signup");
        // If you want simple back instead, use: await Shell.Current.GoToAsync("..");
    }
}
