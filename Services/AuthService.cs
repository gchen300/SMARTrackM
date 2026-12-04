using System.Net;
using System.Text;
using System.Text.Json;
using SMARTrackM.Models;

namespace SMARTrackM.Services;

public record LoginOutcome(bool Success, string? Message);

public class AuthService(IPushTokenProvider pushTokenProvider)
{
	private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

	public async Task<LoginOutcome> LoginAsync(string username, string password, bool forcedIn = false)
	{
		if (string.IsNullOrEmpty(Global.NotificationToken))
		{
			try { Global.NotificationToken = await pushTokenProvider.GetTokenAsync(); }
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Push token error: {ex}"); }
		}

		Global.LoginName = username;
		Preferences.Set("LoginName", username);

		var data = new LoginRequest
		{
			Username = username,
			Password = password,
			HandsetID = Global.HandsetID,
			PushUri = Global.NotificationToken ?? string.Empty,
			ForcedIn = forcedIn,
			AppVersion = AppInfo.Current.VersionString,
			DeviceInfo = BuildDeviceInfo(),
			LoginID = Global.DeviceID,
			Battery = GetBatteryValue()
		};

		try
		{
			using var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip };
			using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(90) };
			client.DefaultRequestHeaders.Accept.Add(new("application/json"));

			using var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
			using var response = await client.PostAsync(Global.ServerBaseUri + "api/Auth/login", content);

			if (!response.IsSuccessStatusCode)
				return new LoginOutcome(false, response.ReasonPhrase);

			var body = await response.Content.ReadAsStringAsync();
			var rbase = JsonSerializer.Deserialize<ResultBase>(body, JsonOptions);
			if (rbase is null || rbase.status != 0)
				return new LoginOutcome(false, rbase?.message ?? "Login failed.");

			var result = JsonSerializer.Deserialize<UserLoginResult>(body, JsonOptions);
			if (result is null || string.IsNullOrEmpty(result.Token))
				return new LoginOutcome(false, "Login failed.");

			Global.Token = result.Token;
			Global.LoginResult = result;
			Global.LastLoginTime = DateTime.Now;
			return new LoginOutcome(true, null);
		}
		catch (Exception ex)
		{
			return new LoginOutcome(false, ex.Message);
		}
	}

	private static int GetBatteryValue()
	{
		var level = Battery.Default.ChargeLevel; // 0.0 to 1.0
		var charging = Battery.Default.State == BatteryState.Charging ? 1 : 0;
		return (int)(level * 100 + charging * 100);
	}

	private static string BuildDeviceInfo() =>
		$"{DeviceInfo.Current.Manufacturer},{DeviceInfo.Current.Model},,v{DeviceInfo.Current.VersionString},Language:{System.Globalization.CultureInfo.CurrentUICulture.Name}:";
}
