using System;
using System.IO;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000155 RID: 341
public class DefaultLanguageManager : MonoBehaviour
{
	// Token: 0x0600093C RID: 2364 RVA: 0x00025E2C File Offset: 0x0002402C
	private void Awake()
	{
		if (PlayerPrefs.HasKey(this._playerPrefsKey))
		{
			return;
		}
		string text = Path.Combine(Application.streamingAssetsPath, this._fileName);
		if (File.Exists(text))
		{
			try
			{
				string text2 = File.ReadAllText(text).Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					Debug.Log(string.Concat(new string[] { "[DefaultLanguageManager] Initial run detected. Reading '", this._fileName, "' -> Setting language to: '", text2, "'" }));
					this._currentLanguage.value = text2;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[DefaultLanguageManager] Error reading '" + this._fileName + "': " + ex.Message);
			}
		}
	}

	// Token: 0x040007AE RID: 1966
	[Header("Configuration")]
	[SerializeField]
	private StringSO _currentLanguage;

	// Token: 0x040007AF RID: 1967
	[SerializeField]
	private string _fileName = "DefaultLanguage";

	// Token: 0x040007B0 RID: 1968
	[SerializeField]
	private string _playerPrefsKey = "Setting_Language";
}
