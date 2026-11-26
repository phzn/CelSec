using System;
using UnityEngine;

// Token: 0x02000073 RID: 115
public class FlipX : StateMachineBehaviour
{
	// Token: 0x0600038B RID: 907 RVA: 0x00011ADD File Offset: 0x0000FCDD
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.triggerState == FlipX.State.Enter)
		{
			this.Flip(animator);
		}
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00011AEE File Offset: 0x0000FCEE
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.triggerState == FlipX.State.Exit)
		{
			this.Flip(animator);
		}
	}

	// Token: 0x0600038D RID: 909 RVA: 0x00011B00 File Offset: 0x0000FD00
	private void Flip(Animator animator)
	{
		Vector3 localScale = animator.transform.parent.localScale;
		localScale.x = (this.desiredFlipState ? (-Mathf.Abs(localScale.x)) : Mathf.Abs(localScale.x));
		animator.transform.parent.localScale = localScale;
	}

	// Token: 0x04000321 RID: 801
	[SerializeField]
	private bool desiredFlipState;

	// Token: 0x04000322 RID: 802
	[SerializeField]
	private FlipX.State triggerState;

	// Token: 0x020001F2 RID: 498
	[Serializable]
	public enum State
	{
		// Token: 0x04000A5E RID: 2654
		Enter,
		// Token: 0x04000A5F RID: 2655
		Exit
	}
}
