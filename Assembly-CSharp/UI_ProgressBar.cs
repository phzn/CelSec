using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x0200013E RID: 318
public class UI_ProgressBar : MonoBehaviour
{
	// Token: 0x17000150 RID: 336
	// (get) Token: 0x0600089E RID: 2206 RVA: 0x000241DA File Offset: 0x000223DA
	private Color _fillColor
	{
		get
		{
			if (!this._colorLerp)
			{
				return this._fillColorEmpty;
			}
			return Color.Lerp(this._fillColorEmpty, this._fillColorFull, this._fill.fillAmount);
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x0600089F RID: 2207 RVA: 0x00024208 File Offset: 0x00022408
	private IFloatObject targetValue
	{
		get
		{
			if (this._serializedTargetGO != null)
			{
				return this._serializedTargetGO;
			}
			if (this._serializedTargetSO != null)
			{
				return this._serializedTargetSO;
			}
			if (this._connectedTargetValue != null)
			{
				return this._connectedTargetValue;
			}
			return null;
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00024255 File Offset: 0x00022455
	private string labelText
	{
		get
		{
			string labelPrefix = this._labelPrefix;
			IFloatObject targetValue = this.targetValue;
			return labelPrefix + this.FormatFloat((targetValue != null) ? targetValue.value : 0f) + "/" + this.FormatFloat(this._maxValue.value);
		}
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00024294 File Offset: 0x00022494
	private string FormatFloat(float value)
	{
		if (Mathf.Approximately(Mathf.Floor(value), value))
		{
			return value.ToString("F0");
		}
		return value.ToString("F1");
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x000242C0 File Offset: 0x000224C0
	private void OnValidate()
	{
		if (this._useLabel)
		{
			this._label.text = this.labelText;
		}
		else if (this._label != null)
		{
			this._label.text = string.Empty;
		}
		this._fill.color = this._fillColor;
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x00024317 File Offset: 0x00022517
	private void OnEnable()
	{
		IFloatObject targetValue = this.targetValue;
		if (targetValue == null)
		{
			return;
		}
		targetValue.OnChange_Register(new Action<float>(this.OnTargetValueChange), true);
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x00024336 File Offset: 0x00022536
	private void OnDisable()
	{
		IFloatObject targetValue = this.targetValue;
		if (targetValue == null)
		{
			return;
		}
		targetValue.OnChange_Unregister(new Action<float>(this.OnTargetValueChange));
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x00024354 File Offset: 0x00022554
	private void OnTargetValueChange(float newValue)
	{
		this._fill.fillAmount = newValue / this._maxValue.value;
		this._fill.color = this._fillColor;
		if (this._useLabel)
		{
			this._label.text = this.labelText;
		}
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x000243A3 File Offset: 0x000225A3
	public void ConnectRuntimeSOs(FloatSO targetValue, FloatSO maxValue)
	{
		this._connectedTargetValue = targetValue;
		this._connectedMaxValue = maxValue;
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x000243B4 File Offset: 0x000225B4
	public void DisconnectRuntimeSOs()
	{
		FloatSO connectedTargetValue = this._connectedTargetValue;
		if (connectedTargetValue != null)
		{
			connectedTargetValue.OnChange_Unregister(new Action<float>(this.OnTargetValueChange));
		}
		FloatSO connectedMaxValue = this._connectedMaxValue;
		if (connectedMaxValue != null)
		{
			connectedMaxValue.OnChange_Unregister(new Action<float>(this.OnTargetValueChange));
		}
		this._connectedTargetValue = null;
		this._connectedMaxValue = null;
	}

	// Token: 0x0400072F RID: 1839
	[SerializeField]
	[FormerlySerializedAs("_serializedTargetValue")]
	private FloatSO _serializedTargetSO;

	// Token: 0x04000730 RID: 1840
	[SerializeField]
	private FloatGO _serializedTargetGO;

	// Token: 0x04000731 RID: 1841
	[SerializeField]
	private FloatRef _maxValue;

	// Token: 0x04000732 RID: 1842
	[Space]
	[SerializeField]
	private bool _useLabel;

	// Token: 0x04000733 RID: 1843
	[SerializeField]
	private string _labelPrefix;

	// Token: 0x04000734 RID: 1844
	[SerializeField]
	private TextMeshProUGUI _label;

	// Token: 0x04000735 RID: 1845
	[Space]
	[SerializeField]
	private bool _colorLerp;

	// Token: 0x04000736 RID: 1846
	[SerializeField]
	[FormerlySerializedAs("_fillColor")]
	private Color _fillColorEmpty;

	// Token: 0x04000737 RID: 1847
	[SerializeField]
	private Color _fillColorFull;

	// Token: 0x04000738 RID: 1848
	[Space]
	[SerializeField]
	private Image _fill;

	// Token: 0x04000739 RID: 1849
	private FloatSO _connectedTargetValue;

	// Token: 0x0400073A RID: 1850
	private FloatSO _connectedMaxValue;
}
