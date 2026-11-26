using System;
using System.Linq;
using UnityEngine;

// Token: 0x0200011F RID: 287
public class StateMachineEvent : StateMachineBehaviour
{
	// Token: 0x060007B9 RID: 1977 RVA: 0x0002140A File Offset: 0x0001F60A
	public void Initialize(StateMachineEvent.EventType type, string eventName, float time, StateMachineEvent.EventLocation eventLocation)
	{
		this._type = type;
		this._eventName = eventName;
		this._time = time;
		this._eventLocation = eventLocation;
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x00021429 File Offset: 0x0001F629
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		this._previousTime = -1f;
		this._previousLoopIndex = -1;
		this._previousLoopTime = -1f;
		if (this._type == StateMachineEvent.EventType.OnEnter)
		{
			this.InvokeMatchingEvents(animator);
		}
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x00021458 File Offset: 0x0001F658
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this._type == StateMachineEvent.EventType.OnUpdate)
		{
			this.InvokeMatchingEvents(animator);
		}
		if (this._type == StateMachineEvent.EventType.OnTime)
		{
			float normalizedTime = stateInfo.normalizedTime;
			int num = (stateInfo.loop ? Mathf.FloorToInt(normalizedTime) : 0);
			float num2 = (stateInfo.loop ? (normalizedTime - (float)num) : normalizedTime);
			if (num != this._previousLoopIndex || num2 < this._previousLoopTime)
			{
				this._previousTime = -1f;
			}
			this._previousLoopIndex = num;
			this._previousLoopTime = num2;
			if (this._previousTime < this._time && num2 >= this._time)
			{
				this.InvokeMatchingEvents(animator);
				this._previousTime = num2;
			}
		}
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x00021505 File Offset: 0x0001F705
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this._type == StateMachineEvent.EventType.OnExit)
		{
			this.InvokeMatchingEvents(animator);
		}
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00021518 File Offset: 0x0001F718
	private void InvokeMatchingEvents(Animator animator)
	{
		global::AnimationEvent[] array;
		switch (this._eventLocation)
		{
		case StateMachineEvent.EventLocation.EventOnChild:
			array = animator.GetComponentsInChildren<global::AnimationEvent>();
			break;
		case StateMachineEvent.EventLocation.EventOnParent:
			array = animator.GetComponentsInParent<global::AnimationEvent>();
			break;
		case StateMachineEvent.EventLocation.EventOnSelf:
			array = animator.GetComponents<global::AnimationEvent>();
			break;
		default:
			throw new NotImplementedException();
		}
		foreach (global::AnimationEvent animationEvent in array.Where<global::AnimationEvent>((global::AnimationEvent x) => x.eventName == this._eventName))
		{
			if (animationEvent != null)
			{
				animationEvent.Invoke();
			}
		}
	}

	// Token: 0x04000685 RID: 1669
	[SerializeField]
	private StateMachineEvent.EventType _type;

	// Token: 0x04000686 RID: 1670
	[SerializeField]
	private string _eventName;

	// Token: 0x04000687 RID: 1671
	[SerializeField]
	[Range(0f, 1f)]
	private float _time;

	// Token: 0x04000688 RID: 1672
	[SerializeField]
	private StateMachineEvent.EventLocation _eventLocation;

	// Token: 0x04000689 RID: 1673
	private float _previousTime;

	// Token: 0x0400068A RID: 1674
	private int _previousLoopIndex;

	// Token: 0x0400068B RID: 1675
	private float _previousLoopTime;

	// Token: 0x02000254 RID: 596
	public enum EventType
	{
		// Token: 0x04000B55 RID: 2901
		OnEnter,
		// Token: 0x04000B56 RID: 2902
		OnExit,
		// Token: 0x04000B57 RID: 2903
		OnUpdate,
		// Token: 0x04000B58 RID: 2904
		OnTime
	}

	// Token: 0x02000255 RID: 597
	public enum EventLocation
	{
		// Token: 0x04000B5A RID: 2906
		EventOnChild,
		// Token: 0x04000B5B RID: 2907
		EventOnParent,
		// Token: 0x04000B5C RID: 2908
		EventOnSelf
	}
}
