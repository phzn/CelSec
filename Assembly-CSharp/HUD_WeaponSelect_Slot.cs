using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000090 RID: 144
public class HUD_WeaponSelect_Slot : MonoBehaviour
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x0600046F RID: 1135 RVA: 0x00015870 File Offset: 0x00013A70
	// (set) Token: 0x06000470 RID: 1136 RVA: 0x00015878 File Offset: 0x00013A78
	public Weapon weapon { get; private set; }

	// Token: 0x06000471 RID: 1137 RVA: 0x00015881 File Offset: 0x00013A81
	public void Initialize(Weapon weapon)
	{
		this._icon.sprite = weapon.icon;
		this.weapon = weapon;
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x0001589B File Offset: 0x00013A9B
	public void SetIsEquipped(bool isEquipped)
	{
		this._equippedGraphics.SetActive(isEquipped);
	}

	// Token: 0x040003B7 RID: 951
	[SerializeField]
	private Image _icon;

	// Token: 0x040003B8 RID: 952
	[SerializeField]
	private GameObject _equippedGraphics;
}
