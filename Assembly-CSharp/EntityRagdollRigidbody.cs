using System;
using MEC;
using Spine.Unity.Examples;
using UnityEngine;
using UnityEngine.AI;
using WorkflowSO;

// Token: 0x02000065 RID: 101
public class EntityRagdollRigidbody : MonoBehaviour
{
	// Token: 0x0600030E RID: 782 RVA: 0x00010708 File Offset: 0x0000E908
	public void EnableRagdoll()
	{
		SkeletonRagdoll2D componentInChildren = base.GetComponentInChildren<SkeletonRagdoll2D>(true);
		componentInChildren.gameObject.gameObject.SetActive(true);
		base.transform.SetParent(null);
		if (this._sourceRigidbody != null)
		{
			componentInChildren.SetStartingVelocity(this._sourceRigidbody, this._startingVelocityRandomness);
		}
		else if (this._sourceNavMeshAgent != null)
		{
			componentInChildren.SetStartingVelocityNavMeshAgent(this._sourceNavMeshAgent, this._startingVelocityRandomness);
		}
		else
		{
			Debug.LogError("No source Rigidbody2D or NavMeshAgent found to set starting velocity of ragdoll");
		}
		Animator componentInChildren2 = this._graphicsGO.GetComponentInChildren<Animator>();
		Animator component = componentInChildren.GetComponent<Animator>();
		this._animatorSynchronizer.SynchronizeAnimators(componentInChildren2, component);
		this._ragdollTintSetter.Fade(Color.white, this._brownoutColor, this._brownOutDuration.value);
		Timing.CallDelayed(this._fadeOutDelay.value, delegate
		{
			this._ragdollTintSetter.FadeOut(this._fadeOutDuration.value);
		}, base.gameObject);
		Timing.CallDelayed(this._fadeOutDelay.value + this._fadeOutDuration.value, delegate
		{
			Object.Destroy(base.gameObject);
		}, base.gameObject);
	}

	// Token: 0x040002D3 RID: 723
	[SerializeField]
	private FloatRef _brownOutDuration;

	// Token: 0x040002D4 RID: 724
	[SerializeField]
	private FloatRef _fadeOutDuration;

	// Token: 0x040002D5 RID: 725
	[SerializeField]
	private FloatRef _fadeOutDelay;

	// Token: 0x040002D6 RID: 726
	[SerializeField]
	private Color _brownoutColor;

	// Token: 0x040002D7 RID: 727
	[SerializeField]
	private float _startingVelocityRandomness;

	// Token: 0x040002D8 RID: 728
	[SerializeField]
	private GameObject _graphicsGO;

	// Token: 0x040002D9 RID: 729
	[SerializeField]
	private Rigidbody2D _sourceRigidbody;

	// Token: 0x040002DA RID: 730
	[SerializeField]
	private NavMeshAgent _sourceNavMeshAgent;

	// Token: 0x040002DB RID: 731
	[SerializeField]
	private AnimatorSynchronizer _animatorSynchronizer;

	// Token: 0x040002DC RID: 732
	[SerializeField]
	private SkeletonTintSetter _ragdollTintSetter;
}
