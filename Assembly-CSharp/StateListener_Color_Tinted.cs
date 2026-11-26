using System;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200011E RID: 286
public class StateListener_Color_Tinted : StateListener_Color
{
	// Token: 0x17000139 RID: 313
	// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00021362 File Offset: 0x0001F562
	private Color tintedColor
	{
		get
		{
			ColorSO colorSO = this._colorSO;
			bool flag;
			if (colorSO == null)
			{
				flag = true;
			}
			else
			{
				Color value = colorSO.value;
				flag = false;
			}
			if (!flag)
			{
				return this._colorSO.value * this._tint;
			}
			return Color.white;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00021396 File Offset: 0x0001F596
	private Color resultingColor
	{
		get
		{
			return this.tintedColor;
		}
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0002139E File Offset: 0x0001F59E
	protected override void InvokeEvent(Color newValue)
	{
		this.Log(string.Format("Invoking event with tinted value: {0}", this.tintedColor), "InvokeEvent");
		this._onChange.Invoke(this.tintedColor);
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x000213D1 File Offset: 0x0001F5D1
	protected override void Validate()
	{
		if (this._colorSO != null)
		{
			ExtEvent<Color> onChange = this._onChange;
			if (onChange == null)
			{
				return;
			}
			onChange.Invoke(this.tintedColor);
		}
	}

	// Token: 0x04000684 RID: 1668
	[SerializeField]
	private Color _tint = Color.white;
}
