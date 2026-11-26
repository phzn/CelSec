using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000067 RID: 103
public class Equipable : ScriptableObject
{
	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000325 RID: 805 RVA: 0x00010AFE File Offset: 0x0000ECFE
	// (set) Token: 0x06000326 RID: 806 RVA: 0x00010B06 File Offset: 0x0000ED06
	public int price { get; private set; }

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000327 RID: 807 RVA: 0x00010B0F File Offset: 0x0000ED0F
	// (set) Token: 0x06000328 RID: 808 RVA: 0x00010B17 File Offset: 0x0000ED17
	public Sprite icon { get; private set; }

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000329 RID: 809 RVA: 0x00010B20 File Offset: 0x0000ED20
	// (set) Token: 0x0600032A RID: 810 RVA: 0x00010B28 File Offset: 0x0000ED28
	public bool isCustom { get; internal set; }

	// Token: 0x0600032B RID: 811 RVA: 0x00010B31 File Offset: 0x0000ED31
	protected void SetRuntimeVisuals(Sprite icon, int price)
	{
		this.icon = icon;
		this.price = price;
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x0600032C RID: 812 RVA: 0x00010B44 File Offset: 0x0000ED44
	public StringSO layer
	{
		get
		{
			EquipableColor equipableColor = this as EquipableColor;
			StringSO stringSO;
			if (equipableColor == null)
			{
				EquipablePart equipablePart = this as EquipablePart;
				if (equipablePart == null)
				{
					throw new Exception("Equipable type not found");
				}
				stringSO = equipablePart.partLayer;
			}
			else
			{
				stringSO = equipableColor.colorLayer;
			}
			return stringSO;
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x0600032D RID: 813 RVA: 0x00010B88 File Offset: 0x0000ED88
	public int partCount
	{
		get
		{
			EquipableColor equipableColor = this as EquipableColor;
			int num;
			if (equipableColor == null)
			{
				EquipablePart equipablePart = this as EquipablePart;
				if (equipablePart == null)
				{
					throw new Exception("Equipable type not found");
				}
				num = equipablePart.stateCount;
			}
			else
			{
				num = equipableColor.slotsAndColor.slotNames.Count;
			}
			return num;
		}
	}
}
