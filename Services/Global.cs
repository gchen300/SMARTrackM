using SMARTrackM.Models;

namespace SMARTrackM.Services;

public static class Global
{
	public static string ServerBaseUri { get; set; } =
		Preferences.Get("ServerBaseUri", "https://sys1.delta-smartrack.com/webapi/");

	// Both stay empty on the first login; the server assigns them later.
	public static string HandsetID { get; set; } = string.Empty;
	public static string DeviceID { get; set; } = string.Empty;

	public static string NotificationToken { get; set; } = string.Empty;
	public static string Token { get; set; } = string.Empty;
	public static string LoginName { get; set; } = string.Empty;
	public static UserLoginResult? LoginResult { get; set; }
	public static DateTime LastLoginTime { get; set; }
}
