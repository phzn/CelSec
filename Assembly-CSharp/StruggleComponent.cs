using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000049 RID: 73
public class StruggleComponent : MonoBehaviour, ILoggable
{
	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06000243 RID: 579 RVA: 0x0000BD8A File Offset: 0x00009F8A
	// (set) Token: 0x06000244 RID: 580 RVA: 0x0000BD92 File Offset: 0x00009F92
	public Event<Void> OnStruggleStart { get; private set; }

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x06000245 RID: 581 RVA: 0x0000BD9B File Offset: 0x00009F9B
	// (set) Token: 0x06000246 RID: 582 RVA: 0x0000BDA3 File Offset: 0x00009FA3
	public Event<StruggleComponent.Result> OnStruggleStop { get; private set; }

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x06000247 RID: 583 RVA: 0x0000BDAC File Offset: 0x00009FAC
	// (set) Token: 0x06000248 RID: 584 RVA: 0x0000BDB4 File Offset: 0x00009FB4
	public bool debugMessages { get; private set; }

	// Token: 0x06000249 RID: 585 RVA: 0x0000BDC0 File Offset: 0x00009FC0
	public void Struggle(bool canFail, Action<StruggleComponent.Result> callbackAction = null, float progressPerHitMultiplier = 1f)
	{
		this.Log(string.Format("canFail: {0}", canFail), "Struggle");
		this._canFail = canFail;
		this._callbackAction = callbackAction;
		this._progress.value = 0.35f;
		this._struggleIsActive = true;
		this._currentProgressPerHitMultiplier = progressPerHitMultiplier;
		Event<Void> onStruggleStart = this.OnStruggleStart;
		if (onStruggleStart == null)
		{
			return;
		}
		onStruggleStart.Invoke();
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000BE24 File Offset: 0x0000A024
	private void Update()
	{
		if (!this._struggleIsActive)
		{
			return;
		}
		this._progress.value -= this._falloffSpeed * Time.deltaTime;
		this._progress.value = this._progress.value.ClampMin(0f);
		this.HandleStruggleProgress();
		if (this._progress.value < 1f)
		{
			if (this._progress.value <= 0f && this._canFail)
			{
				this.Log("Struggle lost", "Update");
				this._struggleIsActive = false;
				Event<StruggleComponent.Result> onStruggleStop = this.OnStruggleStop;
				if (onStruggleStop != null)
				{
					onStruggleStop.Invoke(StruggleComponent.Result.OnLost);
				}
				Action<StruggleComponent.Result> callbackAction = this._callbackAction;
				if (callbackAction == null)
				{
					return;
				}
				callbackAction(StruggleComponent.Result.OnLost);
			}
			return;
		}
		this.Log("Struggle won", "Update");
		this._struggleIsActive = false;
		Event<StruggleComponent.Result> onStruggleStop2 = this.OnStruggleStop;
		if (onStruggleStop2 != null)
		{
			onStruggleStop2.Invoke(StruggleComponent.Result.OnWon);
		}
		Action<StruggleComponent.Result> callbackAction2 = this._callbackAction;
		if (callbackAction2 == null)
		{
			return;
		}
		callbackAction2(StruggleComponent.Result.OnWon);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000BF20 File Offset: 0x0000A120
	public void StopStruggle()
	{
		if (!this._struggleIsActive)
		{
			return;
		}
		this.Log("Struggle stopped", "StopStruggle");
		this._struggleIsActive = false;
		Event<StruggleComponent.Result> onStruggleStop = this.OnStruggleStop;
		if (onStruggleStop != null)
		{
			onStruggleStop.Invoke(StruggleComponent.Result.OnLost);
		}
		Action<StruggleComponent.Result> callbackAction = this._callbackAction;
		if (callbackAction == null)
		{
			return;
		}
		callbackAction(StruggleComponent.Result.OnLost);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000BF70 File Offset: 0x0000A170
	public void StopStruggleFromOrgasm()
	{
		StruggleComponent.<>c__DisplayClass35_0 CS$<>8__locals1 = new StruggleComponent.<>c__DisplayClass35_0();
		StruggleComponent.<>c__DisplayClass35_0 CS$<>8__locals2 = CS$<>8__locals1;
		Entity entity;
		if (!(this._currentRaper != null))
		{
			entity = null;
		}
		else
		{
			Raper value = this._currentRaper.value;
			entity = ((value != null) ? value.Entity() : null);
		}
		CS$<>8__locals2.raperEntity = entity;
		if (CS$<>8__locals1.raperEntity != null && this._idsToKeepStruggleDuringOrgasm != null && this._idsToKeepStruggleDuringOrgasm.Any<StringSO>((StringSO id) => id == CS$<>8__locals1.raperEntity.id))
		{
			return;
		}
		if (this._noReleaseAfterH != null && this._noReleaseAfterH.value && CS$<>8__locals1.raperEntity != null && CS$<>8__locals1.raperEntity.id.value != "MaggotSmall" && CS$<>8__locals1.raperEntity.id.value != "SlimeSmall")
		{
			return;
		}
		this.StopStruggle();
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000C050 File Offset: 0x0000A250
	private void HandleStruggleProgress()
	{
		float num = this._stimulationCurrent.value / this._stimulationMax.value;
		bool flag = DifficultyManager.IsHard && this._playerCapture != null && this._playerCapture.IsCaptured;
		float num2 = (flag ? DifficultyManager.Tuning.stimulationStruggleCoefficient : this._stimulationHamperMultiplier);
		float num3 = this._progressPerHitBase.finalValue * this._currentProgressPerHitMultiplier / (1f + num * num2);
		if (flag)
		{
			num3 *= DifficultyManager.Tuning.captureInputProgress;
		}
		if (this._easyStruggle.value)
		{
			num3 = 0.25f;
		}
		float num4 = (1f - this._clothingPercentage.value) * this._nudityHamperMultiplier;
		num3 -= num3 * num4;
		bool flag2 = this._struggleBlockers.All<BoolRef>((BoolRef b) => !b.value);
		if (this._input.escapeLeft && !this._currentInputRequestedRight.value && !this._input.escapeRight && flag2)
		{
			this.Log("HitLeft", "HandleStruggleProgress");
			this._progress.value += num3;
			this._currentInputRequestedRight.value = true;
			return;
		}
		if (this._input.escapeRight && this._currentInputRequestedRight.value && !this._input.escapeLeft && flag2)
		{
			this.Log("HitRight", "HandleStruggleProgress");
			this._progress.value += num3;
			this._currentInputRequestedRight.value = false;
		}
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000C1F7 File Offset: 0x0000A3F7
	public void MaxStruggleProgress()
	{
		this._progress.value = 100f;
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000C209 File Offset: 0x0000A409
	public void HalfStruggleProgress()
	{
		this._progress.value *= 0.5f;
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0000C222 File Offset: 0x0000A422
	public void ResetStruggleProgress()
	{
		this._progress.value = 0f;
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000C234 File Offset: 0x0000A434
	private void DebugStartStruggle()
	{
		this.Struggle(false, null, 1f);
	}

	// Token: 0x04000205 RID: 517
	[SerializeField]
	private Attribute _progressPerHitBase;

	// Token: 0x04000206 RID: 518
	[Tooltip("Opt in only the player's active capture, not knockdown recovery or NPC struggles.")]
	[SerializeField]
	private Rapeable _playerCapture;

	// Token: 0x04000207 RID: 519
	[SerializeField]
	private float _falloffSpeed = 0.2f;

	// Token: 0x04000208 RID: 520
	[SerializeField]
	private float _stimulationHamperMultiplier = 0.4f;

	// Token: 0x04000209 RID: 521
	[SerializeField]
	private float _nudityHamperMultiplier = 0.5f;

	// Token: 0x0400020A RID: 522
	[SerializeField]
	private BoolSO _easyStruggle;

	// Token: 0x0400020B RID: 523
	[SerializeField]
	private BoolSO _noReleaseAfterH;

	// Token: 0x0400020C RID: 524
	[Tooltip("Enemy IDs whose looping orgasm must keep the player's struggle bar active instead of hiding it.")]
	[SerializeField]
	private List<StringSO> _idsToKeepStruggleDuringOrgasm;

	// Token: 0x0400020D RID: 525
	[SerializeField]
	private ReferenceSO<Raper> _currentRaper;

	// Token: 0x0400020E RID: 526
	[Space]
	[SerializeField]
	private FloatRef _progress;

	// Token: 0x0400020F RID: 527
	[SerializeField]
	private BoolRef _currentInputRequestedRight;

	// Token: 0x04000210 RID: 528
	[SerializeField]
	private InputSO _input;

	// Token: 0x04000211 RID: 529
	[SerializeField]
	private FloatRef _stimulationCurrent;

	// Token: 0x04000212 RID: 530
	[SerializeField]
	private FloatRef _stimulationMax;

	// Token: 0x04000213 RID: 531
	[SerializeField]
	private FloatRef _clothingPercentage;

	// Token: 0x04000217 RID: 535
	[SerializeField]
	private List<BoolRef> _struggleBlockers;

	// Token: 0x04000218 RID: 536
	private Action<StruggleComponent.Result> _callbackAction;

	// Token: 0x04000219 RID: 537
	private bool _canFail;

	// Token: 0x0400021A RID: 538
	private bool _struggleIsActive;

	// Token: 0x0400021B RID: 539
	private float _currentProgressPerHitMultiplier;

	// Token: 0x020001D6 RID: 470
	public enum Result
	{
		// Token: 0x04000A00 RID: 2560
		OnWon,
		// Token: 0x04000A01 RID: 2561
		OnLost
	}
}
