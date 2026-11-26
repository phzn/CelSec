using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000198 RID: 408
	public class SkeletonGraphicMirror : MonoBehaviour
	{
		// Token: 0x06000A8B RID: 2699 RVA: 0x0002BF2C File Offset: 0x0002A12C
		private void Awake()
		{
			this.skeletonGraphic = base.GetComponent<SkeletonGraphic>();
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0002BF3A File Offset: 0x0002A13A
		private void Start()
		{
			if (this.mirrorOnStart)
			{
				this.StartMirroring();
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0002BF4A File Offset: 0x0002A14A
		private void LateUpdate()
		{
			this.skeletonGraphic.UpdateMesh();
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0002BF57 File Offset: 0x0002A157
		private void OnDisable()
		{
			if (this.restoreOnDisable)
			{
				this.RestoreIndependentSkeleton();
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0002BF68 File Offset: 0x0002A168
		public void StartMirroring()
		{
			if (this.source == null)
			{
				return;
			}
			if (this.skeletonGraphic == null)
			{
				return;
			}
			this.skeletonGraphic.startingAnimation = string.Empty;
			if (this.originalSkeleton == null)
			{
				this.originalSkeleton = this.skeletonGraphic.Skeleton;
				this.originalFreeze = this.skeletonGraphic.freeze;
			}
			this.skeletonGraphic.Skeleton = this.source.skeleton;
			this.skeletonGraphic.freeze = true;
			if (this.overrideTexture != null)
			{
				this.skeletonGraphic.OverrideTexture = this.overrideTexture;
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0002C00E File Offset: 0x0002A20E
		public void UpdateTexture(Texture2D newOverrideTexture)
		{
			this.overrideTexture = newOverrideTexture;
			if (newOverrideTexture != null)
			{
				this.skeletonGraphic.OverrideTexture = this.overrideTexture;
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0002C031 File Offset: 0x0002A231
		public void RestoreIndependentSkeleton()
		{
			if (this.originalSkeleton == null)
			{
				return;
			}
			this.skeletonGraphic.Skeleton = this.originalSkeleton;
			this.skeletonGraphic.freeze = this.originalFreeze;
			this.skeletonGraphic.OverrideTexture = null;
			this.originalSkeleton = null;
		}

		// Token: 0x04000944 RID: 2372
		public SkeletonRenderer source;

		// Token: 0x04000945 RID: 2373
		public bool mirrorOnStart = true;

		// Token: 0x04000946 RID: 2374
		public bool restoreOnDisable = true;

		// Token: 0x04000947 RID: 2375
		private SkeletonGraphic skeletonGraphic;

		// Token: 0x04000948 RID: 2376
		private Skeleton originalSkeleton;

		// Token: 0x04000949 RID: 2377
		private bool originalFreeze;

		// Token: 0x0400094A RID: 2378
		private Texture2D overrideTexture;
	}
}
