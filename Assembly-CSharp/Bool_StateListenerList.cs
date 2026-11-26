using System;
using System.Collections.Generic;
using System.Linq;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000022 RID: 34
public class Bool_StateListenerList : MonoBehaviour, ILoggable
{
	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060000C1 RID: 193 RVA: 0x000052A2 File Offset: 0x000034A2
	// (set) Token: 0x060000C2 RID: 194 RVA: 0x000052AA File Offset: 0x000034AA
	public bool debugMessages { get; private set; }

	// Token: 0x060000C3 RID: 195 RVA: 0x000052B4 File Offset: 0x000034B4
	private void OnEnable()
	{
		foreach (BoolRef boolRef in this._values)
		{
			boolRef.OnChange_Register(new Action<bool>(this.Evaluate), false);
		}
		this.Evaluate();
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00005318 File Offset: 0x00003518
	private void OnDisable()
	{
		foreach (BoolRef boolRef in this._values)
		{
			boolRef.OnChange_Unregister(new Action<bool>(this.Evaluate));
		}
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00005374 File Offset: 0x00003574
	private void Evaluate(bool _)
	{
		this.Evaluate();
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000537C File Offset: 0x0000357C
	private void Evaluate()
	{
		bool flag = false;
		try
		{
			if (this._type == Bool_StateListenerList.Type.All_True)
			{
				flag = this._values.All<BoolRef>((BoolRef x) => x.value);
			}
			else if (this._type == Bool_StateListenerList.Type.Any_True)
			{
				flag = this._values.Any<BoolRef>((BoolRef x) => x.value);
			}
			else if (this._type == Bool_StateListenerList.Type.No_True)
			{
				flag = this._values.All<BoolRef>((BoolRef x) => !x.value);
			}
			flag = (this._invert ? (!flag) : flag);
			bool flag2 = flag;
			bool? currentValue = this._currentValue;
			if (!((flag2 == currentValue.GetValueOrDefault()) & (currentValue != null)))
			{
				this._currentValue = new bool?(flag);
				this.Log(string.Format("Invoking event with value: {0}", flag), "Evaluate");
				this._onChange.Invoke(flag);
			}
		}
		catch (Exception)
		{
			throw new Exception(string.Format("'{0}' failed invoking its event with bool: {1}", base.name, flag));
		}
	}

	// Token: 0x040000E4 RID: 228
	[SerializeField]
	private Bool_StateListenerList.Type _type;

	// Token: 0x040000E5 RID: 229
	[SerializeField]
	private bool _invert;

	// Token: 0x040000E6 RID: 230
	[SerializeField]
	private List<BoolRef> _values;

	// Token: 0x040000E7 RID: 231
	[SerializeField]
	private ExtEvent<bool> _onChange;

	// Token: 0x040000E9 RID: 233
	private bool? _currentValue;

	// Token: 0x020001BD RID: 445
	public enum Type
	{
		// Token: 0x040009C1 RID: 2497
		All_True,
		// Token: 0x040009C2 RID: 2498
		Any_True,
		// Token: 0x040009C3 RID: 2499
		No_True
	}
}
