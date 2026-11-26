using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000101 RID: 257
public class SimpleActivenessStatemachine : MonoBehaviour
{
	// Token: 0x0600071C RID: 1820 RVA: 0x0001F9C8 File Offset: 0x0001DBC8
	private void Awake()
	{
		foreach (SimpleActivenessStatemachine.State state in this._states)
		{
			state.ManualAwake();
		}
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x0001FA18 File Offset: 0x0001DC18
	private void Update()
	{
		foreach (SimpleActivenessStatemachine.State state in this._states)
		{
			state.ManualUpdate();
		}
	}

	// Token: 0x0400061B RID: 1563
	[SerializeField]
	private List<SimpleActivenessStatemachine.State> _states;

	// Token: 0x02000238 RID: 568
	[Serializable]
	public class State
	{
		// Token: 0x06000CC9 RID: 3273 RVA: 0x0003043A File Offset: 0x0002E63A
		public void ManualAwake()
		{
			this._isEnabled = this._activeGO.activeSelf;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00030450 File Offset: 0x0002E650
		public void ManualUpdate()
		{
			if (this._conditions.All<SimpleActivenessStatemachine.State.Condition>((SimpleActivenessStatemachine.State.Condition condition) => condition.value.value == condition.expectedValue))
			{
				if (!this._isEnabled)
				{
					this._isEnabled = true;
					this._activeGO.SetActive(true);
					return;
				}
			}
			else if (this._isEnabled)
			{
				this._isEnabled = false;
				this._activeGO.SetActive(false);
			}
		}

		// Token: 0x04000B16 RID: 2838
		[SerializeField]
		private GameObject _activeGO;

		// Token: 0x04000B17 RID: 2839
		[SerializeField]
		private List<SimpleActivenessStatemachine.State.Condition> _conditions;

		// Token: 0x04000B18 RID: 2840
		private bool _isEnabled;

		// Token: 0x020002A1 RID: 673
		[Serializable]
		public class Condition
		{
			// Token: 0x17000240 RID: 576
			// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00034E4B File Offset: 0x0003304B
			// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00034E53 File Offset: 0x00033053
			public BoolRef value { get; private set; }

			// Token: 0x17000241 RID: 577
			// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00034E5C File Offset: 0x0003305C
			// (set) Token: 0x06000E7B RID: 3707 RVA: 0x00034E64 File Offset: 0x00033064
			public bool expectedValue { get; private set; }
		}
	}
}
