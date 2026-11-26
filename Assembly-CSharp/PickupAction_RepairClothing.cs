using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C8 RID: 200
public class PickupAction_RepairClothing : IPickupAction
{
	// Token: 0x060005D3 RID: 1491 RVA: 0x00019EF4 File Offset: 0x000180F4
	public void OnPickup()
	{
		EventSO<GameObject> onRequestClothingRepair = this._OnRequestClothingRepair;
		if (onRequestClothingRepair == null)
		{
			return;
		}
		onRequestClothingRepair.Invoke();
	}

	// Token: 0x040004CC RID: 1228
	[SerializeField]
	private EventSO<GameObject> _OnRequestClothingRepair;
}
