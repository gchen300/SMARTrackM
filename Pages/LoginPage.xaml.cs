using SMARTrackM.Models;
using SMARTrackM.Services;

namespace SMARTrackM.Pages;

public partial class LoginPage : ContentPage
{
	readonly AuthService _auth = new();

	public LoginPage()
	{
		InitializeComponent();
	}

	async void OnLoginClicked(object? sender, EventArgs e)
	{
		var empId = EmpIdEntry.Text?.Trim();
		if (string.IsNullOrEmpty(empId))
			return;

		SetBusy(true);
		var status = await _auth.LoginAsync(empId);
		SetBusy(false);

		if (status == LoginStatus.Success)
			await Shell.Current.GoToAsync("//MainPage");
		else
			await DisplayAlertAsync("Login failed", Session.ErrorMessage, "OK");
	}

	void SetBusy(bool busy)
	{
		Busy.IsVisible = Busy.IsRunning = busy;
		LoginBtn.IsEnabled = !busy;
	}
}
