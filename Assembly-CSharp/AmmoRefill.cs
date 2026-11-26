using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000013 RID: 19
public class AmmoRefill : MonoBehaviour
{
	// Token: 0x0600007F RID: 127 RVA: 0x0000469D File Offset: 0x0000289D
	public void TryRefillAmmoOfHeldWeapon(GameObject weaponGO)
	{
		Debug.LogError("No longer used");
	}

	// Token: 0x040000AC RID: 172
	[SerializeField]
	private RuntimeListSO<Weapon> _playerWeapons;
}
