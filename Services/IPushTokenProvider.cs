namespace SMARTrackM.Services;

public interface IPushTokenProvider
{
	Task<string> GetTokenAsync();
}

public class NullPushTokenProvider : IPushTokenProvider
{
	public Task<string> GetTokenAsync() => Task.FromResult(string.Empty);
}
