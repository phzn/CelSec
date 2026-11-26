using System;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000071 RID: 113
[CreateAssetMenu(menuName = "ScriptableObjects/FakeTransition")]
public class FakeTransition : ScriptableObject, ILoggable
{
	// Token: 0x17000092 RID: 146
	// (get) Token: 0x06000380 RID: 896 RVA: 0x00011889 File Offset: 0x0000FA89
	// (set) Token: 0x06000381 RID: 897 RVA: 0x00011891 File Offset: 0x0000FA91
	public bool debugMessages { get; private set; }

	// Token: 0x06000382 RID: 898 RVA: 0x0001189C File Offset: 0x0000FA9C
	public void Transition()
	{
		this.Log("Starting transition with fake loading time: " + this._fakeLoadingTime.ToString(), "Transition");
		if (this._currentTransitionGO != null)
		{
			this.Log("Transition already in progress, cleaning up previous transition before starting a new one.", "Transition");
			this.CleanUpTransition();
		}
		this._currentTransitionGO = Object.Instantiate<GameObject>(this._transitionAnimationPrefab);
		Object.DontDestroyOnLoad(this._currentTransitionGO);
		this._currentTransition = this._currentTransitionGO.GetComponentInChildren<ITransitionAnimation>();
		this._currentTransition.PlayTransition_In(this._transitionTimeIn);
		this._transitionIsActive.value = true;
		Timing.CallDelayed(this._transitionTimeIn + this._fakeLoadingTime, new Action(this.TransitionOut));
	}

	// Token: 0x06000383 RID: 899 RVA: 0x00011958 File Offset: 0x0000FB58
	private void TransitionOut()
	{
		this.Log("Transitioning out after fake loading time", "TransitionOut");
		this._transitionIsActive.value = false;
		this._currentTransition.PlayTransition_Out(this._transitionTimeOut);
		this._currentTransition.OnCompleteOut += delegate
		{
			this.Log("Transition out completed, destroying transition GameObject", "TransitionOut");
			this.CleanUpTransition();
		};
	}

	// Token: 0x06000384 RID: 900 RVA: 0x000119A9 File Offset: 0x0000FBA9
	private void CleanUpTransition()
	{
		Object.Destroy(this._currentTransitionGO);
		this._currentTransitionGO = null;
		this._currentTransition = null;
	}

	// Token: 0x04000317 RID: 791
	[SerializeField]
	private GameObject _transitionAnimationPrefab;

	// Token: 0x04000318 RID: 792
	[SerializeField]
	private float _transitionTimeIn = 1f;

	// Token: 0x04000319 RID: 793
	[SerializeField]
	private float _fakeLoadingTime = 0.5f;

	// Token: 0x0400031A RID: 794
	[SerializeField]
	private float _transitionTimeOut = 0.5f;

	// Token: 0x0400031B RID: 795
	[SerializeField]
	private BoolSO _transitionIsActive;

	// Token: 0x0400031C RID: 796
	private ITransitionAnimation _currentTransition;

	// Token: 0x0400031D RID: 797
	private GameObject _currentTransitionGO;
}
