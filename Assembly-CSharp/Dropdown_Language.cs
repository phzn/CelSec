using System;
using System.Linq;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using WorkflowSO;

// Token: 0x0200005C RID: 92
public class Dropdown_Language : MonoBehaviour
{
	// Token: 0x060002C3 RID: 707 RVA: 0x0000EA71 File Offset: 0x0000CC71
	private void OnValidate()
	{
		if (this._dropdown == null)
		{
			this._dropdown = base.GetComponent<TMP_Dropdown>();
		}
		this.RebuildOptions();
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0000EA94 File Offset: 0x0000CC94
	private void OnEnable()
	{
		if (this._dropdown == null)
		{
			this._dropdown = base.GetComponent<TMP_Dropdown>();
		}
		this.RebuildOptions();
		this.ResizeTemplateToFitAllOptions();
		string text = ((this._selectedLanguageSO != null) ? this._selectedLanguageSO.value : null);
		int num;
		if (text != null)
		{
			num = this._dropdown.options.Select<TMP_Dropdown.OptionData, string>((TMP_Dropdown.OptionData option) => option.text.ToLowerInvariant()).ToList<string>().IndexOf(text.ToLowerInvariant());
		}
		else
		{
			num = -1;
		}
		int num2 = num;
		if (num2 == -1)
		{
			num2 = this.FallBackToEnglish(text);
		}
		if (num2 >= 0)
		{
			this._dropdown.value = num2;
		}
		this._dropdown.RefreshShownValue();
		this._dropdown.onValueChanged.AddListener(new UnityAction<int>(this.SetStringSOValue));
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0000EB6D File Offset: 0x0000CD6D
	private void OnDisable()
	{
		this._dropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.SetStringSOValue));
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0000EB8C File Offset: 0x0000CD8C
	private void RebuildOptions()
	{
		SheetSO sheetSO = LocalizationRuntime.Sheet;
		if (sheetSO == null)
		{
			sheetSO = this._translations;
		}
		if (this._dropdown == null || sheetSO == null)
		{
			return;
		}
		this._dropdown.ClearOptions();
		foreach (string text in from x in sheetSO.GetHeaders<string>()
			select x.Value into x
			where x != "GUID"
			where x != "Context"
			where !string.IsNullOrWhiteSpace(x)
			select x)
		{
			this._dropdown.options.Add(new TMP_Dropdown.OptionData(text));
		}
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0000ECB4 File Offset: 0x0000CEB4
	private void ResizeTemplateToFitAllOptions()
	{
		if (this._dropdown == null || this._dropdown.template == null || this._dropdown.options.Count == 0)
		{
			return;
		}
		RectTransform template = this._dropdown.template;
		RectTransform rectTransform = template.Find("Viewport/Content") as RectTransform;
		RectTransform rectTransform2 = ((rectTransform != null) ? (rectTransform.Find("Item") as RectTransform) : null);
		float num = ((rectTransform2 != null && rectTransform2.rect.height > 0f) ? rectTransform2.rect.height : ((rectTransform != null && rectTransform.rect.height > 0f) ? rectTransform.rect.height : 30f));
		template.sizeDelta = new Vector2(template.sizeDelta.x, (float)this._dropdown.options.Count * num);
		template.pivot = new Vector2(0.5f, 1f);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0000EDD0 File Offset: 0x0000CFD0
	private int FallBackToEnglish(string requested)
	{
		int num = this._dropdown.options.FindIndex((TMP_Dropdown.OptionData option) => string.Equals(option.text, "English", StringComparison.OrdinalIgnoreCase));
		if (num < 0 && this._dropdown.options.Count > 0)
		{
			num = 0;
		}
		if (num >= 0)
		{
			string text = this._dropdown.options[num].text;
			if (this._selectedLanguageSO != null)
			{
				this._selectedLanguageSO.value = text;
			}
			Debug.LogWarning(string.Concat(new string[] { "'", base.name, "' has no option for language '", requested, "'; falling back to '", text, "'." }), this);
		}
		return num;
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0000EEA0 File Offset: 0x0000D0A0
	private void SetStringSOValue(int dropdownIndex)
	{
		this._selectedLanguageSO.value = this._dropdown.options[dropdownIndex].text;
		if (this._debugMessages)
		{
			Debug.Log(string.Concat(new string[]
			{
				"'",
				this._selectedLanguageSO.name,
				"' set to: '",
				this._selectedLanguageSO.value,
				"'"
			}), this);
		}
	}

	// Token: 0x04000271 RID: 625
	private const string EnglishHeader = "English";

	// Token: 0x04000272 RID: 626
	[SerializeField]
	private StringSO _selectedLanguageSO;

	// Token: 0x04000273 RID: 627
	[SerializeField]
	private bool _debugMessages;

	// Token: 0x04000274 RID: 628
	[SerializeField]
	[HideInInspector]
	private TMP_Dropdown _dropdown;

	// Token: 0x04000275 RID: 629
	[SerializeField]
	private SheetSO _translations;
}
