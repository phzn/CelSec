using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200002A RID: 42
public class CharacterPuppetBlinkingComponent : MonoBehaviour, ILoggable
{
	// Token: 0x17000018 RID: 24
	// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006797 File Offset: 0x00004997
	// (set) Token: 0x060000F3 RID: 243 RVA: 0x0000679F File Offset: 0x0000499F
	public bool debugMessages { get; private set; }

	// Token: 0x060000F4 RID: 244 RVA: 0x000067A8 File Offset: 0x000049A8
	private void Start()
	{
		if (this._isAllowedToBlink)
		{
			Timing.RunCoroutine(this.BlinkingRoutine().CancelWith(base.gameObject));
		}
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000067C9 File Offset: 0x000049C9
	private IEnumerator<float> BlinkingRoutine()
	{
		while (this._isAllowedToBlink)
		{
			this.Blink();
			yield return Timing.WaitForSeconds(this._blinkFrequency + Random.Range(-1f, 1f));
		}
		yield break;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000067D8 File Offset: 0x000049D8
	public void Blink()
	{
		this.Log("", "Blink");
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			this.Log("Blinking blocked", "Blink");
			return;
		}
		this._animator.Play(this._blinkAnimationName, this._animatorBlinkLayer, 0f);
	}

	// Token: 0x04000137 RID: 311
	[SerializeField]
	private bool _isAllowedToBlink = true;

	// Token: 0x04000138 RID: 312
	[SerializeField]
	private float _blinkFrequency = 4f;

	// Token: 0x04000139 RID: 313
	[SerializeField]
	private string _blinkAnimationName;

	// Token: 0x0400013A RID: 314
	[SerializeField]
	private Animator _animator;

	// Token: 0x0400013B RID: 315
	[SerializeField]
	private int _animatorBlinkLayer;

	// Token: 0x0400013C RID: 316
	[SerializeField]
	private List<BoolRef> _blockers;
}
