using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200006B RID: 107
[Serializable]
public class EquipablePartTextureVariant
{
	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000349 RID: 841 RVA: 0x00010EF4 File Offset: 0x0000F0F4
	public string name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x0600034A RID: 842 RVA: 0x00010EFC File Offset: 0x0000F0FC
	// (set) Token: 0x0600034B RID: 843 RVA: 0x00010F04 File Offset: 0x0000F104
	public Sprite icon { get; private set; }

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x0600034C RID: 844 RVA: 0x00010F0D File Offset: 0x0000F10D
	// (set) Token: 0x0600034D RID: 845 RVA: 0x00010F15 File Offset: 0x0000F115
	public List<StringSO> partNames { get; private set; }

	// Token: 0x0600034E RID: 846 RVA: 0x00010F1E File Offset: 0x0000F11E
	public void SetIcon(Sprite newIcon)
	{
		if (!Application.isEditor)
		{
			throw new Exception("EquipablePartTextureVariant.SetIcon was attempted to be called outside editor");
		}
		this.icon = newIcon;
	}

	// Token: 0x0600034F RID: 847 RVA: 0x00010F39 File Offset: 0x0000F139
	public void Initialize(string colorVariantName, List<StringSO> partNames, Sprite icon)
	{
		if (!Application.isEditor)
		{
			throw new Exception("EquipablePart.Initialize was attempted to be called outside editor");
		}
		this._name = colorVariantName;
		this.partNames = partNames;
		this.icon = icon;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x00010F62 File Offset: 0x0000F162
	public void InitializeRuntime(string colorVariantName, List<StringSO> partNames, Sprite icon)
	{
		this._name = colorVariantName;
		this.partNames = partNames;
		this.icon = icon;
	}

	// Token: 0x040002F4 RID: 756
	[SerializeField]
	private string _name = "TextureName";
}
