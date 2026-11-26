using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000145 RID: 325
public class UI_PopupConverter_EquipablePickup : MonoBehaviour
{
	// Token: 0x060008BD RID: 2237 RVA: 0x00024A37 File Offset: 0x00022C37
	private void OnEnable()
	{
		this._onPickup.Register(new Action<IPickupAction>(this.ShowPopup));
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x00024A50 File Offset: 0x00022C50
	private void OnDisable()
	{
		this._onPickup.Unregister(new Action<IPickupAction>(this.ShowPopup));
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x00024A6C File Offset: 0x00022C6C
	public void ShowPopup(IPickupAction pickupAction)
	{
		PickupAction_AddEquipables pickupAction_AddEquipables = pickupAction as PickupAction_AddEquipables;
		if (pickupAction_AddEquipables != null)
		{
			foreach (Equipable equipable in pickupAction_AddEquipables.equipablesToAdd)
			{
				this._uiPopupFactory.ShowPopup(equipable.icon, "+");
			}
		}
	}

	// Token: 0x04000755 RID: 1877
	[SerializeField]
	private UI_PopupFactory _uiPopupFactory;

	// Token: 0x04000756 RID: 1878
	[SerializeField]
	private EventSO<IPickupAction> _onPickup;
}
