using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000167 RID: 359
public class LootTable : MonoBehaviour
{
	// Token: 0x06000990 RID: 2448 RVA: 0x0002714C File Offset: 0x0002534C
	public void Spawn()
	{
		foreach (LootTable.LootItem lootItem in this.lootItems.Where<LootTable.LootItem>((LootTable.LootItem x) => x.condition.value))
		{
			if (!(lootItem.item == null) && Random.Range(0f, 100f) < lootItem.chance)
			{
				Object.Instantiate<GameObject>(lootItem.item, base.transform.position, Quaternion.identity);
				break;
			}
		}
	}

	// Token: 0x0400081A RID: 2074
	[SerializeField]
	private List<LootTable.LootItem> lootItems = new List<LootTable.LootItem>();

	// Token: 0x02000279 RID: 633
	[Serializable]
	public class LootItem
	{
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x000323F4 File Offset: 0x000305F4
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x000323FC File Offset: 0x000305FC
		public GameObject item { get; private set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00032405 File Offset: 0x00030605
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x0003240D File Offset: 0x0003060D
		public float chance { get; private set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x00032416 File Offset: 0x00030616
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x0003241E File Offset: 0x0003061E
		public IBoolObject condition { get; private set; }
	}
}
