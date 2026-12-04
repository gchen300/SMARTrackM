namespace SMARTrackM.Models;

public class LoginRequest
{
	public string Username { get; set; } = null!;
	public string Password { get; set; } = null!;
	public string LoginID { get; set; } = null!;
	public bool ForcedIn { get; set; }
	public string? HandsetID { get; set; }
	public string? AppVersion { get; set; }
	public string? PushUri { get; set; }
	public string? DeviceInfo { get; set; }
	public int? Battery { get; set; }
}

public class ResultBase
{
	public int status { get; set; }
	public string? message { get; set; }
	public string? type { get; set; }
}

public class UserLoginResult : ResultBase
{
	public string? Token { get; set; }
	public int UserStationID { get; set; }
	public string? StationName { get; set; }
	public int WebUserID { get; set; }
	public string? UserName { get; set; }
	public string? FullName { get; set; }
	public string? UserRole { get; set; }
	public string? RunningRole { get; set; }
	public string? SiteID { get; set; }
	public int LastCategoryID { get; set; }
	public int LastTruckID { get; set; }
	public List<int>? Concourses { get; set; }
	public string? CksStationInfo { get; set; }
}
