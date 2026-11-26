using System;
using System.Collections.Generic;
using QuickLog;
using UnityEngine;

// Token: 0x020000DF RID: 223
public class RandomizeAnimationClip : StateMachineBehaviour, ILoggable
{
	// Token: 0x170000FF RID: 255
	// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001C24B File Offset: 0x0001A44B
	// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001C253 File Offset: 0x0001A453
	public bool debugMessages { get; private set; }

	// Token: 0x06000652 RID: 1618 RVA: 0x0001C25C File Offset: 0x0001A45C
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this._overrideController == null)
		{
			this.Log("Creating new override controller", "OnStateEnter");
			this._overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
			animator.runtimeAnimatorController = this._overrideController;
			AnimatorClipInfo[] currentAnimatorClipInfo = animator.GetCurrentAnimatorClipInfo(layerIndex);
			if (currentAnimatorClipInfo.Length != 0)
			{
				this._originalClip = currentAnimatorClipInfo[0].clip;
			}
		}
		AnimationClip animationClip = null;
		switch (this.randomizationMode)
		{
		case RandomizeAnimationClip.RandomizationMode.RandomizeEveryTime:
			animationClip = this._clips.GetRandom<AnimationClip>();
			break;
		case RandomizeAnimationClip.RandomizationMode.RandomizeOnce:
			if (this._cachedRandomClip == null)
			{
				this._cachedRandomClip = this._clips.GetRandom<AnimationClip>();
			}
			animationClip = this._cachedRandomClip;
			break;
		case RandomizeAnimationClip.RandomizationMode.ChanceToRandomize:
			if (Random.value <= this.randomizeChance)
			{
				animationClip = this._clips.GetRandom<AnimationClip>();
			}
			else
			{
				animationClip = this._originalClip;
			}
			break;
		}
		if (animationClip != null)
		{
			this.Log(string.Concat(new string[]
			{
				"Replacing clip '",
				this._originalClip.name,
				"' with '",
				animationClip.name,
				"'"
			}), "OnStateEnter");
			this._overrideController[this._originalClip] = animationClip;
		}
	}

	// Token: 0x04000549 RID: 1353
	[SerializeField]
	[Tooltip("List of animation clips to randomize.")]
	private List<AnimationClip> _clips;

	// Token: 0x0400054A RID: 1354
	[SerializeField]
	[Tooltip("Select the randomization mode.")]
	private RandomizeAnimationClip.RandomizationMode randomizationMode;

	// Token: 0x0400054B RID: 1355
	[SerializeField]
	[Range(0f, 1f)]
	private float randomizeChance = 0.5f;

	// Token: 0x0400054C RID: 1356
	private AnimatorOverrideController _overrideController;

	// Token: 0x0400054D RID: 1357
	private AnimationClip _originalClip;

	// Token: 0x0400054F RID: 1359
	private AnimationClip _cachedRandomClip;

	// Token: 0x02000229 RID: 553
	public enum RandomizationMode
	{
		// Token: 0x04000AF0 RID: 2800
		RandomizeEveryTime,
		// Token: 0x04000AF1 RID: 2801
		RandomizeOnce,
		// Token: 0x04000AF2 RID: 2802
		ChanceToRandomize
	}
}
