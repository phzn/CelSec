using System;
using QuickLog;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200008A RID: 138
public class HUD_AmmoCurrent : MonoBehaviour, ILoggable
{
	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000443 RID: 1091 RVA: 0x00014402 File Offset: 0x00012602
	// (set) Token: 0x06000444 RID: 1092 RVA: 0x0001440A File Offset: 0x0001260A
	public bool debugMessages { get; private set; }

	// Token: 0x06000445 RID: 1093 RVA: 0x00014413 File Offset: 0x00012613
	private void OnEnable()
	{
		this._currentWeapon.OnChange_Register(new Action<Weapon>(this.UpdateWeapon), true);
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x00014430 File Offset: 0x00012630
	private void OnDisable()
	{
		this._currentWeapon.OnChange_Unregister(new Action<Weapon>(this.UpdateWeapon));
		if (this._currentWeapon.value != null)
		{
			this._currentWeapon.value.currentAmmo.OnChange_Unregister(new Action<float>(this.UpdateText));
		}
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x00014488 File Offset: 0x00012688
	private void UpdateWeapon(Weapon newWeapon)
	{
		if (newWeapon != null)
		{
			this.Log(newWeapon.name, "UpdateWeapon");
		}
		else
		{
			this.Log("Null", "UpdateWeapon");
		}
		this._tmText.enabled = newWeapon != null;
		if (newWeapon != null)
		{
			this.Log("Registered to new weapon: " + newWeapon.name, "UpdateWeapon");
			newWeapon.currentAmmo.OnChange_Register(new Action<float>(this.UpdateText), true);
		}
		if (this._oldWeapon != null)
		{
			this._oldWeapon.currentAmmo.OnChange_Unregister(new Action<float>(this.UpdateText));
			this.Log("Unregistered from old weapon: " + this._oldWeapon.name, "UpdateWeapon");
		}
		this._oldWeapon = newWeapon;
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00014560 File Offset: 0x00012760
	private void UpdateText(float _)
	{
		int num = (int)this._currentWeapon.value.currentAmmo.value;
		int num2 = (int)this._currentWeapon.value.ammoCapacity.value;
		this.Log(string.Format("Ammo Current: {0}, Ammo Max: {1}", num, num2), "UpdateText");
		this._tmText.text = num.ToString() + " | " + num2.ToString();
	}

	// Token: 0x04000391 RID: 913
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x04000392 RID: 914
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x04000394 RID: 916
	private Weapon _oldWeapon;
}
