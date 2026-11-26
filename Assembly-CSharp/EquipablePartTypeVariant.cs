using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200006A RID: 106
[Serializable]
public class EquipablePartTypeVariant
{
	// Token: 0x17000083 RID: 131
	// (get) Token: 0x06000343 RID: 835 RVA: 0x00010E8B File Offset: 0x0000F08B
	public string name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000344 RID: 836 RVA: 0x00010E93 File Offset: 0x0000F093
	// (set) Token: 0x06000345 RID: 837 RVA: 0x00010E9B File Offset: 0x0000F09B
	public List<EquipablePartTextureVariant> textureVariants { get; private set; } = new List<EquipablePartTextureVariant>();

	// Token: 0x06000346 RID: 838 RVA: 0x00010EA4 File Offset: 0x0000F0A4
	public void Initialize(string typeVariantName, List<EquipablePartTextureVariant> colorVariants)
	{
		if (!Application.isEditor)
		{
			throw new Exception("EquipablePart.Initialize was attempted to be called outside editor");
		}
		this._name = typeVariantName;
		this.textureVariants = colorVariants;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00010EC6 File Offset: 0x0000F0C6
	public void InitializeRuntime(string typeVariantName, List<EquipablePartTextureVariant> textureVariants)
	{
		this._name = typeVariantName;
		this.textureVariants = textureVariants;
	}

	// Token: 0x040002F2 RID: 754
	[SerializeField]
	private string _name = "VariantName";
}
