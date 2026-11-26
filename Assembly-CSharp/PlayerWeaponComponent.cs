using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000D1 RID: 209
public class PlayerWeaponComponent : MonoBehaviour, ILoggable
{
	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001B21C File Offset: 0x0001941C
	// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001B224 File Offset: 0x00019424
	public bool debugMessages { get; private set; }

	// Token: 0x06000613 RID: 1555 RVA: 0x0001B230 File Offset: 0x00019430
	private void OnEnable()
	{
		this._ownedWeapons.RemoveAll((Weapon x) => x == null);
		this.Log("Loading weapons", "OnEnable");
		using (IEnumerator<GameObject> enumerator = this._allWeapons.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GameObject weaponPrefab = enumerator.Current;
				if (this._save.GetBool(weaponPrefab.Entity().id.value + "_owned", false))
				{
					this.Log("Loading " + weaponPrefab.Entity().id.value + " as owned", "OnEnable");
					int @int = this._save.GetInt(weaponPrefab.Entity().id.value + "_currentAmmo", 0);
					this.AddWeaponToInventory(weaponPrefab, false);
					this._ownedWeapons.FirstOrDefault<Weapon>((Weapon x) => x.Entity().id == weaponPrefab.Entity().id).Initialize(@int);
				}
			}
		}
		string currentWeaponId = this._save.GetString("CurrentPlayerWeapon", "");
		if (string.IsNullOrEmpty(currentWeaponId))
		{
			this._currentWeapon.value = null;
			return;
		}
		this.Log("Loading current weapon from save: " + currentWeaponId, "OnEnable");
		Weapon weapon = this._ownedWeapons.FirstOrDefault<Weapon>((Weapon x) => x.Entity().id.value == currentWeaponId);
		if (weapon != null)
		{
			this.SelectWeapon(this._ownedWeapons.IndexOf(weapon));
			return;
		}
		this._currentWeapon.value = null;
		Debug.LogError("Current weapon " + currentWeaponId + " not found in owned weapons");
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0001B42C File Offset: 0x0001962C
	private void OnDisable()
	{
		this.Save();
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x0001B434 File Offset: 0x00019634
	private void Update()
	{
		if (this._input.toggleFlashlight)
		{
			this.Log(string.Format("Toggling flashlight: {0}", this._flashlightOn.value), "Update");
			this._flashlightOn.value = !this._flashlightOn.value;
		}
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x0001B48C File Offset: 0x0001968C
	public void AddWeaponToInventory(GameObject newWeaponPrefab)
	{
		this.AddWeaponToInventory(newWeaponPrefab, true);
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x0001B498 File Offset: 0x00019698
	public void AddWeaponToInventory(GameObject newWeaponPrefab, bool selectOnEquip)
	{
		if (newWeaponPrefab.GetComponentInChildren<Weapon>() == null)
		{
			Debug.LogError("Attempted to add " + newWeaponPrefab.name + " as a weapon, but it doesn't have a Weapon script!");
			return;
		}
		Weapon componentInChildren = Object.Instantiate<GameObject>(newWeaponPrefab, this._heldWeaponTransform).GetComponentInChildren<Weapon>();
		this._ownedWeapons.Add(componentInChildren);
		Event<Weapon> onWeaponAdded = this._OnWeaponAdded;
		if (onWeaponAdded != null)
		{
			onWeaponAdded.Invoke(componentInChildren);
		}
		this.Save();
		if (selectOnEquip)
		{
			this.SelectWeapon(this._ownedWeapons.IndexOf(componentInChildren));
		}
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x0001B51C File Offset: 0x0001971C
	public void SelectWeapon(int newWeaponIndex)
	{
		this.Log(string.Format("Selecting weapon {0}...", newWeaponIndex + 1), "SelectWeapon");
		if (this._currentWeapon.value != null)
		{
			this._currentWeapon.value.ReleaseTrigger();
			this._currentWeapon.value.gameObject.SetActive(false);
			this.Log("Deactivated current weapon: " + this._currentWeapon.value.name + ".", "SelectWeapon");
		}
		if (newWeaponIndex >= 0 && newWeaponIndex < this._ownedWeapons.Count)
		{
			this._currentWeapon.value = this._ownedWeapons[newWeaponIndex];
			this._currentWeapon.value.gameObject.SetActive(true);
			this.Log(string.Format("Switched to weapon {0}.", newWeaponIndex + 1), "SelectWeapon");
		}
		this._save.SetString("CurrentPlayerWeapon", this._currentWeapon.value.Entity().id.value);
		string text = "Current weapon saved as: ";
		Weapon value = this._currentWeapon.value;
		this.Log(text + (((value != null) ? value.name : null) ?? "None"), "SelectWeapon");
		Event<Weapon> onEquip = this._OnEquip;
		if (onEquip == null)
		{
			return;
		}
		onEquip.Invoke(this._currentWeapon.value);
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x0001B680 File Offset: 0x00019880
	private void Save()
	{
		this.Log(string.Format("Saving {0} weapons", this._ownedWeapons.Count), "Save");
		foreach (Weapon weapon in this._ownedWeapons)
		{
			string value = weapon.Entity().id.value;
			this.Log(string.Format("Saving weapon {0} with current ammo {1} and reserve ammo {2}", value, weapon.currentAmmo, weapon.reserveAmmoCurrent), "Save");
			this._save.SetBool(value + "_owned", true);
			this._save.SetInt(value + "_currentAmmo", (int)weapon.currentAmmo.value);
		}
	}

	// Token: 0x04000508 RID: 1288
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x04000509 RID: 1289
	[SerializeField]
	private RuntimeListSO<Weapon> _ownedWeapons;

	// Token: 0x0400050A RID: 1290
	[SerializeField]
	private ListSO<GameObject> _allWeapons;

	// Token: 0x0400050B RID: 1291
	[SerializeField]
	private Event<Weapon> _OnEquip;

	// Token: 0x0400050C RID: 1292
	[SerializeField]
	private Event<Weapon> _OnWeaponAdded;

	// Token: 0x0400050D RID: 1293
	[SerializeField]
	private InputSO _input;

	// Token: 0x0400050E RID: 1294
	[SerializeField]
	private Transform _heldWeaponTransform;

	// Token: 0x0400050F RID: 1295
	[SerializeField]
	private BoolRef _flashlightOn;

	// Token: 0x04000510 RID: 1296
	[SerializeField]
	private SaveSO _save;
}
