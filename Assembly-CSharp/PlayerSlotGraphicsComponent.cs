using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000D0 RID: 208
public class PlayerSlotGraphicsComponent : SerializedMonoBehaviour, ILoggable
{
	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000609 RID: 1545 RVA: 0x0001B014 File Offset: 0x00019214
	// (set) Token: 0x0600060A RID: 1546 RVA: 0x0001B01C File Offset: 0x0001921C
	public bool debugMessages { get; private set; }

	// Token: 0x0600060B RID: 1547 RVA: 0x0001B025 File Offset: 0x00019225
	private void OnEnable()
	{
		this._playerEquippedEquippables.OnChange_Register(new Action<ListSO<EquipableSelection>>(this.RegererateSkinAtEndOfFrame));
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x0001B03E File Offset: 0x0001923E
	private void OnDisable()
	{
		this._playerEquippedEquippables.OnChange_Unregister(new Action<ListSO<EquipableSelection>>(this.RegererateSkinAtEndOfFrame));
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x0001B057 File Offset: 0x00019257
	private void LateUpdate()
	{
		this.UpdateSlotColors();
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x0001B060 File Offset: 0x00019260
	public void UpdateSlotColors()
	{
		this.Log("", "UpdateSlotColors");
		foreach (EquipableSelection equipableSelection in this._playerEquippedEquippables.value)
		{
			Color color = default(Color);
			List<StringSO> list = null;
			EquipableColor equipableColor = equipableSelection.equipable as EquipableColor;
			if (equipableColor != null)
			{
				color = equipableColor.slotsAndColor.color;
				list = equipableColor.slotsAndColor.slotNames;
			}
			else
			{
				EquipablePart equipablePart = equipableSelection.equipable as EquipablePart;
				if (equipablePart != null)
				{
					if (equipablePart.colors.Count <= 0)
					{
						color = Color.white;
					}
					else
					{
						color = equipablePart.colors[equipableSelection.colorVariant];
					}
					list = equipablePart.targetSlots.ToList<StringSO>();
				}
			}
			if (equipableSelection.useCustomColor)
			{
				color = equipableSelection.customColor;
			}
			this.Log(string.Format("Updating {0} to {1}", equipableSelection.equipable.name, color), "UpdateSlotColors");
			foreach (StringSO stringSO in list)
			{
				Slot slot = this._skeletonMecanim.skeleton.FindSlot(stringSO.value);
				if (slot == null)
				{
					Debug.LogError(string.Format("Slot '{0}' not found in skeleton.", stringSO), equipableSelection.equipable);
				}
				else
				{
					slot.SetColor(color);
				}
			}
		}
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x0001B20C File Offset: 0x0001940C
	public void RegererateSkinAtEndOfFrame(ListSO<EquipableSelection> _)
	{
		this.UpdateSlotColors();
	}

	// Token: 0x04000505 RID: 1285
	[SerializeField]
	private ListSO<EquipableSelection> _playerEquippedEquippables;

	// Token: 0x04000506 RID: 1286
	[SerializeField]
	private SkeletonMecanim _skeletonMecanim;
}
