using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000091 RID: 145
public class HUD_WeaponSelect_SlotContainer : MonoBehaviour
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000474 RID: 1140 RVA: 0x000158B1 File Offset: 0x00013AB1
	// (set) Token: 0x06000475 RID: 1141 RVA: 0x000158B9 File Offset: 0x00013AB9
	public List<HUD_WeaponSelect_Slot> heldSlots { get; private set; } = new List<HUD_WeaponSelect_Slot>();

	// Token: 0x06000476 RID: 1142 RVA: 0x000158C4 File Offset: 0x00013AC4
	public void SetIconFromIndex(int index)
	{
		if (index < 0 || index >= this._keyIcons.Count)
		{
			Debug.LogError(string.Format("Index {0} is out of bounds for key icons list.", index));
			return;
		}
		this._icon.sprite = this._keyIcons[index];
		this._icon.enabled = this._keyIcons[index] != null;
		this._icon.transform.SetAsLastSibling();
	}

	// Token: 0x040003BA RID: 954
	[SerializeField]
	private Image _icon;

	// Token: 0x040003BB RID: 955
	[SerializeField]
	private List<Sprite> _keyIcons;
}
