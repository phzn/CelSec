using System;
using ExtEvents;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000075 RID: 117
public class Float_StateListener : MonoBehaviour, ILoggable, ISelfValidator
{
	// Token: 0x17000093 RID: 147
	// (get) Token: 0x06000393 RID: 915 RVA: 0x00011BCA File Offset: 0x0000FDCA
	// (set) Token: 0x06000394 RID: 916 RVA: 0x00011BD2 File Offset: 0x0000FDD2
	public bool debugMessages { get; private set; }

	// Token: 0x06000395 RID: 917 RVA: 0x00011BDC File Offset: 0x0000FDDC
	private void OnEnable()
	{
		if (this._floatGO != null)
		{
			this._floatGO.OnChange_Register(new Action<float>(this.InvokeEvent), true);
		}
		if (this._floatSO != null)
		{
			this._floatSO.OnChange_Register(new Action<float>(this.InvokeEvent), true);
		}
	}

	// Token: 0x06000396 RID: 918 RVA: 0x00011C38 File Offset: 0x0000FE38
	private void OnDisable()
	{
		if (this._floatGO != null)
		{
			this._floatGO.OnChange_Unregister(new Action<float>(this.InvokeEvent));
		}
		if (this._floatSO != null)
		{
			this._floatSO.OnChange_Unregister(new Action<float>(this.InvokeEvent));
		}
	}

	// Token: 0x06000397 RID: 919 RVA: 0x00011C8F File Offset: 0x0000FE8F
	private void InvokeEvent(float newValue)
	{
		this.Log(string.Format("Invoking event with value: {0}", newValue), "InvokeEvent");
		this._onChange.Invoke(newValue);
	}

	// Token: 0x06000398 RID: 920 RVA: 0x00011CB8 File Offset: 0x0000FEB8
	public void Validate(SelfValidationResult result)
	{
		if (this._floatSO == null && this._floatGO == null)
		{
			result.AddError("Either _floatSO or _floatGO must be set");
		}
	}

	// Token: 0x04000326 RID: 806
	[SerializeField]
	private FloatGO _floatGO;

	// Token: 0x04000327 RID: 807
	[SerializeField]
	private FloatSO _floatSO;

	// Token: 0x04000328 RID: 808
	[SerializeField]
	private ExtEvent<float> _onChange;
}
