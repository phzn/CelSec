using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Token: 0x02000083 RID: 131
[RequireComponent(typeof(Light2D))]
public class GlobalLightLevelCycler : MonoBehaviour
{
	// Token: 0x0600041E RID: 1054 RVA: 0x00013D28 File Offset: 0x00011F28
	public void CycleLevel()
	{
		Light2D component = base.GetComponent<Light2D>();
		if (component == null)
		{
			return;
		}
		int num = Mathf.RoundToInt(component.intensity * (float)this._steps);
		num = (num + 1) % (this._steps + 1);
		component.intensity = (float)num / (float)this._steps;
	}

	// Token: 0x04000372 RID: 882
	[SerializeField]
	private int _steps = 8;
}
