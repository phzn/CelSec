using System;
using UnityEngine;

namespace Spine.Unity
{
	// Token: 0x0200018F RID: 399
	[DisallowMultipleComponent]
	public sealed class SkeletonAnimationFixedTimestep : MonoBehaviour
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x0002B064 File Offset: 0x00029264
		private void OnValidate()
		{
			this.skeletonAnimation = base.GetComponent<SkeletonAnimation>();
			if (this.frameDeltaTime <= 0f)
			{
				this.frameDeltaTime = 0.016666668f;
			}
			if (this.maxFrameSkip < 1)
			{
				this.maxFrameSkip = 1;
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0002B09A File Offset: 0x0002929A
		private void Awake()
		{
			this.requiresNewMesh = true;
			this.accumulatedTime = this.timeOffset;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0002B0B0 File Offset: 0x000292B0
		private void Update()
		{
			if (this.skeletonAnimation.enabled)
			{
				this.skeletonAnimation.enabled = false;
			}
			this.accumulatedTime += Time.deltaTime;
			float num = 0f;
			while (this.accumulatedTime >= this.frameDeltaTime)
			{
				num += 1f;
				if (num > (float)this.maxFrameSkip)
				{
					break;
				}
				this.accumulatedTime -= this.frameDeltaTime;
			}
			if (num > 0f)
			{
				this.skeletonAnimation.Update(num * this.frameDeltaTime);
				this.requiresNewMesh = true;
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0002B145 File Offset: 0x00029345
		private void LateUpdate()
		{
			if (this.frameskipMeshUpdate && !this.requiresNewMesh)
			{
				return;
			}
			this.skeletonAnimation.LateUpdate();
			this.requiresNewMesh = false;
		}

		// Token: 0x0400090D RID: 2317
		public SkeletonAnimation skeletonAnimation;

		// Token: 0x0400090E RID: 2318
		[Tooltip("The duration of each frame in seconds. For 12 fps: enter '1/12' in the Unity inspector.")]
		public float frameDeltaTime = 0.06666667f;

		// Token: 0x0400090F RID: 2319
		[Header("Advanced")]
		[Tooltip("The maximum number of fixed timesteps. If the game framerate drops below the If the framerate is consistently faster than the limited frames, this does nothing.")]
		public int maxFrameSkip = 4;

		// Token: 0x04000910 RID: 2320
		[Tooltip("If enabled, the Skeleton mesh will be updated only on the same frame when the animation and skeleton are updated. Disable this or call SkeletonAnimation.LateUpdate yourself if you are modifying the Skeleton using other components that don't run in the same fixed timestep.")]
		public bool frameskipMeshUpdate = true;

		// Token: 0x04000911 RID: 2321
		[Tooltip("This is the amount the internal accumulator starts with. Set it to some fraction of your frame delta time if you want to stagger updates between multiple skeletons.")]
		public float timeOffset;

		// Token: 0x04000912 RID: 2322
		private float accumulatedTime;

		// Token: 0x04000913 RID: 2323
		private bool requiresNewMesh;
	}
}
