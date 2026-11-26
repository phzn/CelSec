using System;
using UnityEngine;

// Token: 0x0200006C RID: 108
[Serializable]
public class EquipableSelection
{
	// Token: 0x17000088 RID: 136
	// (get) Token: 0x06000352 RID: 850 RVA: 0x00010F8C File Offset: 0x0000F18C
	// (set) Token: 0x06000353 RID: 851 RVA: 0x00010F94 File Offset: 0x0000F194
	public Equipable equipable { get; private set; }

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x06000354 RID: 852 RVA: 0x00010F9D File Offset: 0x0000F19D
	// (set) Token: 0x06000355 RID: 853 RVA: 0x00010FA5 File Offset: 0x0000F1A5
	public int typeVariant { get; private set; }

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06000356 RID: 854 RVA: 0x00010FAE File Offset: 0x0000F1AE
	// (set) Token: 0x06000357 RID: 855 RVA: 0x00010FB6 File Offset: 0x0000F1B6
	public int textureVariant { get; private set; }

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x06000358 RID: 856 RVA: 0x00010FBF File Offset: 0x0000F1BF
	// (set) Token: 0x06000359 RID: 857 RVA: 0x00010FC7 File Offset: 0x0000F1C7
	public int colorVariant { get; private set; }

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x0600035A RID: 858 RVA: 0x00010FD0 File Offset: 0x0000F1D0
	// (set) Token: 0x0600035B RID: 859 RVA: 0x00010FD8 File Offset: 0x0000F1D8
	public bool useCustomColor { get; private set; }

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x0600035C RID: 860 RVA: 0x00010FE1 File Offset: 0x0000F1E1
	// (set) Token: 0x0600035D RID: 861 RVA: 0x00010FE9 File Offset: 0x0000F1E9
	public Color customColor { get; private set; } = Color.white;

	// Token: 0x0600035E RID: 862 RVA: 0x00010FF2 File Offset: 0x0000F1F2
	public EquipableSelection(Equipable equipable, int typeVariant, int textureVariant, int colorVariant)
		: this(equipable, typeVariant, textureVariant, colorVariant, false, Color.white)
	{
	}

	// Token: 0x0600035F RID: 863 RVA: 0x00011005 File Offset: 0x0000F205
	public EquipableSelection(Equipable equipable, int typeVariant, int textureVariant, int colorVariant, bool useCustomColor, Color customColor)
	{
		this.equipable = equipable;
		this.typeVariant = typeVariant;
		this.textureVariant = textureVariant;
		this.colorVariant = colorVariant;
		this.useCustomColor = useCustomColor;
		this.customColor = customColor;
	}
}
