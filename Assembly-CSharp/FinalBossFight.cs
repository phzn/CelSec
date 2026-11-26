using System;
using System.Collections.Generic;
using DG.Tweening;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200015C RID: 348
public class FinalBossFight : MonoBehaviour
{
	// Token: 0x06000952 RID: 2386 RVA: 0x00026291 File Offset: 0x00024491
	private void SetBossAppearPos()
	{
		this._bossAppearPos = this._mainBoss.transform.position;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x000262A9 File Offset: 0x000244A9
	private void SetBossHiddenPos()
	{
		this._bossHiddenPos = this._mainBoss.transform.position;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x000262C1 File Offset: 0x000244C1
	private void SetSpawnerLeftAppearPos()
	{
		this._spawnerLeftAppearPos = this._spawnerLeft.transform.position;
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x000262D9 File Offset: 0x000244D9
	private void SetSpawnerLeftHiddenPos()
	{
		this._spawnerLeftHiddenPos = this._spawnerLeft.transform.position;
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x000262F1 File Offset: 0x000244F1
	private void SetSpawnerRightAppearPos()
	{
		this._spawnerRightAppearPos = this._spawnerRight.transform.position;
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x00026309 File Offset: 0x00024509
	private void SetSpawnerRightHiddenPos()
	{
		this._spawnerRightHiddenPos = this._spawnerRight.transform.position;
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x00026321 File Offset: 0x00024521
	public void StartFight()
	{
		this._mainBoss.transform.DOMove(this._bossHiddenPos, this._timeForBossToDisappearFirstTime, false);
		Timing.CallDelayed(this._timeForBossToDisappearFirstTime, delegate
		{
			this._spawnerLeft.transform.position = this._spawnerLeftHiddenPos;
			this._spawnerRight.transform.position = this._spawnerRightHiddenPos;
			this._currentStageHandle = Timing.RunCoroutine(this._Stage1());
		});
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x00026359 File Offset: 0x00024559
	public void DebugKill()
	{
		this.Hurt();
		this.Hurt();
		this.Hurt();
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00026370 File Offset: 0x00024570
	public void Hurt()
	{
		Timing.KillCoroutines(this._currentStageHandle);
		this.health--;
		if (this.health <= 0)
		{
			Event<Void> onDeath = this._OnDeath;
			if (onDeath != null)
			{
				onDeath.Invoke();
			}
			this._animatorBoss.PlayFromStart("Death");
			return;
		}
		this._currentStageHandle = Timing.RunCoroutine(this._HandleHurt());
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x000263D3 File Offset: 0x000245D3
	private IEnumerator<float> _HandleHurt()
	{
		Event<Void> onHurt = this._OnHurt;
		if (onHurt != null)
		{
			onHurt.Invoke();
		}
		this._animatorBoss.PlayFromStart("Hurt");
		Event<Void> hideWeakpoints = this._HideWeakpoints;
		if (hideWeakpoints != null)
		{
			hideWeakpoints.Invoke();
		}
		Debug.Log("Tweening away!");
		DOTween.Kill(this._mainBoss.transform, false);
		DOTween.Kill(this._spawnerLeft.transform, false);
		DOTween.Kill(this._spawnerRight.transform, false);
		Sequence seqIn = DOTween.Sequence();
		seqIn.Join(this._spawnerLeft.transform.DOMove(this._spawnerLeftHiddenPos, this._tweenSpeedByStage[2], false));
		seqIn.Join(this._spawnerRight.transform.DOMove(this._spawnerRightHiddenPos, this._tweenSpeedByStage[2], false));
		seqIn.Join(this._mainBoss.transform.DOMove(this._bossHiddenPos, this._tweenSpeedByStage[2], false));
		yield return Timing.WaitUntilFalse(() => seqIn.IsPlaying());
		Debug.Log("Done tweening away!");
		if (this.health <= 1)
		{
			this._currentStageHandle = Timing.RunCoroutine(this._Stage3());
		}
		else if (this.health <= 2)
		{
			this._currentStageHandle = Timing.RunCoroutine(this._Stage2());
		}
		else
		{
			Debug.LogError("Shouldn't be reached, playing Stage 1 as fallback.");
			this._currentStageHandle = Timing.RunCoroutine(this._Stage1());
		}
		yield break;
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x000263E2 File Offset: 0x000245E2
	private IEnumerator<float> _Stage1()
	{
		Debug.Log("Starting Stage 1");
		for (;;)
		{
			FinalBossFight.<>c__DisplayClass32_0 CS$<>8__locals1 = new FinalBossFight.<>c__DisplayClass32_0();
			Event<Void> hideWeakpoints = this._HideWeakpoints;
			if (hideWeakpoints != null)
			{
				hideWeakpoints.Invoke();
			}
			Debug.Log("Stage 1 Phase: Hiding boss, showing left spawner.");
			CS$<>8__locals1.seqOut = DOTween.Sequence();
			CS$<>8__locals1.seqOut.Join(this._mainBoss.transform.DOMove(this._bossHiddenPos, this._tweenSpeedByStage[0], false));
			CS$<>8__locals1.seqOut.Join(this._spawnerLeft.transform.DOMove(this._spawnerLeftAppearPos, this._tweenSpeedByStage[0], false));
			yield return Timing.WaitUntilFalse(() => CS$<>8__locals1.seqOut.IsPlaying());
			Debug.Log("Stage 1 Phase: Activating left spawner.");
			this._spawnerLeftSpawners.SetActive(true);
			yield return Timing.WaitForSeconds(this._spawnDurationByStage[0]);
			this._spawnerLeftSpawners.SetActive(false);
			Debug.Log("Stage 1 Phase: Hiding left spawner, showing boss.");
			CS$<>8__locals1.seqIn = DOTween.Sequence();
			CS$<>8__locals1.seqIn.Join(this._spawnerLeft.transform.DOMove(this._spawnerLeftHiddenPos, this._tweenSpeedByStage[0], false));
			CS$<>8__locals1.seqIn.Join(this._mainBoss.transform.DOMove(this._bossAppearPos, this._tweenSpeedByStage[0], false));
			yield return Timing.WaitUntilFalse(() => CS$<>8__locals1.seqIn.IsPlaying());
			Debug.Log("Stage 1 Phase: Boss vulnerable.");
			Event<Void> showWeakpoints = this._ShowWeakpoints;
			if (showWeakpoints != null)
			{
				showWeakpoints.Invoke();
			}
			this._animatorBoss.PlayFromStart("Spawn");
			yield return Timing.WaitForSeconds(this._mainSpawnDuration);
			yield return float.NegativeInfinity;
			Debug.Log("Stage 1: Loop restarting.");
			CS$<>8__locals1 = null;
		}
		yield break;
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x000263F1 File Offset: 0x000245F1
	private IEnumerator<float> _Stage2()
	{
		Debug.Log("Starting Stage 2");
		for (;;)
		{
			FinalBossFight.<>c__DisplayClass33_0 CS$<>8__locals1 = new FinalBossFight.<>c__DisplayClass33_0();
			Event<Void> hideWeakpoints = this._HideWeakpoints;
			if (hideWeakpoints != null)
			{
				hideWeakpoints.Invoke();
			}
			Debug.Log("Stage 2 Phase: Hiding boss, showing right spawner.");
			CS$<>8__locals1.seqOut = DOTween.Sequence();
			CS$<>8__locals1.seqOut.Join(this._mainBoss.transform.DOMove(this._bossHiddenPos, this._tweenSpeedByStage[1], false));
			CS$<>8__locals1.seqOut.Join(this._spawnerRight.transform.DOMove(this._spawnerRightAppearPos, this._tweenSpeedByStage[1], false));
			yield return Timing.WaitUntilFalse(() => CS$<>8__locals1.seqOut.IsPlaying());
			Debug.Log("Stage 2 Phase: Activating right spawner.");
			this._spawnerRightSpawners.SetActive(true);
			yield return Timing.WaitForSeconds(this._spawnDurationByStage[1]);
			this._spawnerRightSpawners.SetActive(false);
			Debug.Log("Stage 2 Phase: Hiding right spawner, showing boss.");
			CS$<>8__locals1.seqIn = DOTween.Sequence();
			CS$<>8__locals1.seqIn.Join(this._spawnerRight.transform.DOMove(this._spawnerRightHiddenPos, this._tweenSpeedByStage[1], false));
			CS$<>8__locals1.seqIn.Join(this._mainBoss.transform.DOMove(this._bossAppearPos, this._tweenSpeedByStage[1], false));
			yield return Timing.WaitUntilFalse(() => CS$<>8__locals1.seqIn.IsPlaying());
			Debug.Log("Stage 2 Phase: Boss vulnerable.");
			Event<Void> showWeakpoints = this._ShowWeakpoints;
			if (showWeakpoints != null)
			{
				showWeakpoints.Invoke();
			}
			this._animatorBoss.PlayFromStart("Spawn");
			yield return Timing.WaitForSeconds(this._mainSpawnDuration);
			yield return float.NegativeInfinity;
			Debug.Log("Stage 2: Loop restarting.");
			CS$<>8__locals1 = null;
		}
		yield break;
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x00026400 File Offset: 0x00024600
	private IEnumerator<float> _Stage3()
	{
		Debug.Log("Starting Stage 3");
		for (;;)
		{
			FinalBossFight.<>c__DisplayClass34_0 CS$<>8__locals1 = new FinalBossFight.<>c__DisplayClass34_0();
			Event<Void> hideWeakpoints = this._HideWeakpoints;
			if (hideWeakpoints != null)
			{
				hideWeakpoints.Invoke();
			}
			Debug.Log("Stage 3 Phase: Hiding boss, showing both spawners.");
			CS$<>8__locals1.seqOut = DOTween.Sequence();
			CS$<>8__locals1.seqOut.Join(this._mainBoss.transform.DOMove(this._bossHiddenPos, this._tweenSpeedByStage[2], false));
			CS$<>8__locals1.seqOut.Join(this._spawnerLeft.transform.DOMove(this._spawnerLeftAppearPos, this._tweenSpeedByStage[2], false));
			CS$<>8__locals1.seqOut.Join(this._spawnerRight.transform.DOMove(this._spawnerRightAppearPos, this._tweenSpeedByStage[2], false));
			yield return Timing.WaitUntilFalse(() => CS$<>8__locals1.seqOut.IsPlaying());
			Debug.Log("Stage 3 Phase: Activating both spawners.");
			this._spawnerLeftSpawners.SetActive(true);
			this._spawnerRightSpawners.SetActive(true);
			yield return Timing.WaitForSeconds(this._spawnDurationByStage[2]);
			this._spawnerLeftSpawners.SetActive(false);
			this._spawnerRightSpawners.SetActive(false);
			Debug.Log("Stage 3 Phase: Hiding both spawners, showing boss.");
			CS$<>8__locals1.seqIn = DOTween.Sequence();
			CS$<>8__locals1.seqIn.Join(this._spawnerLeft.transform.DOMove(this._spawnerLeftHiddenPos, this._tweenSpeedByStage[2], false));
			CS$<>8__locals1.seqIn.Join(this._spawnerRight.transform.DOMove(this._spawnerRightHiddenPos, this._tweenSpeedByStage[2], false));
			CS$<>8__locals1.seqIn.Join(this._mainBoss.transform.DOMove(this._bossAppearPos, this._tweenSpeedByStage[2], false));
			yield return Timing.WaitUntilFalse(() => CS$<>8__locals1.seqIn.IsPlaying());
			Debug.Log("Stage 3 Phase: Boss vulnerable.");
			Event<Void> showWeakpoints = this._ShowWeakpoints;
			if (showWeakpoints != null)
			{
				showWeakpoints.Invoke();
			}
			this._animatorBoss.PlayFromStart("Spawn");
			yield return Timing.WaitForSeconds(this._mainSpawnDuration);
			yield return float.NegativeInfinity;
			Debug.Log("Stage 3: Loop restarting.");
			CS$<>8__locals1 = null;
		}
		yield break;
	}

	// Token: 0x040007C3 RID: 1987
	[SerializeField]
	private Event<Void> _OnHurt;

	// Token: 0x040007C4 RID: 1988
	[SerializeField]
	private Event<Void> _OnDeath;

	// Token: 0x040007C5 RID: 1989
	[SerializeField]
	private Event<Void> _ShowWeakpoints;

	// Token: 0x040007C6 RID: 1990
	[SerializeField]
	private Event<Void> _HideWeakpoints;

	// Token: 0x040007C7 RID: 1991
	[SerializeField]
	private float _mainSpawnDuration = 1f;

	// Token: 0x040007C8 RID: 1992
	[SerializeField]
	private Animator _animatorBoss;

	// Token: 0x040007C9 RID: 1993
	[SerializeField]
	private GameObject _mainBoss;

	// Token: 0x040007CA RID: 1994
	[SerializeField]
	private GameObject _spawnerLeft;

	// Token: 0x040007CB RID: 1995
	[SerializeField]
	private GameObject _spawnerLeftSpawners;

	// Token: 0x040007CC RID: 1996
	[SerializeField]
	private GameObject _spawnerRight;

	// Token: 0x040007CD RID: 1997
	[SerializeField]
	private GameObject _spawnerRightSpawners;

	// Token: 0x040007CE RID: 1998
	[SerializeField]
	private Vector3 _bossAppearPos;

	// Token: 0x040007CF RID: 1999
	[SerializeField]
	private Vector3 _bossHiddenPos;

	// Token: 0x040007D0 RID: 2000
	[SerializeField]
	private Vector3 _spawnerLeftAppearPos;

	// Token: 0x040007D1 RID: 2001
	[SerializeField]
	private Vector3 _spawnerLeftHiddenPos;

	// Token: 0x040007D2 RID: 2002
	[SerializeField]
	private Vector3 _spawnerRightAppearPos;

	// Token: 0x040007D3 RID: 2003
	[SerializeField]
	private Vector3 _spawnerRightHiddenPos;

	// Token: 0x040007D4 RID: 2004
	[SerializeField]
	private List<float> _tweenSpeedByStage = new List<float> { 1f, 1.5f, 2f };

	// Token: 0x040007D5 RID: 2005
	[SerializeField]
	private List<float> _spawnDurationByStage = new List<float> { 8f, 10f, 12f };

	// Token: 0x040007D6 RID: 2006
	private int health = 3;

	// Token: 0x040007D7 RID: 2007
	private CoroutineHandle _currentStageHandle;

	// Token: 0x040007D8 RID: 2008
	[SerializeField]
	private float _timeForBossToDisappearFirstTime = 1f;
}
