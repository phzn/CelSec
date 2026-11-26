using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000196 RID: 406
	public class RootMotionDeltaCompensation : MonoBehaviour
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x0002BD92 File Offset: 0x00029F92
		private void Start()
		{
			if (this.rootMotion == null)
			{
				this.rootMotion = base.GetComponent<SkeletonRootMotionBase>();
			}
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0002BDAE File Offset: 0x00029FAE
		private void Update()
		{
			this.AdjustDelta();
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0002BDB8 File Offset: 0x00029FB8
		private void OnDisable()
		{
			if (this.adjustX)
			{
				this.rootMotion.rootMotionScaleX = 1f;
			}
			if (this.adjustY)
			{
				this.rootMotion.rootMotionScaleY = 1f;
			}
			if (this.allowXTranslation)
			{
				this.rootMotion.rootMotionTranslateXPerY = 0f;
			}
			if (this.allowYTranslation)
			{
				this.rootMotion.rootMotionTranslateYPerX = 0f;
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0002BE28 File Offset: 0x0002A028
		private void AdjustDelta()
		{
			Vector3 vector = this.targetPosition.position - base.transform.position;
			this.rootMotion.AdjustRootMotionToDistance(vector, this.trackIndex, this.adjustX, this.adjustY, this.minScaleX, this.maxScaleX, this.minScaleY, this.maxScaleY, this.allowXTranslation, this.allowYTranslation);
		}

		// Token: 0x04000938 RID: 2360
		[SerializeField]
		protected SkeletonRootMotionBase rootMotion;

		// Token: 0x04000939 RID: 2361
		public Transform targetPosition;

		// Token: 0x0400093A RID: 2362
		public int trackIndex;

		// Token: 0x0400093B RID: 2363
		public bool adjustX = true;

		// Token: 0x0400093C RID: 2364
		public bool adjustY = true;

		// Token: 0x0400093D RID: 2365
		public float minScaleX = -999f;

		// Token: 0x0400093E RID: 2366
		public float minScaleY = -999f;

		// Token: 0x0400093F RID: 2367
		public float maxScaleX = 999f;

		// Token: 0x04000940 RID: 2368
		public float maxScaleY = 999f;

		// Token: 0x04000941 RID: 2369
		public bool allowXTranslation;

		// Token: 0x04000942 RID: 2370
		public bool allowYTranslation = true;
	}
}
