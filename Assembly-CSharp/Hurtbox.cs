using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200003D RID: 61
[RequireComponent(typeof(Collider2D))]
public class Hurtbox : MonoBehaviour
{
	// Token: 0x060001CE RID: 462 RVA: 0x00009074 File Offset: 0x00007274
	private void OnTriggerStay2D(Collider2D collider)
	{
		IDamageable damageable;
		if (collider.TryGetComponent<IDamageable>(out damageable) && this._team != damageable.team)
		{
			damageable.ChangeHealth((int)(-(int)this._damage.value), base.transform.root.gameObject, false);
		}
	}

	// Token: 0x040001AA RID: 426
	[SerializeField]
	private FloatRef _damage;

	// Token: 0x040001AB RID: 427
	[SerializeField]
	private Team _team = Team.Enemy;
}
