using System;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000038 RID: 56
public class CorruptionComponent : MonoBehaviour, ILoggable
{
	// Token: 0x17000039 RID: 57
	// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000884B File Offset: 0x00006A4B
	// (set) Token: 0x060001A1 RID: 417 RVA: 0x00008853 File Offset: 0x00006A53
	public FloatRef current { get; private set; }

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000885C File Offset: 0x00006A5C
	// (set) Token: 0x060001A3 RID: 419 RVA: 0x00008864 File Offset: 0x00006A64
	public FloatRef max { get; private set; }

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000886D File Offset: 0x00006A6D
	// (set) Token: 0x060001A5 RID: 421 RVA: 0x00008875 File Offset: 0x00006A75
	public bool debugMessages { get; private set; }

	// Token: 0x060001A6 RID: 422 RVA: 0x0000887E File Offset: 0x00006A7E
	private void Awake()
	{
		this.current.value = 0f;
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x00008890 File Offset: 0x00006A90
	private void OnEnable()
	{
		if (this.current.value >= this.max.value)
		{
			this.current.value = this.max.value - 1f;
		}
		this._isMindBroken.value = false;
		Timing.CallDelayed(0f, delegate
		{
			this.current.OnChange_Register(new Action<float>(this.EnsureInBounds), true);
		});
		this._onOrgasm.Register(new Action(this.IncreaseCorruptionFromOrgasm));
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000890B File Offset: 0x00006B0B
	private void OnDisable()
	{
		this.current.OnChange_Unregister(new Action<float>(this.EnsureInBounds));
		this._onOrgasm.Unregister(new Action(this.IncreaseCorruptionFromOrgasm));
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000893C File Offset: 0x00006B3C
	private void EnsureInBounds(float value)
	{
		this.current.value = Mathf.Clamp(value, 0f, this.max.value);
		if (this.current.value >= this.max.value)
		{
			if (!this._isMindBroken.value)
			{
				this._isMindBroken.value = true;
				Event<Void> onMindBreak = this._OnMindBreak;
				if (onMindBreak == null)
				{
					return;
				}
				onMindBreak.Invoke();
				return;
			}
		}
		else
		{
			this._isMindBroken.value = false;
		}
	}

	// Token: 0x060001AA RID: 426 RVA: 0x000089B8 File Offset: 0x00006BB8
	private void IncreaseCorruptionFromOrgasm()
	{
		if (this._changeBlocked.value)
		{
			return;
		}
		this.Log("", "IncreaseCorruptionFromOrgasm");
		this.current.value += this._corruptionPerOrgasm;
		this.current.value = Mathf.Clamp(this.current.value, 0f, this.max.value);
		if (this.current.value >= this.max.value && !this._isMindBroken.value)
		{
			this.Log("Mind break", "IncreaseCorruptionFromOrgasm");
			this._isMindBroken.value = true;
			Event<Void> onMindBreak = this._OnMindBreak;
			if (onMindBreak == null)
			{
				return;
			}
			onMindBreak.Invoke();
		}
	}

	// Token: 0x04000193 RID: 403
	[SerializeField]
	private float _corruptionPerOrgasm = 34f;

	// Token: 0x04000194 RID: 404
	[SerializeField]
	private BoolSO _isMindBroken;

	// Token: 0x04000195 RID: 405
	[SerializeField]
	private BoolSO _changeBlocked;

	// Token: 0x04000196 RID: 406
	[SerializeField]
	private Event<Void> _onOrgasm;

	// Token: 0x04000197 RID: 407
	[SerializeField]
	private Event<Void> _OnMindBreak;
}
