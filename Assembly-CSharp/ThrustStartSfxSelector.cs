using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200012E RID: 302
public class ThrustStartSfxSelector : MonoBehaviour
{
	// Token: 0x06000816 RID: 2070 RVA: 0x000223DE File Offset: 0x000205DE
	private void Awake()
	{
		if (this.animator == null)
		{
			this.animator = base.GetComponentInParent<Animator>(true);
		}
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x000223FC File Offset: 0x000205FC
	public void Play()
	{
		if (this.animator == null)
		{
			this.animator = base.GetComponentInParent<Animator>(true);
		}
		if (this.animator != null)
		{
			int shortNameHash = this.animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
			foreach (ThrustStartSfxSelector.StateSfx stateSfx in this.stateSfx)
			{
				if (stateSfx != null && !(stateSfx.sfx == null) && !string.IsNullOrEmpty(stateSfx.stateName) && Animator.StringToHash(stateSfx.stateName) == shortNameHash)
				{
					stateSfx.sfx.Play();
					return;
				}
			}
		}
		AudioEffectSO audioEffectSO = this.defaultSfx;
		if (audioEffectSO == null)
		{
			return;
		}
		audioEffectSO.Play();
	}

	// Token: 0x040006C7 RID: 1735
	[SerializeField]
	public Animator animator;

	// Token: 0x040006C8 RID: 1736
	[SerializeField]
	public AudioEffectSO defaultSfx;

	// Token: 0x040006C9 RID: 1737
	[SerializeField]
	public List<ThrustStartSfxSelector.StateSfx> stateSfx = new List<ThrustStartSfxSelector.StateSfx>();

	// Token: 0x0200025A RID: 602
	[Serializable]
	public class StateSfx
	{
		// Token: 0x04000B67 RID: 2919
		public string stateName;

		// Token: 0x04000B68 RID: 2920
		public AudioEffectSO sfx;
	}
}
