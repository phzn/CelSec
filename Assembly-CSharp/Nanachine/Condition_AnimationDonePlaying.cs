using System;
using UnityEngine;

namespace Nanachine
{
	// Token: 0x0200019B RID: 411
	public class Condition_AnimationDonePlaying : Condition
	{
		// Token: 0x06000A9B RID: 2715 RVA: 0x0002C1A0 File Offset: 0x0002A3A0
		private void Awake()
		{
			this._animationStateHash = Animator.StringToHash(this._targetState);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0002C1B4 File Offset: 0x0002A3B4
		public override bool Check()
		{
			AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(this._layerIndex);
			return currentAnimatorStateInfo.shortNameHash != this._animationStateHash || currentAnimatorStateInfo.normalizedTime >= 1f;
		}

		// Token: 0x04000953 RID: 2387
		[SerializeField]
		private Animator _animator;

		// Token: 0x04000954 RID: 2388
		[SerializeField]
		private string _targetState;

		// Token: 0x04000955 RID: 2389
		[SerializeField]
		private int _layerIndex;

		// Token: 0x04000956 RID: 2390
		private int _animationStateHash;
	}
}
