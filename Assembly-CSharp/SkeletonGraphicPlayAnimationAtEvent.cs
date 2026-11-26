using System;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000111 RID: 273
public class SkeletonGraphicPlayAnimationAtEvent : MonoBehaviour
{
	// Token: 0x0600077C RID: 1916 RVA: 0x0002094F File Offset: 0x0001EB4F
	public void PlayAnimationLooping(string animation)
	{
		this.skeletonGraphic.AnimationState.SetAnimation(this.trackIndex, animation, true).TimeScale = this.playbackSpeed;
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x00020974 File Offset: 0x0001EB74
	public void PlayAnimationOnce(string animation)
	{
		this.skeletonGraphic.AnimationState.SetAnimation(this.trackIndex, animation, false).TimeScale = this.playbackSpeed;
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x00020999 File Offset: 0x0001EB99
	public void ClearTrack()
	{
		this.skeletonGraphic.AnimationState.ClearTrack(this.trackIndex);
	}

	// Token: 0x0400065A RID: 1626
	public SkeletonGraphic skeletonGraphic;

	// Token: 0x0400065B RID: 1627
	public int trackIndex;

	// Token: 0x0400065C RID: 1628
	public float playbackSpeed = 1f;
}
