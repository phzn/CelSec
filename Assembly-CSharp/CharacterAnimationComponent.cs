using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class CharacterAnimationComponent : MonoBehaviour
{
	// Token: 0x0600014A RID: 330 RVA: 0x000079C3 File Offset: 0x00005BC3
	private void Awake()
	{
		this._previousPosition = base.transform.position;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x000079D8 File Offset: 0x00005BD8
	private void LateUpdate()
	{
		bool flag = this._previousPosition.DistanceTo(this) / Time.deltaTime > this._minMovement;
		this._animator.SetBool("isMoving", flag);
		this._previousPosition = base.transform.position;
	}

	// Token: 0x0400016F RID: 367
	[Space]
	[SerializeField]
	private float _minMovement = 0.05f;

	// Token: 0x04000170 RID: 368
	[SerializeField]
	private Animator _animator;

	// Token: 0x04000171 RID: 369
	private Vector3 _previousPosition;
}
