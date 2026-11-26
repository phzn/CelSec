using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000011 RID: 17
public class AI_MoveTowards : MonoBehaviour
{
	// Token: 0x06000071 RID: 113 RVA: 0x00004010 File Offset: 0x00002210
	private void FixedUpdate()
	{
		Vector2 vector = this.DirTo(this._targetPosition.value + this._offset) * this._maxSpeed;
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			vector *= 0f;
		}
		this._rigidbody.velocity = this._rigidbody.velocity.Copy(new float?(Mathf.Clamp(this._rigidbody.velocity.x, -this._maxSpeed, this._maxSpeed)), null);
		this._rigidbody.velocity = Vector2.MoveTowards(this._rigidbody.velocity, vector, this._acceleration * Time.fixedDeltaTime);
	}

	// Token: 0x04000087 RID: 135
	[SerializeField]
	private float _acceleration = 1f;

	// Token: 0x04000088 RID: 136
	[SerializeField]
	private float _maxSpeed = 1f;

	// Token: 0x04000089 RID: 137
	[SerializeField]
	private Vector2 _offset = Vector2.zero;

	// Token: 0x0400008A RID: 138
	[SerializeField]
	private Vector2SO _targetPosition;

	// Token: 0x0400008B RID: 139
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x0400008C RID: 140
	[SerializeField]
	private List<BoolSO> _blockers;
}
