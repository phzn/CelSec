using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000E7 RID: 231
public class RewardComponent : MonoBehaviour
{
	// Token: 0x06000696 RID: 1686 RVA: 0x0001D1C0 File Offset: 0x0001B3C0
	private void Update()
	{
		int num = 0;
		num += (int)(this._enemiesKilled.value * this._scorePerEnemyKilled);
		num += (int)(this._creampies.value * this._scorePerCreampie);
		num += (int)(this._orgasms.value * this._scorePerOrgasm);
		num += (int)(this._wavesSurvived.value * this._scorePerWaveSurvived);
		num += (int)(this._remainingCredits.value * this._scorePerRemainingCredit);
		this._score.value = (float)num;
		this._reward.value = (float)((int)(this._score.value / this._scoreForReward));
	}

	// Token: 0x0400058B RID: 1419
	[SerializeField]
	private float _scorePerEnemyKilled = 10f;

	// Token: 0x0400058C RID: 1420
	[SerializeField]
	private float _scorePerCreampie = 5f;

	// Token: 0x0400058D RID: 1421
	[SerializeField]
	private float _scorePerOrgasm = 20f;

	// Token: 0x0400058E RID: 1422
	[SerializeField]
	private float _scorePerWaveSurvived = 50f;

	// Token: 0x0400058F RID: 1423
	[SerializeField]
	private float _scorePerRemainingCredit = 0.1f;

	// Token: 0x04000590 RID: 1424
	[SerializeField]
	private float _scoreForReward = 1000f;

	// Token: 0x04000591 RID: 1425
	[SerializeField]
	private FloatRef _enemiesKilled;

	// Token: 0x04000592 RID: 1426
	[SerializeField]
	private FloatRef _creampies;

	// Token: 0x04000593 RID: 1427
	[SerializeField]
	private FloatRef _orgasms;

	// Token: 0x04000594 RID: 1428
	[SerializeField]
	private FloatRef _wavesSurvived;

	// Token: 0x04000595 RID: 1429
	[SerializeField]
	private FloatRef _remainingCredits;

	// Token: 0x04000596 RID: 1430
	[SerializeField]
	private FloatRef _score;

	// Token: 0x04000597 RID: 1431
	[SerializeField]
	private FloatRef _reward;
}
