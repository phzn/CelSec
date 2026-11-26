using System;
using QuickLog;
using UnityEngine;

// Token: 0x02000122 RID: 290
public class StatPopupComponent : MonoBehaviour, ILoggable
{
	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060007CB RID: 1995 RVA: 0x00021854 File Offset: 0x0001FA54
	// (set) Token: 0x060007CC RID: 1996 RVA: 0x0002185C File Offset: 0x0001FA5C
	public bool debugMessages { get; private set; }

	// Token: 0x060007CD RID: 1997 RVA: 0x00021868 File Offset: 0x0001FA68
	public void QueuePopup(Sprite icon)
	{
		this.Log(icon.name, "QueuePopup");
		if (this._currentPopup == null)
		{
			this.Log("Instantiating popup", "QueuePopup");
			GameObject gameObject = Object.Instantiate<GameObject>(this._statPopupPrefab, this._popUpOrigin.position, Quaternion.identity);
			this._currentPopup = gameObject.GetComponent<StatPopup>();
			this._currentPopup.SetPosition(this._popUpOrigin.position);
		}
		this._currentPopup.AddIcon(icon);
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x000218F0 File Offset: 0x0001FAF0
	private void LateUpdate()
	{
		if (this._currentPopup != null)
		{
			this.Log("Playing popup", "LateUpdate");
			this._currentPopup.Play();
			this._currentPopup = null;
		}
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00021922 File Offset: 0x0001FB22
	private void OnDestroy()
	{
		Object.Destroy((this._currentPopup != null) ? this._currentPopup.gameObject : null);
	}

	// Token: 0x04000698 RID: 1688
	[SerializeField]
	private GameObject _statPopupPrefab;

	// Token: 0x04000699 RID: 1689
	[SerializeField]
	private Transform _popUpOrigin;

	// Token: 0x0400069B RID: 1691
	private StatPopup _currentPopup;
}
