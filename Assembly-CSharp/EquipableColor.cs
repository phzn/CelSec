using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000068 RID: 104
[CreateAssetMenu(fileName = "EquipableColor_", menuName = "ScriptableObjects/Equipable/EquipableColor", order = 1)]
public class EquipableColor : Equipable
{
	// Token: 0x1700007B RID: 123
	// (get) Token: 0x0600032F RID: 815 RVA: 0x00010BDD File Offset: 0x0000EDDD
	// (set) Token: 0x06000330 RID: 816 RVA: 0x00010BE5 File Offset: 0x0000EDE5
	public StringSO colorLayer { get; private set; }

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x06000331 RID: 817 RVA: 0x00010BEE File Offset: 0x0000EDEE
	// (set) Token: 0x06000332 RID: 818 RVA: 0x00010BF6 File Offset: 0x0000EDF6
	public SlotsAndColor slotsAndColor { get; private set; }
}
