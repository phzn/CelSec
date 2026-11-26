using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000193 RID: 403
	public class OutlineSkeletonGraphic : MonoBehaviour
	{
		// Token: 0x06000A6D RID: 2669 RVA: 0x0002B576 File Offset: 0x00029776
		private void OnEnable()
		{
			if (this.skeletonGraphic == null)
			{
				this.skeletonGraphic = base.GetComponent<SkeletonGraphic>();
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0002B592 File Offset: 0x00029792
		public void EnableOutlineRendering()
		{
			this.skeletonGraphic.material = this.materialWithOutline;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0002B5A5 File Offset: 0x000297A5
		public void DisableOutlineRendering()
		{
			this.skeletonGraphic.material = this.materialWithoutOutline;
		}

		// Token: 0x04000921 RID: 2337
		public SkeletonGraphic skeletonGraphic;

		// Token: 0x04000922 RID: 2338
		public Material materialWithoutOutline;

		// Token: 0x04000923 RID: 2339
		public Material materialWithOutline;
	}
}
