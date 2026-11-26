using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E8 RID: 232
public class RoomToggler : MonoBehaviour
{
	// Token: 0x06000698 RID: 1688 RVA: 0x0001D2C1 File Offset: 0x0001B4C1
	private void Awake()
	{
		this._lockedGO.SetActive(true);
		this._unlockedGO.SetActive(false);
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x0001D2DC File Offset: 0x0001B4DC
	private void OnEnable()
	{
		foreach (GameObject gameObject in this._doorsThatUnlock)
		{
			gameObject.GetComponent<Purchaseable>().OnPurchase += this.ToggleGOs;
		}
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0001D340 File Offset: 0x0001B540
	private void OnDisable()
	{
		foreach (GameObject gameObject in this._doorsThatUnlock)
		{
			gameObject.GetComponent<Purchaseable>().OnPurchase -= this.ToggleGOs;
		}
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0001D3A4 File Offset: 0x0001B5A4
	private void ToggleGOs()
	{
		this._unlockedGO.SetActive(true);
		this._lockedGO.SetActive(false);
	}

	// Token: 0x04000598 RID: 1432
	[SerializeField]
	private List<GameObject> _doorsThatUnlock;

	// Token: 0x04000599 RID: 1433
	[SerializeField]
	private GameObject _lockedGO;

	// Token: 0x0400059A RID: 1434
	[SerializeField]
	private GameObject _unlockedGO;
}
