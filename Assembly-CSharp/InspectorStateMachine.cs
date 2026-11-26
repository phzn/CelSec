using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;

// Token: 0x02000164 RID: 356
public class InspectorStateMachine : MonoBehaviour, ILoggable
{
	// Token: 0x17000178 RID: 376
	// (get) Token: 0x06000985 RID: 2437 RVA: 0x00026F06 File Offset: 0x00025106
	// (set) Token: 0x06000986 RID: 2438 RVA: 0x00026F0E File Offset: 0x0002510E
	public bool debugMessages { get; private set; }

	// Token: 0x06000987 RID: 2439 RVA: 0x00026F18 File Offset: 0x00025118
	private void Awake()
	{
		this._states = (from x in base.transform.GetAllChildren()
			where x.name.Contains("State")
			select x.gameObject).ToList<GameObject>();
		if (this._states.Where<GameObject>((GameObject x) => x.activeInHierarchy).Count<GameObject>() > 1)
		{
			this._states.ForEach(delegate(GameObject x)
			{
				x.SetActive(false);
			});
			this._states.First<GameObject>().SetActive(true);
			Debug.LogWarning("State machine " + base.name + " has more than one active state. Deactivating all states except the first state.", base.gameObject);
		}
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x00027010 File Offset: 0x00025210
	public void SetState(GameObject targetState)
	{
		if (!this._states.Contains(targetState))
		{
			throw new Exception("State " + targetState.name + " is not a valid state in this state machine.");
		}
		this._states.ForEach(delegate(GameObject x)
		{
			x.SetActive(x == targetState);
		});
		this.Log(targetState.name ?? "", "SetState");
	}

	// Token: 0x04000812 RID: 2066
	private List<GameObject> _states;
}
