using System;

// Token: 0x02000030 RID: 48
[Serializable]
public class ClothingPiece
{
	// Token: 0x1700001F RID: 31
	// (get) Token: 0x06000127 RID: 295 RVA: 0x000075FC File Offset: 0x000057FC
	public bool isBroken
	{
		get
		{
			return this.currentDurability <= 0 && this.so.isBreakable;
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000128 RID: 296 RVA: 0x00007614 File Offset: 0x00005814
	public bool isBreakable
	{
		get
		{
			return this.so.isBreakable;
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000129 RID: 297 RVA: 0x00007621 File Offset: 0x00005821
	// (set) Token: 0x0600012A RID: 298 RVA: 0x00007629 File Offset: 0x00005829
	public int currentDurability { get; private set; }

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x0600012B RID: 299 RVA: 0x00007634 File Offset: 0x00005834
	public bool isDamaged
	{
		get
		{
			return this.isBreakable && this.currentDurability < this.so.typeVariants[this.typeVariant].textureVariants[this.colorVariant].partNames.Count;
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x0600012C RID: 300 RVA: 0x00007683 File Offset: 0x00005883
	// (set) Token: 0x0600012D RID: 301 RVA: 0x0000768B File Offset: 0x0000588B
	public EquipablePart so { get; private set; }

	// Token: 0x0600012E RID: 302 RVA: 0x00007694 File Offset: 0x00005894
	public ClothingPiece(EquipablePart so, int typeVariant, int colorVariant)
	{
		this.so = so;
		this.typeVariant = typeVariant;
		this.colorVariant = colorVariant;
		if (so.typeVariants.Count <= 0 || so.typeVariants[0].textureVariants.Count <= 0)
		{
			return;
		}
		if (!so.isBreakable)
		{
			this.currentDurability = 0;
			return;
		}
		this.currentDurability = so.typeVariants[typeVariant].textureVariants[colorVariant].partNames.Count;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00007723 File Offset: 0x00005923
	public void ChangeDurability(int change)
	{
		this.currentDurability += change;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00007733 File Offset: 0x00005933
	public void RestoreDurability()
	{
		this.currentDurability = this.so.typeVariants[this.typeVariant].textureVariants[this.colorVariant].partNames.Count;
	}

	// Token: 0x0400015E RID: 350
	public int typeVariant;

	// Token: 0x0400015F RID: 351
	public int colorVariant;
}
