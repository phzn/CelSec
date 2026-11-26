using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000069 RID: 105
[CreateAssetMenu(fileName = "EquipablePart_", menuName = "ScriptableObjects/Equipable/EquipablePart", order = 1)]
public class EquipablePart : Equipable
{
	// Token: 0x1700007D RID: 125
	// (get) Token: 0x06000334 RID: 820 RVA: 0x00010C07 File Offset: 0x0000EE07
	// (set) Token: 0x06000335 RID: 821 RVA: 0x00010C0F File Offset: 0x0000EE0F
	public StringSO partLayer { get; private set; }

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000336 RID: 822 RVA: 0x00010C18 File Offset: 0x0000EE18
	// (set) Token: 0x06000337 RID: 823 RVA: 0x00010C20 File Offset: 0x0000EE20
	public bool isBreakable { get; private set; }

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000338 RID: 824 RVA: 0x00010C29 File Offset: 0x0000EE29
	// (set) Token: 0x06000339 RID: 825 RVA: 0x00010C31 File Offset: 0x0000EE31
	public ListSO<StringSO> targetSlots { get; private set; }

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x0600033A RID: 826 RVA: 0x00010C3A File Offset: 0x0000EE3A
	// (set) Token: 0x0600033B RID: 827 RVA: 0x00010C42 File Offset: 0x0000EE42
	public List<Color> colors { get; private set; } = new List<Color>();

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x0600033C RID: 828 RVA: 0x00010C4B File Offset: 0x0000EE4B
	// (set) Token: 0x0600033D RID: 829 RVA: 0x00010C53 File Offset: 0x0000EE53
	public List<EquipablePartTypeVariant> typeVariants { get; private set; } = new List<EquipablePartTypeVariant>();

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x0600033E RID: 830 RVA: 0x00010C5C File Offset: 0x0000EE5C
	public int stateCount
	{
		get
		{
			EquipablePartTypeVariant equipablePartTypeVariant = this.typeVariants.FirstOrDefault<EquipablePartTypeVariant>();
			object obj;
			if (equipablePartTypeVariant == null)
			{
				obj = null;
			}
			else
			{
				EquipablePartTextureVariant equipablePartTextureVariant = equipablePartTypeVariant.textureVariants.FirstOrDefault<EquipablePartTextureVariant>();
				obj = ((equipablePartTextureVariant != null) ? equipablePartTextureVariant.partNames : null);
			}
			object obj2 = obj;
			if (obj2 == null)
			{
				return 0;
			}
			return obj2.Count;
		}
	}

	// Token: 0x0600033F RID: 831 RVA: 0x00010C94 File Offset: 0x0000EE94
	public void Initialize(StringSO partLayer, List<EquipablePartTypeVariant> typeVariants, ListSO<StringSO> targetSlots)
	{
		if (!Application.isEditor)
		{
			throw new Exception("EquipablePart.Initialize was attempted to be called outside editor");
		}
		this.partLayer = partLayer;
		using (List<EquipablePartTypeVariant>.Enumerator enumerator = this.typeVariants.ToList<EquipablePartTypeVariant>().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				EquipablePartTypeVariant oldTypeVariant = enumerator.Current;
				EquipablePartTypeVariant equipablePartTypeVariant = typeVariants.FirstOrDefault<EquipablePartTypeVariant>((EquipablePartTypeVariant tv) => tv.name == oldTypeVariant.name);
				if (equipablePartTypeVariant != null)
				{
					using (List<EquipablePartTextureVariant>.Enumerator enumerator2 = oldTypeVariant.textureVariants.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							EquipablePartTextureVariant oldTextureVariant = enumerator2.Current;
							EquipablePartTextureVariant equipablePartTextureVariant = equipablePartTypeVariant.textureVariants.FirstOrDefault<EquipablePartTextureVariant>((EquipablePartTextureVariant tv) => tv.name == oldTextureVariant.name);
							if (equipablePartTextureVariant != null)
							{
								equipablePartTextureVariant.SetIcon(oldTextureVariant.icon);
							}
						}
					}
				}
			}
		}
		this.typeVariants = typeVariants;
		this.targetSlots = targetSlots;
		if (this.colors.Count <= 0)
		{
			this.colors.Add(Color.white);
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00010DD0 File Offset: 0x0000EFD0
	public void InitializeRuntime(StringSO partLayer, List<EquipablePartTypeVariant> typeVariants, ListSO<StringSO> targetSlots, List<Color> colors, bool isBreakable, Sprite icon, int price)
	{
		this.partLayer = partLayer;
		this.typeVariants = typeVariants;
		this.targetSlots = targetSlots;
		this.colors = new List<Color>(colors);
		this.isBreakable = isBreakable;
		base.SetRuntimeVisuals(icon, price);
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00010E08 File Offset: 0x0000F008
	private void OnValidate()
	{
		for (int i = 0; i < this.colors.Count; i++)
		{
			List<Color> colors = this.colors;
			int num = i;
			Color color = this.colors[i];
			float? num2 = new float?((float)1);
			colors[num] = color.Copy(null, null, null, num2);
		}
	}
}
