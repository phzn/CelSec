using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000134 RID: 308
public class TimescaleManager : MonoBehaviour
{
	// Token: 0x0600082A RID: 2090 RVA: 0x00022B8B File Offset: 0x00020D8B
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetQaSpeedMultiplier()
	{
		TimescaleManager.QaSpeedMultiplier = 1f;
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x00022B98 File Offset: 0x00020D98
	private void LateUpdate()
	{
		float num = TimescaleManager.QaSpeedMultiplier;
		foreach (FloatSO floatSO in this._timescaleMultipliers)
		{
			num *= floatSO.value;
		}
		Time.timeScale = num;
	}

	// Token: 0x040006DC RID: 1756
	[SerializeField]
	private List<FloatSO> _timescaleMultipliers;

	// Token: 0x040006DD RID: 1757
	public static float QaSpeedMultiplier = 1f;
}
