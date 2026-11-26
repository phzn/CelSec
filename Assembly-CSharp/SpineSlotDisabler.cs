using System;
using System.Linq;
using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000117 RID: 279
public class SpineSlotDisabler : MonoBehaviour
{
	// Token: 0x06000791 RID: 1937 RVA: 0x00020C00 File Offset: 0x0001EE00
	public void DisableSlot()
	{
		if (this._skeletonMecanim == null || this._skeletonMecanim.Skeleton == null)
		{
			Debug.LogError("SkeletonMecanim or skeleton is not set.");
			return;
		}
		this._skeletonMecanim.Skeleton.Slots.Where<Slot>((Slot slot) => slot.Bone == this._skeletonMecanim.Skeleton.FindBone(this._boneName)).ToList<Slot>().ForEach(delegate(Slot slot)
		{
			slot.Attachment = null;
		});
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00020C80 File Offset: 0x0001EE80
	private ValueDropdownList<string> GetBoneNames()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
		if (this._skeletonMecanim != null && this._skeletonMecanim.Skeleton != null)
		{
			using (ExposedList<Bone>.Enumerator enumerator = this._skeletonMecanim.Skeleton.Bones.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Bone bone = enumerator.Current;
					valueDropdownList.Add(bone.Data.Name);
				}
				return valueDropdownList;
			}
		}
		Debug.LogWarning("SkeletonMecanim or skeleton is not assigned.");
		return valueDropdownList;
	}

	// Token: 0x04000665 RID: 1637
	[SerializeField]
	private SkeletonMecanim _skeletonMecanim;

	// Token: 0x04000666 RID: 1638
	[SerializeField]
	private string _boneName = "";
}
