using System;
using System.IO;
using UnityEngine;

// Token: 0x020000A9 RID: 169
public static class LocalizationRuntime
{
	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060004EB RID: 1259 RVA: 0x000169CF File Offset: 0x00014BCF
	public static SheetSO Sheet
	{
		get
		{
			LocalizationRuntime.EnsureLoaded();
			return LocalizationRuntime._sheet;
		}
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x000169DB File Offset: 0x00014BDB
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
		LocalizationRuntime.EnsureLoaded();
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x000169E4 File Offset: 0x00014BE4
	private static void EnsureLoaded()
	{
		if (!LocalizationRuntime.SupportsLooseFiles())
		{
			return;
		}
		if (LocalizationRuntime._sheet != null)
		{
			return;
		}
		LocalizationRuntime._sheet = Resources.Load<SheetSO>("Sheet_Translations");
		if (LocalizationRuntime._sheet == null)
		{
			Debug.LogError("[Localization] Could not load 'Sheet_Translations'.");
			return;
		}
		string text = Path.Combine(Application.streamingAssetsPath, "Translations.csv");
		if (!File.Exists(text))
		{
			return;
		}
		if (LocalizationRuntime._cachedCsv == null)
		{
			try
			{
				LocalizationRuntime._cachedCsv = File.ReadAllText(text);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[Localization] Could not read '" + text + "': " + ex.Message);
				return;
			}
		}
		string text2;
		if (LocalizationRuntime._sheet.TryReplaceFromCsv(LocalizationRuntime._cachedCsv, out text2))
		{
			Debug.Log(string.Concat(new string[] { "[Localization] Loaded player translations from '", text, "' (", text2, ")." }));
			return;
		}
		Debug.LogWarning("[Localization] '" + text + "' is not a usable translations file; using built-in translations.");
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x00016AE4 File Offset: 0x00014CE4
	public static bool TryLoadFromFile(SheetSO sheet, string path, out string summary)
	{
		summary = null;
		if (sheet == null || string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return false;
		}
		string text;
		try
		{
			text = File.ReadAllText(path);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[Localization] Could not read '" + path + "': " + ex.Message);
			return false;
		}
		bool flag;
		try
		{
			flag = sheet.TryReplaceFromCsv(text, out summary);
		}
		catch (Exception ex2)
		{
			Debug.LogWarning("[Localization] Failed to parse '" + path + "': " + ex2.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00016B84 File Offset: 0x00014D84
	public static bool SupportsLooseFiles()
	{
		RuntimePlatform platform = Application.platform;
		return platform - RuntimePlatform.OSXPlayer <= 1 || platform == RuntimePlatform.LinuxPlayer;
	}

	// Token: 0x04000414 RID: 1044
	public const string TranslationsFileName = "Translations.csv";

	// Token: 0x04000415 RID: 1045
	private static SheetSO _sheet;

	// Token: 0x04000416 RID: 1046
	private static string _cachedCsv;
}
