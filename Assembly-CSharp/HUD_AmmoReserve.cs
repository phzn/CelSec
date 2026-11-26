using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200008B RID: 139
public class HUD_AmmoReserve : SerializedMonoBehaviour
{
	// Token: 0x0600044A RID: 1098 RVA: 0x000145E7 File Offset: 0x000127E7
	private void OnEnable()
	{
		this._currentWeapon.OnChange_Register(new Action<Weapon>(this.UpdateWeapon), true);
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00014604 File Offset: 0x00012804
	private void OnDisable()
	{
		this._currentWeapon.OnChange_Unregister(new Action<Weapon>(this.UpdateWeapon));
		if (this._currentWeapon.value != null)
		{
			this._currentWeapon.value.reserveAmmoCurrent.OnChange_Unregister(new Action<float>(this.UpdateText));
		}
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x0001465C File Offset: 0x0001285C
	private void UpdateWeapon(Weapon newWeapon)
	{
		this._tmText.enabled = newWeapon != null;
		if (newWeapon != null)
		{
			newWeapon.reserveAmmoCurrent.OnChange_Register(new Action<float>(this.UpdateText), true);
		}
		if (this._oldWeapon != null)
		{
			this._oldWeapon.reserveAmmoCurrent.OnChange_Unregister(new Action<float>(this.UpdateText));
		}
		this._oldWeapon = newWeapon;
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x000146D0 File Offset: 0x000128D0
	private void UpdateText(float newReserveAmmoCurrent)
	{
		int num = (int)newReserveAmmoCurrent;
		if (num > this._infinityCutoff)
		{
			this._tmText.text = "∞";
			return;
		}
		this._tmText.text = num.ToString("F" + this._decimalCount.ToString());
	}

	// Token: 0x04000395 RID: 917
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x04000396 RID: 918
	[SerializeField]
	private int _decimalCount = 1;

	// Token: 0x04000397 RID: 919
	[SerializeField]
	private int _infinityCutoff = 9999;

	// Token: 0x04000398 RID: 920
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x04000399 RID: 921
	private Weapon _oldWeapon;
}
