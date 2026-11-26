using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class CharacterFlipComponent : MonoBehaviour
{
	// Token: 0x17000013 RID: 19
	// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006123 File Offset: 0x00004323
	private bool movedLeft
	{
		get
		{
			return base.transform.position.x < this._previousPosition.x;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x060000E4 RID: 228 RVA: 0x00006142 File Offset: 0x00004342
	private bool shouldFlip
	{
		get
		{
			return Mathf.Abs(base.transform.position.x - this._changedXPosition) > this._movementBeforeFlip;
		}
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00006168 File Offset: 0x00004368
	public void SetFlip(bool isFlipped)
	{
		int num = (isFlipped ? (this._invertFlipping ? 0 : 180) : (this._invertFlipping ? 180 : 0));
		Transform targetTransform = this._targetTransform;
		Vector3 localEulerAngles = this._targetTransform.localEulerAngles;
		float? num2 = new float?((float)num);
		targetTransform.localEulerAngles = localEulerAngles.Copy(null, num2, null);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000061D4 File Offset: 0x000043D4
	private void LateUpdate()
	{
		if (this._previousMovedLeft != this.movedLeft)
		{
			this._changedXPosition = this._previousPosition.x;
		}
		if (this.shouldFlip)
		{
			int num = (this.movedLeft ? (this._invertFlipping ? 0 : 180) : (this._invertFlipping ? 180 : 0));
			Transform targetTransform = this._targetTransform;
			Vector3 localEulerAngles = this._targetTransform.localEulerAngles;
			float? num2 = new float?((float)num);
			targetTransform.localEulerAngles = localEulerAngles.Copy(null, num2, null);
		}
		this._previousMovedLeft = this.movedLeft;
		this._previousPosition = base.transform.position;
	}

	// Token: 0x0400011E RID: 286
	[SerializeField]
	private float _movementBeforeFlip = 0.1f;

	// Token: 0x0400011F RID: 287
	[SerializeField]
	private bool _invertFlipping;

	// Token: 0x04000120 RID: 288
	[Space(5f)]
	[SerializeField]
	private Transform _targetTransform;

	// Token: 0x04000121 RID: 289
	private float _changedXPosition;

	// Token: 0x04000122 RID: 290
	private Vector3 _previousPosition;

	// Token: 0x04000123 RID: 291
	private bool _previousMovedLeft;
}
