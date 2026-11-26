using System;
using ExtEvents;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000021 RID: 33
public class Bool_StateListener : MonoBehaviour, ILoggable, ISelfValidator
{
	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060000BA RID: 186 RVA: 0x0000513D File Offset: 0x0000333D
	// (set) Token: 0x060000BB RID: 187 RVA: 0x00005145 File Offset: 0x00003345
	public bool debugMessages { get; private set; }

	// Token: 0x060000BC RID: 188 RVA: 0x00005150 File Offset: 0x00003350
	private void OnEnable()
	{
		if (this._boolGO != null)
		{
			this._boolGO.OnChange_Register(new Action<bool>(this.InvokeEvent), true);
		}
		if (this._boolSO != null)
		{
			this._boolSO.OnChange_Register(new Action<bool>(this.InvokeEvent), true);
		}
	}

	// Token: 0x060000BD RID: 189 RVA: 0x000051AC File Offset: 0x000033AC
	private void OnDisable()
	{
		if (this._boolGO != null)
		{
			this._boolGO.OnChange_Unregister(new Action<bool>(this.InvokeEvent));
		}
		if (this._boolSO != null)
		{
			this._boolSO.OnChange_Unregister(new Action<bool>(this.InvokeEvent));
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00005204 File Offset: 0x00003404
	private void InvokeEvent(bool newValue)
	{
		bool flag = (this._invert ? (!newValue) : newValue);
		this.Log(string.Format("Invoking event with value: {0}", flag), "InvokeEvent");
		this._onChange.Invoke(flag);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00005248 File Offset: 0x00003448
	public void Validate(SelfValidationResult result)
	{
		if (base.transform.root.name.Contains("!BASE"))
		{
			return;
		}
		if (this._boolSO == null && this._boolGO == null)
		{
			result.AddError("Either _boolSO or _boolGO must be set");
		}
	}

	// Token: 0x040000DF RID: 223
	[SerializeField]
	private BoolGO _boolGO;

	// Token: 0x040000E0 RID: 224
	[SerializeField]
	private BoolSO _boolSO;

	// Token: 0x040000E1 RID: 225
	[SerializeField]
	private bool _invert;

	// Token: 0x040000E2 RID: 226
	[SerializeField]
	private ExtEvent<bool> _onChange;
}
