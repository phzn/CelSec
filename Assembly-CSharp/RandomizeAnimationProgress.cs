using System;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public class RandomizeAnimationProgress : StateMachineBehaviour
{
	// Token: 0x06000654 RID: 1620 RVA: 0x0001C3AC File Offset: 0x0001A5AC
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!this.isInitialized)
		{
			float num = Random.Range(0f, stateInfo.length);
			animator.Play(stateInfo.fullPathHash, layerIndex, num / stateInfo.length);
			this.isInitialized = true;
		}
	}

	// Token: 0x04000550 RID: 1360
	private bool isInitialized;
}
