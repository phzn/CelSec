using System;
using QuickLog;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200013F RID: 319
public class UI_VirginRunIndicator : MonoBehaviour, ILoggable
{
	// Token: 0x17000153 RID: 339
	// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00024411 File Offset: 0x00022611
	// (set) Token: 0x060008AA RID: 2218 RVA: 0x00024419 File Offset: 0x00022619
	public bool debugMessages { get; private set; }

	// Token: 0x060008AB RID: 2219 RVA: 0x00024422 File Offset: 0x00022622
	private void OnEnable()
	{
		this.Refresh();
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0002442C File Offset: 0x0002262C
	public void Refresh()
	{
		if (this._icon == null)
		{
			this.LogWarning("No icon Image assigned; skipping virgin-run indicator refresh.", "Refresh");
			return;
		}
		bool flag = this._save != null && this._save.GetBool("VirginRun_Violated", false);
		Sprite sprite = (flag ? this._grabbedSprite : this._notGrabbedSprite);
		this._icon.sprite = sprite;
		this._icon.color = (flag ? this._grabbedColor : this._notGrabbedColor);
		this._icon.enabled = sprite != null;
		this.Log(flag ? "Player has been grabbed; showing the grabbed badge." : "Player has not been grabbed; showing the clean badge.", "Refresh");
	}

	// Token: 0x0400073B RID: 1851
	[SerializeField]
	private SaveSO _save;

	// Token: 0x0400073C RID: 1852
	[Space]
	[SerializeField]
	private Image _icon;

	// Token: 0x0400073D RID: 1853
	[SerializeField]
	private Sprite _notGrabbedSprite;

	// Token: 0x0400073E RID: 1854
	[SerializeField]
	private Sprite _grabbedSprite;

	// Token: 0x0400073F RID: 1855
	[Space]
	[SerializeField]
	private Color _notGrabbedColor = Color.white;

	// Token: 0x04000740 RID: 1856
	[SerializeField]
	private Color _grabbedColor = Color.white;
}
