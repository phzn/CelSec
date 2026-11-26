using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200012A RID: 298
[RequireComponent(typeof(TextMeshProUGUI))]
public class TextMeshProUGUI_Localized : MonoBehaviour, ITranslatable
{
	// Token: 0x17000141 RID: 321
	// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00021FB6 File Offset: 0x000201B6
	// (set) Token: 0x060007F9 RID: 2041 RVA: 0x00021FBE File Offset: 0x000201BE
	public string context { get; private set; }

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x060007FA RID: 2042 RVA: 0x00021FC7 File Offset: 0x000201C7
	public string originalText
	{
		get
		{
			if (!string.IsNullOrEmpty(this._originalText))
			{
				return this._originalText;
			}
			return this._textMeshProUGUI.text;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x060007FB RID: 2043 RVA: 0x00021FE8 File Offset: 0x000201E8
	public string translatedText
	{
		get
		{
			SheetSO sheetSO = LocalizationRuntime.Sheet;
			if (sheetSO == null)
			{
				sheetSO = this._translationsSheet;
			}
			string text;
			if (sheetSO != null && this._currentLanguage != null && sheetSO.TryGet<string>(this.context, this._currentLanguage.value, out text) && !string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return this.originalText;
		}
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x0002204D File Offset: 0x0002024D
	private void Awake()
	{
		if (this._textMeshProUGUI == null)
		{
			this._textMeshProUGUI = base.GetComponent<TextMeshProUGUI>();
		}
		if (this._textMeshProUGUI != null)
		{
			this._originalText = this._textMeshProUGUI.text;
		}
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00022088 File Offset: 0x00020288
	private void OnValidate()
	{
		if (this._textMeshProUGUI == null)
		{
			this._textMeshProUGUI = base.GetComponent<TextMeshProUGUI>();
		}
		if (this._translationsSheet == null)
		{
			this._translationsSheet = Resources.Load<SheetSO>("Sheet_Translations");
		}
		if (this._currentLanguage == null)
		{
			this._currentLanguage = Resources.Load<StringSO>("Settings/String_Setting_Language");
		}
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x000220EB File Offset: 0x000202EB
	private void OnEnable()
	{
		if (this._currentLanguage != null)
		{
			this._currentLanguage.OnChange_Register(new Action<string>(this.TranslateTextToLanguage), true);
		}
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x00022113 File Offset: 0x00020313
	private void OnDisable()
	{
		if (this._currentLanguage != null)
		{
			this._currentLanguage.OnChange_Unregister(new Action<string>(this.TranslateTextToLanguage));
		}
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x0002213A File Offset: 0x0002033A
	private void TranslateTextToLanguage(string newLanguage)
	{
		if (this._textMeshProUGUI == null)
		{
			this._textMeshProUGUI = base.GetComponent<TextMeshProUGUI>();
		}
		if (this._textMeshProUGUI != null)
		{
			this._textMeshProUGUI.text = this.translatedText;
		}
	}

	// Token: 0x040006B8 RID: 1720
	[SerializeField]
	private TextMeshProUGUI _textMeshProUGUI;

	// Token: 0x040006B9 RID: 1721
	[SerializeField]
	private SheetSO _translationsSheet;

	// Token: 0x040006BA RID: 1722
	[SerializeField]
	private StringSO _currentLanguage;

	// Token: 0x040006BB RID: 1723
	private string _originalText;
}
