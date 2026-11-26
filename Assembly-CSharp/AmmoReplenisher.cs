using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000014 RID: 20
public class AmmoReplenisher : MonoBehaviour
{
	// Token: 0x06000081 RID: 129 RVA: 0x000046B4 File Offset: 0x000028B4
	public void ReplenishAllAmmo()
	{
		foreach (FloatSO floatSO in Resources.LoadAll<FloatSO>(string.Empty))
		{
			if (floatSO.name.StartsWith("Float_AmmoReserveCurrent_"))
			{
				string text = floatSO.name.Substring("Float_AmmoReserveCurrent_".Length);
				FloatSO floatSO2 = Resources.Load<FloatSO>("Float_AmmoReserveMax_" + text);
				if (floatSO2 == null)
				{
					Debug.LogWarning("[AmmoReplenisher] No max reserve found for '" + floatSO.name + "', skipping.");
				}
				else
				{
					PickupAction_RestoreAmmo pickupAction_RestoreAmmo = new PickupAction_RestoreAmmo();
					pickupAction_RestoreAmmo.Configure(floatSO, floatSO2, this._restoreAmount);
					pickupAction_RestoreAmmo.OnPickup();
					EventSO<IPickupAction> onPickup = this._onPickup;
					if (onPickup != null)
					{
						onPickup.Invoke(pickupAction_RestoreAmmo);
					}
				}
			}
		}
	}

	// Token: 0x040000AD RID: 173
	[Tooltip("The event the ammo pickup UI listens to (Event_IPickupAction_OnPickup).")]
	[SerializeField]
	private EventSO<IPickupAction> _onPickup;

	// Token: 0x040000AE RID: 174
	[SerializeField]
	private float _restoreAmount = 9999f;

	// Token: 0x040000AF RID: 175
	private const string ReservePrefix = "Float_AmmoReserveCurrent_";

	// Token: 0x040000B0 RID: 176
	private const string ReserveMaxPrefix = "Float_AmmoReserveMax_";
}
