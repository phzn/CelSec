using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200001B RID: 27
public class AttackableSpawnerGraphics : MonoBehaviour
{
	// Token: 0x060000A2 RID: 162 RVA: 0x00004D09 File Offset: 0x00002F09
	private void Update()
	{
		this._animator.SetFloat("HealthPercentage", this._currentHealth.value / this._maxHealth.value);
	}

	// Token: 0x040000C9 RID: 201
	[SerializeField]
	private FloatRef _currentHealth;

	// Token: 0x040000CA RID: 202
	[SerializeField]
	private FloatRef _maxHealth;

	// Token: 0x040000CB RID: 203
	[SerializeField]
	private Animator _animator;
}
