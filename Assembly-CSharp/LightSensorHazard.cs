using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000166 RID: 358
public class LightSensorHazard : MonoBehaviour
{
	// Token: 0x0600098C RID: 2444 RVA: 0x000270D8 File Offset: 0x000252D8
	public void ResetAfterDelayAndBlockersAreCleared()
	{
		Timing.RunCoroutine(this._ResetAfterDelayAndBlockersAreCleared().CancelWith(base.gameObject));
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x000270F1 File Offset: 0x000252F1
	private IEnumerator<float> _ResetAfterDelayAndBlockersAreCleared()
	{
		yield return Timing.WaitUntilTrue(() => this._blockers.All<BoolRef>((BoolRef x) => !x.value));
		yield return Timing.WaitForSeconds(this._resetDelay);
		this._stateMachine.SetState(this._offState);
		yield break;
	}

	// Token: 0x04000816 RID: 2070
	[SerializeField]
	private List<BoolRef> _blockers = new List<BoolRef>();

	// Token: 0x04000817 RID: 2071
	[SerializeField]
	private float _resetDelay = 10f;

	// Token: 0x04000818 RID: 2072
	[SerializeField]
	private InspectorStateMachine _stateMachine;

	// Token: 0x04000819 RID: 2073
	[SerializeField]
	private GameObject _offState;
}
