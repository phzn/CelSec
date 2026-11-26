using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x0200008D RID: 141
public class HUD_Inventory : MonoBehaviour
{
	// Token: 0x06000451 RID: 1105 RVA: 0x000148A4 File Offset: 0x00012AA4
	private void Update()
	{
		if (!(this._currentWeapon.value != null))
		{
			this._weaponSlotImages[0].enabled = false;
			this._canvas.gameObject.SetActive(false);
			return;
		}
		StringSO weaponId = this._currentWeapon.value.Entity().id;
		GunSpriteToEntityTagStringSOKVP gunSpriteToEntityTagStringSOKVP = this._gunIdToSprite.FirstOrDefault<GunSpriteToEntityTagStringSOKVP>((GunSpriteToEntityTagStringSOKVP x) => x.stringSO == weaponId);
		if (gunSpriteToEntityTagStringSOKVP == null)
		{
			throw new NullReferenceException(string.Format("Weapon ID '{0}' not found in the gun-to-sprite mapping list.", weaponId));
		}
		GunSpriteToEntityTagStringSOKVP gunSpriteToEntityTagStringSOKVP2 = gunSpriteToEntityTagStringSOKVP;
		if (gunSpriteToEntityTagStringSOKVP2 != null)
		{
			this._weaponSlotImages[0].sprite = gunSpriteToEntityTagStringSOKVP2.sprite;
			this._weaponSlotImages[0].enabled = true;
		}
		this._canvas.gameObject.SetActive(true);
	}

	// Token: 0x040003A0 RID: 928
	[SerializeField]
	private List<Image> _weaponSlotImages;

	// Token: 0x040003A1 RID: 929
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x040003A2 RID: 930
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x040003A3 RID: 931
	[SerializeField]
	private List<GunSpriteToEntityTagStringSOKVP> _gunIdToSprite;
}
