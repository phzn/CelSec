using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x0200005B RID: 91
public sealed class UI_NewRunDifficulty : MonoBehaviour
{
	// Token: 0x1700006A RID: 106
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000E7FE File Offset: 0x0000C9FE
	private DifficultyManager Manager
	{
		get
		{
			return DifficultyManager.Instance;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000E805 File Offset: 0x0000CA05
	private MenuController Menu
	{
		get
		{
			return base.GetComponentInParent<MenuController>();
		}
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000E810 File Offset: 0x0000CA10
	private void OnEnable()
	{
		this._starting = false;
		if (this._error != null)
		{
			this._error.SetActive(false);
		}
		this.ShowSummary(DifficultyMode.Normal);
		if (this._normal != null)
		{
			this._normal.onClick.RemoveListener(new UnityAction(this.ChooseNormal));
			this._normal.onClick.AddListener(new UnityAction(this.ChooseNormal));
		}
		if (this._hard != null)
		{
			this._hard.onClick.RemoveListener(new UnityAction(this.ChooseHard));
			this._hard.onClick.AddListener(new UnityAction(this.ChooseHard));
		}
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0000E8D4 File Offset: 0x0000CAD4
	private void OnDisable()
	{
		if (this._normal != null)
		{
			this._normal.onClick.RemoveListener(new UnityAction(this.ChooseNormal));
		}
		if (this._hard != null)
		{
			this._hard.onClick.RemoveListener(new UnityAction(this.ChooseHard));
		}
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0000E935 File Offset: 0x0000CB35
	public void ShowSummary(DifficultyMode mode)
	{
		if (this._normalSummary != null)
		{
			this._normalSummary.SetActive(mode != DifficultyMode.Hard);
		}
		if (this._hardSummary != null)
		{
			this._hardSummary.SetActive(mode == DifficultyMode.Hard);
		}
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0000E974 File Offset: 0x0000CB74
	public void SelectNormal(BaseEventData _)
	{
		this.ShowSummary(DifficultyMode.Normal);
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0000E97D File Offset: 0x0000CB7D
	public void SelectHard(BaseEventData _)
	{
		this.ShowSummary(DifficultyMode.Hard);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0000E986 File Offset: 0x0000CB86
	public void ChooseNormal()
	{
		this.StartWith(DifficultyMode.Normal);
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0000E98F File Offset: 0x0000CB8F
	public void ChooseHard()
	{
		this.StartWith(DifficultyMode.Hard);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0000E998 File Offset: 0x0000CB98
	private void StartWith(DifficultyMode mode)
	{
		if (this._starting || this.Manager == null)
		{
			return;
		}
		if (!this.Manager.BeginNewRun(mode))
		{
			if (this._error != null)
			{
				this._error.SetActive(true);
			}
			Debug.LogWarning(this.Manager.LastError, this);
			return;
		}
		this._starting = true;
		if (this._normal != null)
		{
			this._normal.interactable = false;
		}
		if (this._hard != null)
		{
			this._hard.interactable = false;
		}
		if (this.Menu != null)
		{
			this.Menu.PopPage();
		}
		if (this._transition != null)
		{
			this._transition.Transition(this._savedScene);
		}
	}

	// Token: 0x04000269 RID: 617
	[SerializeField]
	private GameObject _normalSummary;

	// Token: 0x0400026A RID: 618
	[SerializeField]
	private GameObject _hardSummary;

	// Token: 0x0400026B RID: 619
	[SerializeField]
	private GameObject _error;

	// Token: 0x0400026C RID: 620
	[SerializeField]
	private Button _normal;

	// Token: 0x0400026D RID: 621
	[SerializeField]
	private Button _hard;

	// Token: 0x0400026E RID: 622
	[SerializeField]
	private SceneTransition _transition;

	// Token: 0x0400026F RID: 623
	[SerializeField]
	private SceneSO _savedScene;

	// Token: 0x04000270 RID: 624
	private bool _starting;
}
