using System;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

namespace Nanachine
{
	// Token: 0x020001A3 RID: 419
	public class StateMachine : MonoBehaviour, ILoggable
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x0002C63B File Offset: 0x0002A83B
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x0002C643 File Offset: 0x0002A843
		public bool debugMessages { get; private set; }

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002C64C File Offset: 0x0002A84C
		private void OnEnable()
		{
			Timing.CallDelayed(0f, delegate
			{
				this.Log(string.Format("Starting with initial state: {0}", this._initialState), "OnEnable");
				State[] componentsInChildren = base.GetComponentsInChildren<State>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.SetActive(false);
				}
				this._currentState = this._initialState;
				this._currentState.OnEnter();
				this._currentState.InvokeOnEnterOnAllConditions();
				this._currentState.gameObject.SetActive(true);
			}, base.gameObject);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0002C66C File Offset: 0x0002A86C
		private void Update()
		{
			if (this._currentState == null)
			{
				return;
			}
			State currentState = this._currentState;
			this._currentState = this._currentState.GetNextStateFromTransitions();
			this._currentState.OnUpdate();
			if (this._currentState != currentState)
			{
				currentState.OnExit();
				currentState.gameObject.SetActive(false);
				this._currentState.OnEnter();
				this._currentState.InvokeOnEnterOnAllConditions();
				this._currentState.gameObject.SetActive(true);
				Event<State> onStateExit = this._OnStateExit;
				if (onStateExit != null)
				{
					onStateExit.Invoke(currentState);
				}
				Event<State> onStateEnter = this._OnStateEnter;
				if (onStateEnter != null)
				{
					onStateEnter.Invoke(this._currentState);
				}
				this.Log(string.Concat(new string[]
				{
					"State change: '",
					currentState.name,
					"' -> '",
					this._currentState.name,
					"'"
				}), "Update");
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0002C763 File Offset: 0x0002A963
		private void FixedUpdate()
		{
			if (this._currentState == null)
			{
				return;
			}
			this._currentState.OnFixedUpdate();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0002C780 File Offset: 0x0002A980
		public void SetState(State state)
		{
			State currentState = this._currentState;
			this._currentState = state;
			if (this._currentState != currentState)
			{
				currentState.OnExit();
				currentState.gameObject.SetActive(false);
				this._currentState.OnEnter();
				this._currentState.InvokeOnEnterOnAllConditions();
				this._currentState.gameObject.SetActive(true);
				Event<State> onStateExit = this._OnStateExit;
				if (onStateExit != null)
				{
					onStateExit.Invoke(currentState);
				}
				Event<State> onStateEnter = this._OnStateEnter;
				if (onStateEnter != null)
				{
					onStateEnter.Invoke(this._currentState);
				}
				this.Log(string.Concat(new string[]
				{
					"State change: '",
					currentState.name,
					"' -> '",
					this._currentState.name,
					"'"
				}), "SetState");
			}
		}

		// Token: 0x04000973 RID: 2419
		[SerializeField]
		private State _initialState;

		// Token: 0x04000974 RID: 2420
		[SerializeField]
		private Event<State> _OnStateEnter;

		// Token: 0x04000975 RID: 2421
		[SerializeField]
		private Event<State> _OnStateExit;

		// Token: 0x04000976 RID: 2422
		private State _currentState;
	}
}
