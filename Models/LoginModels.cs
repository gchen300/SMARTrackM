namespace SMARTrackM.Models;

public class LoginRequest
{
	public string Username { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;
	public string HandsetID { get; set; } = string.Empty;
	public string PushUri { get; set; } = string.Empty;
	public string LoginID { get; set; } = string.Empty;
	public bool ForcedIn { get; set; }
	public string AppVersion { get; set; } = string.Empty;
	public int Battery { get; set; }
}

public class UserLoginResult
{
	public string? Token { get; set; }
	public string? Message { get; set; }
	public int LastCategoryID { get; set; }
	public int LastTruckID { get; set; }
}

public enum LoginStatus
{
	Success = 0,
	Rejected = 1,
	HttpError = 2,
	Exception = 4
}
