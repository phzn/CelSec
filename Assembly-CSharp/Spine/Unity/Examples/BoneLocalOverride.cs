using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000192 RID: 402
	public class BoneLocalOverride : MonoBehaviour
	{
		// Token: 0x06000A6A RID: 2666 RVA: 0x0002B3F8 File Offset: 0x000295F8
		private void Awake()
		{
			this.spineComponent = base.GetComponent<ISkeletonAnimation>();
			if (this.spineComponent == null)
			{
				base.enabled = false;
				return;
			}
			this.spineComponent.UpdateLocal += this.OverrideLocal;
			if (this.bone == null)
			{
				base.enabled = false;
				return;
			}
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0002B448 File Offset: 0x00029648
		private void OverrideLocal(ISkeletonAnimation animated)
		{
			if (this.bone == null || this.bone.Data.Name != this.boneName)
			{
				if (string.IsNullOrEmpty(this.boneName))
				{
					return;
				}
				this.bone = this.spineComponent.Skeleton.FindBone(this.boneName);
				if (this.bone == null)
				{
					Debug.LogFormat("Cannot find bone: '{0}'", new object[] { this.boneName });
					return;
				}
			}
			if (this.overridePosition)
			{
				this.bone.X = Mathf.Lerp(this.bone.X, this.localPosition.x, this.alpha);
				this.bone.Y = Mathf.Lerp(this.bone.Y, this.localPosition.y, this.alpha);
			}
			if (this.overrideRotation)
			{
				this.bone.Rotation = Mathf.Lerp(this.bone.Rotation, this.rotation, this.alpha);
			}
		}

		// Token: 0x04000919 RID: 2329
		[SpineBone("", "", true, false)]
		public string boneName;

		// Token: 0x0400091A RID: 2330
		[Space]
		[Range(0f, 1f)]
		public float alpha = 1f;

		// Token: 0x0400091B RID: 2331
		[Space]
		public bool overridePosition = true;

		// Token: 0x0400091C RID: 2332
		public Vector2 localPosition;

		// Token: 0x0400091D RID: 2333
		[Space]
		public bool overrideRotation = true;

		// Token: 0x0400091E RID: 2334
		[Range(0f, 360f)]
		public float rotation;

		// Token: 0x0400091F RID: 2335
		private ISkeletonAnimation spineComponent;

		// Token: 0x04000920 RID: 2336
		private Bone bone;
	}
}
