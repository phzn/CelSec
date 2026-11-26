using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nanachine
{
	// Token: 0x020001A4 RID: 420
	public class State : MonoBehaviour
	{
		// Token: 0x06000ABC RID: 2748 RVA: 0x0002C8DC File Offset: 0x0002AADC
		public void InvokeOnEnterOnAllConditions()
		{
			Condition[] componentsInChildren = base.GetComponentsInChildren<Condition>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].OnParentStateEnter();
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0002C906 File Offset: 0x0002AB06
		public virtual void OnEnter()
		{
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0002C908 File Offset: 0x0002AB08
		public virtual void OnExit()
		{
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0002C90A File Offset: 0x0002AB0A
		public virtual void OnUpdate()
		{
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002C90C File Offset: 0x0002AB0C
		public virtual void OnFixedUpdate()
		{
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002C90E File Offset: 0x0002AB0E
		public State GetNextStateFromTransitions()
		{
			Transition transition2 = this._transitions.FirstOrDefault<Transition>((Transition transition) => transition.condition.Check());
			return ((transition2 != null) ? transition2.nextState : null) ?? this;
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002C94B File Offset: 0x0002AB4B
		private void Reset()
		{
			base.gameObject.name = base.GetType().Name;
			this.AddTransition();
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0002C96C File Offset: 0x0002AB6C
		private void AddTransition()
		{
			GameObject gameObject = new GameObject("Transition_");
			GameObject gameObject2 = new GameObject("Condition");
			gameObject2.transform.SetParent(gameObject.transform, false);
			gameObject.transform.SetParent(base.transform);
			Transition transition = gameObject.AddComponent<Transition>();
			this._transitions.Add(transition);
			gameObject.transform.position = Vector3.zero;
			gameObject2.transform.position = Vector3.zero;
		}

		// Token: 0x04000978 RID: 2424
		[SerializeField]
		protected List<Transition> _transitions = new List<Transition>();
	}
}
