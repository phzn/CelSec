using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C4 RID: 196
public class PickupAction_RestoreAmmo : IPickupAction
{
	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00019CF9 File Offset: 0x00017EF9
	// (set) Token: 0x060005B9 RID: 1465 RVA: 0x00019D01 File Offset: 0x00017F01
	public FloatSO ammoReserve { get; private set; }

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x060005BA RID: 1466 RVA: 0x00019D0A File Offset: 0x00017F0A
	// (set) Token: 0x060005BB RID: 1467 RVA: 0x00019D12 File Offset: 0x00017F12
	public FloatSO ammoReserveMax { get; private set; }

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x060005BC RID: 1468 RVA: 0x00019D1B File Offset: 0x00017F1B
	// (set) Token: 0x060005BD RID: 1469 RVA: 0x00019D23 File Offset: 0x00017F23
	public float restoreAmount { get; private set; } = 9999f;

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060005BE RID: 1470 RVA: 0x00019D2C File Offset: 0x00017F2C
	// (set) Token: 0x060005BF RID: 1471 RVA: 0x00019D34 File Offset: 0x00017F34
	public bool scaleOrdinaryAmmoInHard { get; set; }

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00019D3D File Offset: 0x00017F3D
	// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00019D45 File Offset: 0x00017F45
	public int change { get; private set; }

	// Token: 0x060005C2 RID: 1474 RVA: 0x00019D4E File Offset: 0x00017F4E
	public void Configure(FloatSO ammoReserve, FloatSO ammoReserveMax, float restoreAmount)
	{
		this.ammoReserve = ammoReserve;
		this.ammoReserveMax = ammoReserveMax;
		this.restoreAmount = restoreAmount;
		this.scaleOrdinaryAmmoInHard = false;
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00019D6C File Offset: 0x00017F6C
	public void OnPickup()
	{
		float value = this.ammoReserve.value;
		float num = this.restoreAmount;
		if (this.scaleOrdinaryAmmoInHard && DifficultyManager.IsHard && num > 0f)
		{
			num = (float)Mathf.Max(1, Mathf.RoundToInt(num * DifficultyManager.Tuning.ammoReceived));
		}
		float num2 = Mathf.Min(num, this.ammoReserveMax.value - this.ammoReserve.value);
		this.ammoReserve.value += num2;
		this.change = Mathf.RoundToInt(this.ammoReserve.value - value);
	}
}
