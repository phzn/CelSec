using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000F9 RID: 249
[Serializable]
public class BarHeightOverride
{
	// Token: 0x040005E7 RID: 1511
	[Tooltip("Enemy this offset applies to.")]
	public StringSO enemyId;

	// Token: 0x040005E8 RID: 1512
	[Tooltip("Animator state name (e.g. Struggle, Stage1, Stage2). Leave empty to apply to every stage.")]
	public string stage;

	// Token: 0x040005E9 RID: 1513
	[Tooltip("World units added to both bars' authored Y. 0 leaves them untouched.")]
	public float yOffset;
}
