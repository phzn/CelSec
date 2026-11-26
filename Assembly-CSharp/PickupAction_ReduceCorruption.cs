using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C7 RID: 199
public class PickupAction_ReduceCorruption : IPickupAction
{
	// Token: 0x060005D1 RID: 1489 RVA: 0x00019EB8 File Offset: 0x000180B8
	public void OnPickup()
	{
		this._currentCorruption.value = Mathf.Max(0f, this._currentCorruption.value - this._healAmount);
	}

	// Token: 0x040004C9 RID: 1225
	[SerializeField]
	private FloatSO _currentCorruption;

	// Token: 0x040004CA RID: 1226
	[SerializeField]
	private FloatSO _maxCorruption;

	// Token: 0x040004CB RID: 1227
	[SerializeField]
	private float _healAmount = 34f;
}
