namespace SMARTrackM;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

	private async void OnSignInClicked(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrEmpty(PasswordEntry.Text))
		{
			await DisplayAlertAsync("Sign In", "Please enter your username and password.", "OK");
			return;
		}

		// TODO: authenticate against SMARTrack before navigating.
		await Shell.Current.GoToAsync("//DiagnosisPage");
	}
}
