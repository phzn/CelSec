using System;
using WorkflowSO;

// Token: 0x020000C5 RID: 197
public class PickupAction_AddEquipables : IPickupAction
{
	// Token: 0x170000EC RID: 236
	// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00019E18 File Offset: 0x00018018
	// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00019E20 File Offset: 0x00018020
	public ListSO<Equipable> ownedEquipables { get; private set; }

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00019E29 File Offset: 0x00018029
	// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00019E31 File Offset: 0x00018031
	public ListGO<Equipable> equipablesToAdd { get; private set; }

	// Token: 0x060005C9 RID: 1481 RVA: 0x00019E3A File Offset: 0x0001803A
	public void OnPickup()
	{
		this.ownedEquipables.AddRange(this.equipablesToAdd);
	}
}
