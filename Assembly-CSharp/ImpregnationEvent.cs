using System;

// Token: 0x02000096 RID: 150
[Serializable]
public class ImpregnationEvent
{
	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x06000483 RID: 1155 RVA: 0x00015A01 File Offset: 0x00013C01
	// (set) Token: 0x06000484 RID: 1156 RVA: 0x00015A09 File Offset: 0x00013C09
	public Entity mother { get; private set; }

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x06000485 RID: 1157 RVA: 0x00015A12 File Offset: 0x00013C12
	// (set) Token: 0x06000486 RID: 1158 RVA: 0x00015A1A File Offset: 0x00013C1A
	public Entity father { get; private set; }

	// Token: 0x06000487 RID: 1159 RVA: 0x00015A23 File Offset: 0x00013C23
	public ImpregnationEvent(Entity mother, Entity father)
	{
		this.mother = mother;
		this.father = father;
	}
}
