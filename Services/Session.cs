using SMARTrackM.Models;

namespace SMARTrackM.Services;

public static class Session
{
	public static string ServerBaseUri
	{
		get => Preferences.Get(nameof(ServerBaseUri), "https://sys2.delta-smartrack.com/webapi/");
		set => Preferences.Set(nameof(ServerBaseUri), value.EndsWith('/') ? value : value + "/");
	}

	public static string HandsetID
	{
		get => Preferences.Get(nameof(HandsetID), string.Empty);
		set => Preferences.Set(nameof(HandsetID), value);
	}

	public static string PushToken { get; set; } = string.Empty;

	public static string DeviceID
	{
		get
		{
			var id = Preferences.Get(nameof(DeviceID), string.Empty);
			if (id.Length == 0)
			{
				id = Guid.NewGuid().ToString("N");
				Preferences.Set(nameof(DeviceID), id);
			}
			return id;
		}
	}

	public static string? Token { get; set; }
	public static UserLoginResult? LoginResult { get; set; }
	public static int LastCategoryID { get; set; }
	public static int LastEquipmentID { get; set; }
	public static DateTime LastLoginTime { get; set; }
	public static string LastLoginName { get; set; } = string.Empty;
	public static string ErrorMessage { get; set; } = string.Empty;
}
