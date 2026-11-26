using System;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000016 RID: 22
public class AnimatorParameterSetter_Bool : MonoBehaviour, ILoggable, ISelfValidator
{
	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000087 RID: 135 RVA: 0x000047B3 File Offset: 0x000029B3
	// (set) Token: 0x06000088 RID: 136 RVA: 0x000047BB File Offset: 0x000029BB
	public bool debugMessages { get; private set; }

	// Token: 0x06000089 RID: 137 RVA: 0x000047C4 File Offset: 0x000029C4
	private void Awake()
	{
		this._parameterId = Animator.StringToHash(this._parameter);
		if (this._boolGO != null && this._boolSO != null)
		{
			throw new Exception("Both BoolGO and BoolSO are set. Only one should be set.");
		}
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00004800 File Offset: 0x00002A00
	private void OnEnable()
	{
		if (this._boolGO != null)
		{
			this._boolGO.OnChange_Register(new Action<bool>(this.UpdateParameter), true);
		}
		if (this._boolSO != null)
		{
			this._boolSO.OnChange_Register(new Action<bool>(this.UpdateParameter), true);
		}
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000485C File Offset: 0x00002A5C
	private void OnDisable()
	{
		if (this._boolGO != null)
		{
			this._boolGO.OnChange_Unregister(new Action<bool>(this.UpdateParameter));
		}
		if (this._boolSO != null)
		{
			this._boolSO.OnChange_Unregister(new Action<bool>(this.UpdateParameter));
		}
	}

	// Token: 0x0600008C RID: 140 RVA: 0x000048B3 File Offset: 0x00002AB3
	private void UpdateParameter(bool newValue)
	{
		this.Log(string.Format("Setting {0} to {1}", this._parameter, newValue), "UpdateParameter");
		this._animator.SetBool(this._parameterId, newValue);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000048E8 File Offset: 0x00002AE8
	public void Validate(SelfValidationResult result)
	{
		if (this._boolSO == null && this._boolGO == null)
		{
			result.AddError("Either _boolSO or _boolGO must be set");
		}
	}

	// Token: 0x040000B3 RID: 179
	[SerializeField]
	private string _parameter;

	// Token: 0x040000B4 RID: 180
	[SerializeField]
	private Animator _animator;

	// Token: 0x040000B5 RID: 181
	[SerializeField]
	private BoolGO _boolGO;

	// Token: 0x040000B6 RID: 182
	[SerializeField]
	private BoolSO _boolSO;

	// Token: 0x040000B8 RID: 184
	private int _parameterId;
}
