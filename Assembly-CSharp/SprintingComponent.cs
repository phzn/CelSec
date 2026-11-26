using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000119 RID: 281
public class SprintingComponent : MonoBehaviour, ILoggable
{
	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06000796 RID: 1942 RVA: 0x00020D4F File Offset: 0x0001EF4F
	// (set) Token: 0x06000797 RID: 1943 RVA: 0x00020D57 File Offset: 0x0001EF57
	public bool debugMessages { get; private set; }

	// Token: 0x06000798 RID: 1944 RVA: 0x00020D60 File Offset: 0x0001EF60
	private void Update()
	{
		bool flag = this._blockers.Any<BoolRef>((BoolRef x) => x.value) || this._stamina.value <= 0f;
		if (this._inputSO.sprinting && Mathf.Abs(this._inputSO.movement.x) > 0.1f && !flag)
		{
			this._sprintStopTimer = 0f;
			this._stamina.value -= this._staminaPerSecond * Time.deltaTime;
			if (!this._maxSpeed.Contains(this._sprintModifier))
			{
				this.Log("Sprinting", "Update");
				this._maxSpeed.AddModifier(this._sprintModifier);
				this._isSprinting.value = true;
				this._isSprintingSO.value = true;
				return;
			}
		}
		else
		{
			this._sprintStopTimer += Time.deltaTime;
			if (this._maxSpeed.Contains(this._sprintModifier))
			{
				this.Log("Not Sprinting", "Update");
				this._maxSpeed.RemoveModifier(this._sprintModifier);
			}
			if (this._sprintStopTimer >= this._sprintStopDelay)
			{
				this._isSprinting.value = false;
				this._isSprintingSO.value = false;
				this._sprintStopTimer = 0f;
			}
		}
	}

	// Token: 0x04000667 RID: 1639
	[SerializeField]
	private InputSO _inputSO;

	// Token: 0x04000668 RID: 1640
	[SerializeField]
	private Attribute _maxSpeed;

	// Token: 0x04000669 RID: 1641
	[SerializeField]
	private Attribute.Modifier _sprintModifier;

	// Token: 0x0400066A RID: 1642
	[SerializeField]
	private BoolGO _isSprinting;

	// Token: 0x0400066B RID: 1643
	[SerializeField]
	private BoolSO _isSprintingSO;

	// Token: 0x0400066C RID: 1644
	[SerializeField]
	private float _sprintStopDelay = 0.2f;

	// Token: 0x0400066D RID: 1645
	[SerializeField]
	private float _staminaPerSecond;

	// Token: 0x0400066E RID: 1646
	[SerializeField]
	private FloatRef _stamina;

	// Token: 0x0400066F RID: 1647
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000671 RID: 1649
	private float _sprintStopTimer;
}
