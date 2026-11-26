using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200006E RID: 110
public static class EquipableUtils
{
	// Token: 0x06000372 RID: 882 RVA: 0x00011350 File Offset: 0x0000F550
	public static void RemoveDuplicateEquipableSelectionsFromListByLayer(ListSO<EquipableSelection> equipablesList)
	{
		List<StringSO> list = new List<StringSO>();
		List<EquipableSelection> list2 = new List<EquipableSelection>();
		foreach (EquipableSelection equipableSelection in equipablesList.value)
		{
			if (list.Contains(equipableSelection.equipable.layer))
			{
				list2.Add(equipableSelection);
			}
			else
			{
				list.Add(equipableSelection.equipable.layer);
			}
		}
		list2.ForEach(delegate(EquipableSelection equipable)
		{
			equipablesList.Remove(equipable);
		});
	}

	// Token: 0x06000373 RID: 883 RVA: 0x00011400 File Offset: 0x0000F600
	public static void AddRangeOfDefaultEquipables(ListSO<Equipable> equipablesToAdd, ListSO<EquipableSelection> equipableSelectionsList)
	{
		foreach (Equipable equipable in equipablesToAdd.value)
		{
			equipableSelectionsList.Add(new EquipableSelection(equipable, 0, 0, 0));
		}
	}

	// Token: 0x06000374 RID: 884 RVA: 0x0001145C File Offset: 0x0000F65C
	public static Color GetTintColor(this EquipableSelection selection)
	{
		if (selection == null)
		{
			return Color.white;
		}
		if (selection.useCustomColor)
		{
			return selection.customColor;
		}
		Equipable equipable = selection.equipable;
		EquipableColor equipableColor = equipable as EquipableColor;
		Color color;
		if (equipableColor == null)
		{
			EquipablePart equipablePart = equipable as EquipablePart;
			if (equipablePart == null)
			{
				color = Color.white;
			}
			else
			{
				color = ((equipablePart.colors.Count > 0) ? equipablePart.colors[Mathf.Clamp(selection.colorVariant, 0, equipablePart.colors.Count - 1)] : Color.white);
			}
		}
		else
		{
			color = equipableColor.slotsAndColor.color;
		}
		return color;
	}
}
