namespace ChemApp;

public partial class LoginPage : ContentPage
{
    private readonly SupabaseService _supabase;

    public LoginPage(SupabaseService supabase)
    {
        InitializeComponent();
        _supabase = supabase;
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        var username = usernameEntry.Text?.Trim().ToLowerInvariant();
        var password = passwordEntry.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowMessage("Please enter your username and password.", isError: true);
            return;
        }

        signInButton.IsEnabled = false;
        var email = $"{username}@chemapp.local";
        var success = await _supabase.SignInAsync(email, password);
        signInButton.IsEnabled = true;

        if (success)
            await Shell.Current.GoToAsync("//HomePage");
        else
            ShowMessage("Incorrect username or password.", isError: true);
    }

    private void ShowMessage(string message, bool isError)
    {
        messageLabel.Text = message;
        messageLabel.TextColor = isError ? Colors.Crimson : Colors.SeaGreen;
        messageLabel.IsVisible = true;
    }
}
