using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200014F RID: 335
public class UI_Timer : MonoBehaviour
{
	// Token: 0x060008EA RID: 2282 RVA: 0x00025398 File Offset: 0x00023598
	private void Update()
	{
		this._tmTextTimer.text = "Next wave in: " + Mathf.CeilToInt(this._timeUntilNextWave.value).ToString();
	}

	// Token: 0x04000778 RID: 1912
	[SerializeField]
	private FloatSO _timeUntilNextWave;

	// Token: 0x04000779 RID: 1913
	[SerializeField]
	private TextMeshProUGUI _tmTextTimer;
}
