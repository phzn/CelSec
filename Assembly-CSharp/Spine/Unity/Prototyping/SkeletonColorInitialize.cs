using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Prototyping
{
	// Token: 0x02000190 RID: 400
	public class SkeletonColorInitialize : MonoBehaviour
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x0002B18B File Offset: 0x0002938B
		private void Start()
		{
			this.ApplySettings();
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002B194 File Offset: 0x00029394
		private void ApplySettings()
		{
			ISkeletonComponent component = base.GetComponent<ISkeletonComponent>();
			if (component != null)
			{
				Skeleton skeleton = component.Skeleton;
				skeleton.SetColor(this.skeletonColor);
				foreach (SkeletonColorInitialize.SlotSettings slotSettings in this.slotSettings)
				{
					Slot slot = skeleton.FindSlot(slotSettings.slot);
					if (slot != null)
					{
						slot.SetColor(slotSettings.color);
					}
				}
			}
		}

		// Token: 0x04000914 RID: 2324
		public Color skeletonColor = Color.white;

		// Token: 0x04000915 RID: 2325
		public List<SkeletonColorInitialize.SlotSettings> slotSettings = new List<SkeletonColorInitialize.SlotSettings>();

		// Token: 0x02000295 RID: 661
		[Serializable]
		public class SlotSettings
		{
			// Token: 0x04000C0A RID: 3082
			[SpineSlot("", "", false, true, false)]
			public string slot = string.Empty;

			// Token: 0x04000C0B RID: 3083
			public Color color = Color.white;
		}
	}
}
