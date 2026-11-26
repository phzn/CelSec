using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000BB RID: 187
public class NoiseManager : MonoBehaviour
{
	// Token: 0x0600058B RID: 1419 RVA: 0x000196C0 File Offset: 0x000178C0
	private void OnEnable()
	{
		this._currentNoise.value = 0f;
		this._currentWantedLevel.value = 0f;
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x000196E2 File Offset: 0x000178E2
	private void OnDisable()
	{
		this._currentNoise.value = 0f;
		this._currentWantedLevel.value = 0f;
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x00019704 File Offset: 0x00017904
	private void Update()
	{
		this._currentNoise.value += this._noisePerSecond.value * Time.deltaTime;
		if (this._currentNoise.value == 0f)
		{
			this._currentWantedLevel.value = 0f;
			return;
		}
		this._currentWantedLevel.value = Mathf.Max(0f, this._currentNoise.value / this._noisePerWantedLevel.value);
	}

	// Token: 0x0400049E RID: 1182
	[SerializeField]
	private FloatRef _currentWantedLevel;

	// Token: 0x0400049F RID: 1183
	[SerializeField]
	private FloatRef _currentNoise;

	// Token: 0x040004A0 RID: 1184
	[SerializeField]
	private FloatRef _noisePerWantedLevel;

	// Token: 0x040004A1 RID: 1185
	[SerializeField]
	private FloatRef _noisePerSecond;
}
