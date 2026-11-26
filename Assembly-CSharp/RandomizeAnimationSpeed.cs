using System;
using UnityEngine;

// Token: 0x020000E1 RID: 225
public class RandomizeAnimationSpeed : StateMachineBehaviour
{
	// Token: 0x06000656 RID: 1622 RVA: 0x0001C3FC File Offset: 0x0001A5FC
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!this.isInitialized)
		{
			float speed = animator.speed;
			float num = Random.Range(speed - this._amount, speed + this._amount);
			animator.speed = num;
			this.isInitialized = true;
		}
	}

	// Token: 0x04000551 RID: 1361
	[SerializeField]
	private float _amount;

	// Token: 0x04000552 RID: 1362
	private bool isInitialized;
}
