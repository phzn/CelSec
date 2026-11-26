using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C6 RID: 198
public class PickupAction_AddKeycard : IPickupAction
{
	// Token: 0x170000EE RID: 238
	// (get) Token: 0x060005CB RID: 1483 RVA: 0x00019E55 File Offset: 0x00018055
	// (set) Token: 0x060005CC RID: 1484 RVA: 0x00019E5D File Offset: 0x0001805D
	public Sprite icon { get; private set; }

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x060005CD RID: 1485 RVA: 0x00019E66 File Offset: 0x00018066
	// (set) Token: 0x060005CE RID: 1486 RVA: 0x00019E6E File Offset: 0x0001806E
	public Color color { get; private set; } = Color.white;

	// Token: 0x060005CF RID: 1487 RVA: 0x00019E77 File Offset: 0x00018077
	public void OnPickup()
	{
		this._save.SetBool(this._keycardId.value + "_Owned", true);
	}

	// Token: 0x040004C5 RID: 1221
	[SerializeField]
	private StringRef _keycardId = new StringRef();

	// Token: 0x040004C6 RID: 1222
	[SerializeField]
	private SaveSO _save;
}
