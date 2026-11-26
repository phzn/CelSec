using System;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000099 RID: 153
public class Ino_Float_LerpScale : MonoBehaviour, ISelfValidator
{
	// Token: 0x06000493 RID: 1171 RVA: 0x00015BE4 File Offset: 0x00013DE4
	private void OnEnable()
	{
		if (this._targetCurrentGO != null)
		{
			this._targetCurrentGO.OnChange_Register(new Action<float>(this.UpdateScale), true);
		}
		else
		{
			this._targetCurrentSO.OnChange_Register(new Action<float>(this.UpdateScale), true);
		}
		if (this._targetMaxGO != null)
		{
			this._targetMaxGO.OnChange_Register(new Action<float>(this.UpdateScale), true);
			return;
		}
		if (this._targetMaxSO != null)
		{
			this._targetMaxSO.OnChange_Register(new Action<float>(this.UpdateScale), true);
		}
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x00015C80 File Offset: 0x00013E80
	private void OnDisable()
	{
		if (this._targetCurrentGO != null)
		{
			this._targetCurrentGO.OnChange_Unregister(new Action<float>(this.UpdateScale));
		}
		else
		{
			this._targetCurrentSO.OnChange_Unregister(new Action<float>(this.UpdateScale));
		}
		if (this._targetMaxGO != null)
		{
			this._targetMaxGO.OnChange_Unregister(new Action<float>(this.UpdateScale));
			return;
		}
		if (this._targetMaxSO != null)
		{
			this._targetMaxSO.OnChange_Unregister(new Action<float>(this.UpdateScale));
		}
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x00015D18 File Offset: 0x00013F18
	private void UpdateScale(float _)
	{
		float num;
		if (this._targetCurrentGO != null)
		{
			num = this._targetCurrentGO.value;
		}
		else
		{
			num = this._targetCurrentSO.value;
		}
		float num2;
		if (this._targetMaxGO != null)
		{
			num2 = this._targetMaxGO.value;
		}
		else
		{
			num2 = this._targetMaxSO.value;
		}
		float num3 = num / num2;
		this._transform.localScale = Vector2.Lerp(this._fromScale, this._toScale, num3);
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x00015D9C File Offset: 0x00013F9C
	public void Validate(SelfValidationResult result)
	{
		if (this._targetCurrentGO == null && this._targetCurrentSO == null)
		{
			result.AddError("Either target GO or SO must be set");
			return;
		}
		if (this._targetMaxGO == null && this._targetMaxSO == null)
		{
			result.AddError("Either target GO or SO must be set");
			return;
		}
	}

	// Token: 0x040003CE RID: 974
	[SerializeField]
	private Transform _transform;

	// Token: 0x040003CF RID: 975
	[SerializeField]
	private Vector2 _fromScale = Vector2.zero;

	// Token: 0x040003D0 RID: 976
	[SerializeField]
	private Vector2 _toScale = Vector2.one;

	// Token: 0x040003D1 RID: 977
	[Space]
	[SerializeField]
	private FloatGO _targetCurrentGO;

	// Token: 0x040003D2 RID: 978
	[SerializeField]
	private FloatSO _targetCurrentSO;

	// Token: 0x040003D3 RID: 979
	[Space]
	[SerializeField]
	private FloatGO _targetMaxGO;

	// Token: 0x040003D4 RID: 980
	[SerializeField]
	private FloatSO _targetMaxSO;
}
