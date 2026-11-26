using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000005 RID: 5
public class AnimatorParameterSetter_Float : MonoBehaviour, ILoggable
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000006 RID: 6 RVA: 0x0000214C File Offset: 0x0000034C
	// (set) Token: 0x06000007 RID: 7 RVA: 0x00002154 File Offset: 0x00000354
	public bool debugMessages { get; private set; }

	// Token: 0x06000008 RID: 8 RVA: 0x0000215D File Offset: 0x0000035D
	private void Awake()
	{
		this._parameterId = Animator.StringToHash(this._parameter);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002170 File Offset: 0x00000370
	private void OnEnable()
	{
		this._value.OnChange_Register(new Action<float>(this.UpdateParameter), true);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000218A File Offset: 0x0000038A
	private void OnDisable()
	{
		this._value.OnChange_Unregister(new Action<float>(this.UpdateParameter));
	}

	// Token: 0x0600000B RID: 11 RVA: 0x000021A3 File Offset: 0x000003A3
	private void UpdateParameter(float newValue)
	{
		this.Log(string.Format("Setting {0} to {1}", this._parameter, newValue), "UpdateParameter");
		this._animator.SetFloat(this._parameterId, newValue);
	}

	// Token: 0x04000007 RID: 7
	[SerializeField]
	private string _parameter;

	// Token: 0x04000008 RID: 8
	[SerializeField]
	private Animator _animator;

	// Token: 0x04000009 RID: 9
	[SerializeField]
	private FloatRef _value;

	// Token: 0x0400000B RID: 11
	private int _parameterId;
}
