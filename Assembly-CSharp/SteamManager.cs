using System;
using System.IO;
using Steamworks;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200017D RID: 381
public static class SteamManager
{
	// Token: 0x1700017C RID: 380
	// (get) Token: 0x060009F2 RID: 2546 RVA: 0x0002974A File Offset: 0x0002794A
	// (set) Token: 0x060009F3 RID: 2547 RVA: 0x00029751 File Offset: 0x00027951
	public static bool IsSteamEnabled { get; private set; }

	// Token: 0x060009F4 RID: 2548 RVA: 0x0002975C File Offset: 0x0002795C
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Initialize()
	{
		string text = Path.Combine(Application.streamingAssetsPath, "steam_appid.txt");
		SteamManager.IsSteamEnabled = Application.isEditor || File.Exists(text);
		SteamManager.PublishDistributionFlag();
		if (!SteamManager.IsSteamEnabled)
		{
			return;
		}
		try
		{
			SteamClient.Init(4651080U, true);
			Debug.Log(string.Format("[Steam] Initialized successfully for App ID: {0}", 4651080U));
			GameObject gameObject = new GameObject("SteamBackgroundWorker");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			gameObject.AddComponent<SteamManager.SteamBackgroundWorker>();
		}
		catch (Exception ex)
		{
			Debug.Log("[Steam] Failed to initialize: " + ex.Message + ". You probably simply need to launch steam.");
		}
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x00029810 File Offset: 0x00027A10
	private static void PublishDistributionFlag()
	{
		BoolSO boolSO = Resources.Load<BoolSO>("Bool_IsSteamBuild");
		if (boolSO == null)
		{
			Debug.LogWarning("[Steam] No 'Bool_IsSteamBuild' BoolSO found in Resources; Steam-only UI will stay hidden.");
			return;
		}
		boolSO.value = SteamManager.IsSteamEnabled;
	}

	// Token: 0x04000880 RID: 2176
	private const uint AppId = 4651080U;

	// Token: 0x04000881 RID: 2177
	private const string AppIdFileName = "steam_appid.txt";

	// Token: 0x04000882 RID: 2178
	private const string DistributionBoolResourcePath = "Bool_IsSteamBuild";

	// Token: 0x02000286 RID: 646
	private class SteamBackgroundWorker : MonoBehaviour
	{
		// Token: 0x06000DE0 RID: 3552 RVA: 0x000329C7 File Offset: 0x00030BC7
		private void Update()
		{
			if (SteamClient.IsValid)
			{
				SteamClient.RunCallbacks();
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x000329D5 File Offset: 0x00030BD5
		private void OnApplicationQuit()
		{
			if (SteamClient.IsValid)
			{
				SteamClient.Shutdown();
				Debug.Log("[Steam] Shut down successfully.");
			}
		}
	}
}
