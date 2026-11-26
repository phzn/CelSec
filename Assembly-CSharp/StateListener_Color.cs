using System;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200011D RID: 285
public class StateListener_Color : MonoBehaviour, ILoggable
{
	// Token: 0x17000138 RID: 312
	// (get) Token: 0x060007AD RID: 1965 RVA: 0x0002129E File Offset: 0x0001F49E
	// (set) Token: 0x060007AE RID: 1966 RVA: 0x000212A6 File Offset: 0x0001F4A6
	public bool debugMessages { get; private set; }

	// Token: 0x060007AF RID: 1967 RVA: 0x000212AF File Offset: 0x0001F4AF
	protected virtual void Validate()
	{
		if (this._colorSO != null)
		{
			ExtEvent<Color> onChange = this._onChange;
			if (onChange == null)
			{
				return;
			}
			onChange.Invoke(this._colorSO.value);
		}
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x000212DA File Offset: 0x0001F4DA
	private void OnEnable()
	{
		this.Validate();
		if (this._colorSO != null)
		{
			this._colorSO.OnChange_Register(new Action<Color>(this.InvokeEvent), true);
		}
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00021309 File Offset: 0x0001F509
	private void OnDisable()
	{
		if (this._colorSO != null)
		{
			this._colorSO.OnChange_Unregister(new Action<Color>(this.InvokeEvent));
		}
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x00021331 File Offset: 0x0001F531
	protected virtual void InvokeEvent(Color newValue)
	{
		this.Log(string.Format("Invoking event with value: {0}", newValue), "InvokeEvent");
		this._onChange.Invoke(newValue);
	}

	// Token: 0x04000681 RID: 1665
	[SerializeField]
	protected ColorSO _colorSO;

	// Token: 0x04000682 RID: 1666
	[SerializeField]
	protected ExtEvent<Color> _onChange;
}
