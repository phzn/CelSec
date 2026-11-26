using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200011A RID: 282
public class SprintingGunView : MonoBehaviour
{
	// Token: 0x0600079A RID: 1946 RVA: 0x00020EE4 File Offset: 0x0001F0E4
	private void Update()
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			this.Hide();
		}
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00020F18 File Offset: 0x0001F118
	public void Show()
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		this.Hide();
		Weapon weapon;
		if (this._playerWeapons.TryGet((int)this._currentWeaponIndex.value, out weapon))
		{
			StringSO weaponID = weapon.Entity().id;
			SprintingGunView.StringSOGameObjectPair stringSOGameObjectPair = this._viewsByID.FirstOrDefault<SprintingGunView.StringSOGameObjectPair>((SprintingGunView.StringSOGameObjectPair x) => x.stringSO == weaponID);
			if (stringSOGameObjectPair == null)
			{
				string text = "No view found for weaponID: ";
				StringSO weaponID2 = weaponID;
				throw new Exception(text + ((weaponID2 != null) ? weaponID2.ToString() : null));
			}
			stringSOGameObjectPair.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00020FD4 File Offset: 0x0001F1D4
	public void Hide()
	{
		foreach (SprintingGunView.StringSOGameObjectPair stringSOGameObjectPair in this._viewsByID)
		{
			stringSOGameObjectPair.gameObject.SetActive(false);
		}
	}

	// Token: 0x04000672 RID: 1650
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000673 RID: 1651
	[SerializeField]
	private List<SprintingGunView.StringSOGameObjectPair> _viewsByID;

	// Token: 0x04000674 RID: 1652
	[SerializeField]
	private RuntimeListSO<Weapon> _playerWeapons;

	// Token: 0x04000675 RID: 1653
	[SerializeField]
	private FloatSO _currentWeaponIndex;

	// Token: 0x0200024E RID: 590
	[Serializable]
	private class StringSOGameObjectPair
	{
		// Token: 0x04000B48 RID: 2888
		public StringSO stringSO;

		// Token: 0x04000B49 RID: 2889
		public GameObject gameObject;
	}
}
