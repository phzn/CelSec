using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using WorkflowSO;

// Token: 0x02000058 RID: 88
public sealed class UI_DifficultySettings : MonoBehaviour
{
	// Token: 0x17000067 RID: 103
	// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000E363 File Offset: 0x0000C563
	private DifficultyManager Manager
	{
		get
		{
			return DifficultyManager.Instance;
		}
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0000E36C File Offset: 0x0000C56C
	private void OnEnable()
	{
		if (this._dropdown != null)
		{
			this._dropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.OnValueChanged));
			this._dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnValueChanged));
		}
		if (this._language == null)
		{
			this._language = Resources.Load<StringSO>("Settings/String_Setting_Language");
		}
		if (this._language != null)
		{
			this._language.OnChange_Register(new Action<string>(this.OnLanguageChanged), false);
		}
		this.Refresh();
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x0000E40C File Offset: 0x0000C60C
	private void OnDisable()
	{
		if (this._dropdown != null)
		{
			this._dropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.OnValueChanged));
		}
		if (this._language != null)
		{
			this._language.OnChange_Unregister(new Action<string>(this.OnLanguageChanged));
		}
	}

	// Token: 0x060002AA RID: 682 RVA: 0x0000E468 File Offset: 0x0000C668
	private void OnLanguageChanged(string _)
	{
		this.Refresh();
	}

	// Token: 0x060002AB RID: 683 RVA: 0x0000E470 File Offset: 0x0000C670
	private void Update()
	{
		if (!this._busy)
		{
			this.SyncSelectionToManager();
		}
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0000E480 File Offset: 0x0000C680
	public void Refresh()
	{
		DifficultyManager manager = this.Manager;
		bool flag = manager != null && manager.HasSave;
		if (this._row != null)
		{
			this._row.SetActive(flag);
		}
		if (flag && this._dropdown != null)
		{
			this._busy = true;
			this._dropdown.ClearOptions();
			this._dropdown.options.Add(new TMP_Dropdown.OptionData(DifficultyText.Get("Label for the Normal difficulty option", "Normal")));
			this._dropdown.options.Add(new TMP_Dropdown.OptionData(DifficultyText.Get("Label for the Hard difficulty option", "Hard")));
			this._dropdown.interactable = true;
			this._dropdown.SetValueWithoutNotify((manager.Current == DifficultyMode.Hard) ? 1 : 0);
			this._dropdown.RefreshShownValue();
			this._busy = false;
		}
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000E568 File Offset: 0x0000C768
	private void SyncSelectionToManager()
	{
		if (this._dropdown == null)
		{
			return;
		}
		DifficultyManager manager = this.Manager;
		bool flag = manager != null && manager.HasSave;
		if (this._row != null && this._row.activeSelf != flag)
		{
			this.Refresh();
			return;
		}
		if (!flag)
		{
			return;
		}
		int num = ((manager.Current == DifficultyMode.Hard) ? 1 : 0);
		if (this._dropdown.value != num)
		{
			this._busy = true;
			this._dropdown.SetValueWithoutNotify(num);
			this._dropdown.RefreshShownValue();
			this._busy = false;
		}
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0000E608 File Offset: 0x0000C808
	private void OnValueChanged(int index)
	{
		if (this._busy)
		{
			return;
		}
		DifficultyManager manager = this.Manager;
		if (manager == null)
		{
			return;
		}
		DifficultyMode difficultyMode = ((index == 1) ? DifficultyMode.Hard : DifficultyMode.Normal);
		if (!manager.ChangeMode(difficultyMode, true))
		{
			this.Revert();
			Debug.LogWarning(manager.LastError, this);
			return;
		}
		this.SyncSelectionToManager();
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0000E65C File Offset: 0x0000C85C
	private void Revert()
	{
		DifficultyManager manager = this.Manager;
		this._busy = true;
		this._dropdown.SetValueWithoutNotify((manager != null && manager.Current == DifficultyMode.Hard) ? 1 : 0);
		this._dropdown.RefreshShownValue();
		this._busy = false;
	}

	// Token: 0x0400025B RID: 603
	[SerializeField]
	private TMP_Dropdown _dropdown;

	// Token: 0x0400025C RID: 604
	[SerializeField]
	private GameObject _row;

	// Token: 0x0400025D RID: 605
	private bool _busy;

	// Token: 0x0400025E RID: 606
	private StringSO _language;
}
