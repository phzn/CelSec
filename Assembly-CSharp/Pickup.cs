using System;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C2 RID: 194
public class Pickup : SerializedMonoBehaviour
{
	// Token: 0x060005B5 RID: 1461 RVA: 0x00019CCE File Offset: 0x00017ECE
	public void Execute()
	{
		this._action.OnPickup();
		EventSO<IPickupAction> onPickup = this._onPickup;
		if (onPickup == null)
		{
			return;
		}
		onPickup.Invoke(this._action);
	}

	// Token: 0x040004BC RID: 1212
	[SerializeField]
	private IPickupAction _action;

	// Token: 0x040004BD RID: 1213
	[SerializeField]
	private EventSO<IPickupAction> _onPickup;
}
