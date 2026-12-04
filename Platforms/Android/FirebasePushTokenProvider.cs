using Android.Gms.Tasks;
using Firebase;
using Firebase.Messaging;
using SMARTrackM.Services;

namespace SMARTrackM;

public class FirebasePushTokenProvider : Java.Lang.Object, IPushTokenProvider, IOnCompleteListener
{
	private TaskCompletionSource<string>? _tcs;

	public Task<string> GetTokenAsync()
	{
		_tcs = new TaskCompletionSource<string>();
		try
		{
			var context = Android.App.Application.Context;
			if (FirebaseApp.InitializeApp(context) is null)
				return Task.FromResult(string.Empty);

			FirebaseMessaging.Instance.GetToken().AddOnCompleteListener(this);
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Firebase error: {ex}");
			_tcs.TrySetResult(string.Empty);
		}
		return _tcs.Task;
	}

	public void OnComplete(Android.Gms.Tasks.Task task)
	{
		_tcs?.TrySetResult(task.IsSuccessful ? task.Result?.ToString() ?? string.Empty : string.Empty);
	}
}
