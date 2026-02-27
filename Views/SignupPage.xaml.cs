using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UserProfile_RM.Views;
    public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    async void OnSignUpClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        var username = UsernameEntry.Text?.Trim();
        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;
        var confirmPassword = ConfirmPasswordEntry.Text;

        // Basic validation
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            ShowError("All fields are required.");
            return;
        }

        if (password != confirmPassword)
        {
            ShowError("Passwords do not match.");
            return;
        }

        // You can add email format validation if desired
        if (!IsValidEmail(email))
        {
            ShowError("Please enter a valid email.");
            return;
        }

        // URI-based navigation with query parameters
        var route = $"profile?username={Uri.EscapeDataString(username)}&email={Uri.EscapeDataString(email)}";
        await Shell.Current.GoToAsync(route);
    }

    void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    bool IsValidEmail(string email)
    {
        // Extremely simple email check, ok for demo
        return Regex.IsMatch(email, @"^\S+@\S+\.\S+$");
    }
} 
