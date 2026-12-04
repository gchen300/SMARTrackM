using SMARTrackM.Services;

namespace SMARTrackM;

public partial class LoginPage : ContentPage
{
	private readonly AuthService _auth;

	public LoginPage(AuthService auth)
	{
		InitializeComponent();
		_auth = auth;
		UsernameEntry.Text = Preferences.Get("LoginName", string.Empty);
	}

	private async void OnSignInClicked(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrEmpty(PasswordEntry.Text))
		{
			await DisplayAlertAsync("Sign In", "Please enter your username and password.", "OK");
			return;
		}

		SignInButton.IsEnabled = false;
		Busy.IsRunning = Busy.IsVisible = true;
		try
		{
			var outcome = await _auth.LoginAsync(UsernameEntry.Text.Trim(), PasswordEntry.Text);
			if (outcome.Success)
				await Shell.Current.GoToAsync("//DiagnosisPage");
			else
				await DisplayAlertAsync("Sign In", outcome.Message ?? "Login failed.", "OK");
		}
		finally
		{
			Busy.IsRunning = Busy.IsVisible = false;
			SignInButton.IsEnabled = true;
		}
	}
}
