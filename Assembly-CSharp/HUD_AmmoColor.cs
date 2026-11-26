using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x02000089 RID: 137
public class HUD_AmmoColor : SerializedMonoBehaviour
{
	// Token: 0x0600043F RID: 1087 RVA: 0x00014342 File Offset: 0x00012542
	private void OnEnable()
	{
		this._currentWeapon.OnChange_Register(new Action<Weapon>(this.UpdateColor), true);
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x0001435C File Offset: 0x0001255C
	private void OnDisable()
	{
		this._currentWeapon.OnChange_Unregister(new Action<Weapon>(this.UpdateColor));
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00014378 File Offset: 0x00012578
	private void UpdateColor(Weapon _)
	{
		Color color = Color.white;
		Weapon value = this._currentWeapon.value;
		FloatSO floatSO;
		if (value == null)
		{
			floatSO = null;
		}
		else
		{
			FloatRef reserveAmmoCurrent = value.reserveAmmoCurrent;
			floatSO = ((reserveAmmoCurrent != null) ? reserveAmmoCurrent.so : null);
		}
		FloatSO floatSO2 = floatSO;
		Color color2;
		if (floatSO2 != null && this._colorByAmmoType.TryGetValue(floatSO2, out color2))
		{
			color = color2;
		}
		this._tmTextAmmoCurrent.color = color;
		this._tmTextAmmoReserve.color = color;
		this._ammoIcon.color = color;
		this._gunIcon.color = color;
	}

	// Token: 0x0400038B RID: 907
	[SerializeField]
	private Dictionary<FloatSO, Color> _colorByAmmoType;

	// Token: 0x0400038C RID: 908
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x0400038D RID: 909
	[SerializeField]
	private TextMeshProUGUI _tmTextAmmoCurrent;

	// Token: 0x0400038E RID: 910
	[SerializeField]
	private TextMeshProUGUI _tmTextAmmoReserve;

	// Token: 0x0400038F RID: 911
	[SerializeField]
	private Image _ammoIcon;

	// Token: 0x04000390 RID: 912
	[SerializeField]
	private Image _gunIcon;
}
