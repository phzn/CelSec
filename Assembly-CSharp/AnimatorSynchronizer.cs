using System;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class AnimatorSynchronizer : MonoBehaviour
{
	// Token: 0x0600008F RID: 143 RVA: 0x0000491A File Offset: 0x00002B1A
	public void SynchronizeAnimators(Animator sourceAnimator, Animator destinationAnimator)
	{
		this.CopyAnimatorParameters(sourceAnimator, destinationAnimator);
		this.SynchronizeAnimatorState(sourceAnimator, destinationAnimator);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0000492C File Offset: 0x00002B2C
	private void CopyAnimatorParameters(Animator source, Animator dest)
	{
		foreach (AnimatorControllerParameter animatorControllerParameter in source.parameters)
		{
			AnimatorControllerParameterType type = animatorControllerParameter.type;
			switch (type)
			{
			case AnimatorControllerParameterType.Float:
				dest.SetFloat(animatorControllerParameter.name, source.GetFloat(animatorControllerParameter.name));
				break;
			case (AnimatorControllerParameterType)2:
				break;
			case AnimatorControllerParameterType.Int:
				dest.SetInteger(animatorControllerParameter.name, source.GetInteger(animatorControllerParameter.name));
				break;
			case AnimatorControllerParameterType.Bool:
				dest.SetBool(animatorControllerParameter.name, source.GetBool(animatorControllerParameter.name));
				break;
			default:
				if (type == AnimatorControllerParameterType.Trigger)
				{
					if (source.GetBool(animatorControllerParameter.name))
					{
						dest.SetTrigger(animatorControllerParameter.name);
					}
					else
					{
						dest.ResetTrigger(animatorControllerParameter.name);
					}
				}
				break;
			}
		}
	}

	// Token: 0x06000091 RID: 145 RVA: 0x000049F4 File Offset: 0x00002BF4
	private void SynchronizeAnimatorState(Animator source, Animator dest)
	{
		int layerCount = source.layerCount;
		for (int i = 0; i < layerCount; i++)
		{
			AnimatorStateInfo currentAnimatorStateInfo = source.GetCurrentAnimatorStateInfo(i);
			AnimatorStateInfo nextAnimatorStateInfo = source.GetNextAnimatorStateInfo(i);
			if (source.IsInTransition(i))
			{
				dest.CrossFade(nextAnimatorStateInfo.fullPathHash, 0f, i, nextAnimatorStateInfo.normalizedTime);
			}
			else
			{
				dest.Play(currentAnimatorStateInfo.fullPathHash, i, currentAnimatorStateInfo.normalizedTime);
			}
		}
		dest.Update(0f);
		dest.enabled = false;
	}
}
