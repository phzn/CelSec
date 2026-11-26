using System;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000144 RID: 324
public class UI_PopupConverter_AmmoPickup : MonoBehaviour
{
	// Token: 0x060008B9 RID: 2233 RVA: 0x00024952 File Offset: 0x00022B52
	private void OnEnable()
	{
		this._onPickup.Register(new Action<IPickupAction>(this.ShowPopup));
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x0002496B File Offset: 0x00022B6B
	private void OnDisable()
	{
		this._onPickup.Unregister(new Action<IPickupAction>(this.ShowPopup));
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00024984 File Offset: 0x00022B84
	public void ShowPopup(IPickupAction pickupAction)
	{
		PickupAction_RestoreAmmo restoreAmmoAction = pickupAction as PickupAction_RestoreAmmo;
		if (restoreAmmoAction != null)
		{
			ColorByAmmoPool colorByAmmoPool = this._colorByAmmoPool.value.FirstOrDefault<ColorByAmmoPool>(delegate(ColorByAmmoPool c)
			{
				Object ammoPool = c.ammoPool;
				PickupAction_RestoreAmmo restoreAmmoAction2 = restoreAmmoAction;
				return ammoPool == ((restoreAmmoAction2 != null) ? restoreAmmoAction2.ammoReserve : null);
			});
			if (colorByAmmoPool == null)
			{
				throw new Exception("No color found for ammo pool: " + restoreAmmoAction.ammoReserve.name);
			}
			Color color = colorByAmmoPool.color;
			if (restoreAmmoAction.change <= 0)
			{
				return;
			}
			this._uiPopupFactory.ShowPopup(this._ammoPickupIcon, string.Format("+{0}", restoreAmmoAction.change), color);
		}
	}

	// Token: 0x04000751 RID: 1873
	[SerializeField]
	private UI_PopupFactory _uiPopupFactory;

	// Token: 0x04000752 RID: 1874
	[SerializeField]
	private ListSO<ColorByAmmoPool> _colorByAmmoPool;

	// Token: 0x04000753 RID: 1875
	[SerializeField]
	private Sprite _ammoPickupIcon;

	// Token: 0x04000754 RID: 1876
	[SerializeField]
	private EventSO<IPickupAction> _onPickup;
}
