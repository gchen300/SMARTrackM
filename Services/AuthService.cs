using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SMARTrackM.Models;

namespace SMARTrackM.Services;

public class AuthService
{
	static readonly HttpClient Http = CreateClient();

	static HttpClient CreateClient()
	{
		var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip };
		var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(90) };
		client.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-8"));
		client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		return client;
	}

	public async Task<LoginStatus> LoginAsync(string empID, bool forcedIn = false)
	{
		try
		{
			var request = new LoginRequest
			{
				Username = empID,
				Password = "EMPLOYEE_CARD_SCAN",
				HandsetID = Session.HandsetID,
				PushUri = Session.PushToken,
				LoginID = Session.DeviceID,
				ForcedIn = forcedIn,
				AppVersion = AppInfo.Current.VersionString,
				// charge level 0-100, plus 100 when charging
				Battery = (int)(Battery.Default.ChargeLevel * 100)
					+ (Battery.Default.State == BatteryState.Charging ? 100 : 0)
			};

			using var response = await Http.PostAsJsonAsync(Session.ServerBaseUri + "api/agentlogin", request);
			if (!response.IsSuccessStatusCode)
			{
				Session.ErrorMessage = $"Server returned {(int)response.StatusCode}";
				return LoginStatus.HttpError;
			}

			var result = await response.Content.ReadFromJsonAsync<UserLoginResult>();
			if (result is not null && !string.IsNullOrEmpty(result.Token))
			{
				Session.Token = result.Token;
				Session.LoginResult = result;
				Session.LastCategoryID = result.LastCategoryID;
				Session.LastEquipmentID = result.LastTruckID;
				Session.LastLoginTime = DateTime.Now;
				Session.LastLoginName = empID;
				Session.ErrorMessage = string.Empty;
				return LoginStatus.Success;
			}

			Session.ErrorMessage = result?.Message ?? "Login failed";
			Session.LastLoginName = string.Empty;
			return LoginStatus.Rejected;
		}
		catch (Exception ex)
		{
			Session.ErrorMessage = ex.Message;
			return LoginStatus.Exception;
		}
	}
}
