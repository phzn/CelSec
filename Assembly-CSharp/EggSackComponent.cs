using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200015A RID: 346
public class EggSackComponent : MonoBehaviour
{
	// Token: 0x06000944 RID: 2372 RVA: 0x00025FCC File Offset: 0x000241CC
	private void Awake()
	{
		if (this._target == null)
		{
			this._target = base.transform;
		}
		this._initialLocalPosition = this._target.localPosition;
		this._noiseSeedX = Random.Range(0f, 100f);
		this._noiseSeedY = Random.Range(100f, 200f);
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x0002602E File Offset: 0x0002422E
	private void OnDisable()
	{
		this.StopVibration();
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00026038 File Offset: 0x00024238
	private void Update()
	{
		if (!this._isVibrating)
		{
			return;
		}
		float num = (Mathf.PerlinNoise(Time.time * (float)this._vibrato, this._noiseSeedX) * 2f - 1f) * this._currentStrength;
		float num2 = (Mathf.PerlinNoise(this._noiseSeedY, Time.time * (float)this._vibrato) * 2f - 1f) * this._currentStrength;
		this._target.localPosition = this._initialLocalPosition + new Vector3(num, num2, 0f);
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x000260C8 File Offset: 0x000242C8
	public void StopVibration()
	{
		Tween strengthTween = this._strengthTween;
		if (strengthTween != null)
		{
			strengthTween.Kill(false);
		}
		this._isVibrating = false;
		this._currentStrength = 0f;
		if (this._target != null)
		{
			this._target.localPosition = this._initialLocalPosition;
		}
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x00026118 File Offset: 0x00024318
	public void TriggerSpawn()
	{
		this.StopVibration();
		this._isVibrating = true;
		this._OnSpawnTriggered.Invoke(this._rampUpDuration);
		this._strengthTween = DOTween.To(() => this._currentStrength, delegate(float strength)
		{
			this._currentStrength = strength;
		}, this._maxStrength, this._rampUpDuration).SetEase(this._ease).OnComplete(delegate
		{
			this.StopVibration();
			this.onSpawn.Invoke();
		});
	}

	// Token: 0x040007B3 RID: 1971
	[SerializeField]
	private float _rampUpDuration = 1.5f;

	// Token: 0x040007B4 RID: 1972
	[SerializeField]
	private float _maxStrength = 0.5f;

	// Token: 0x040007B5 RID: 1973
	[SerializeField]
	[Tooltip("The frequency of the vibration. Higher is faster.")]
	private int _vibrato = 30;

	// Token: 0x040007B6 RID: 1974
	[SerializeField]
	private Ease _ease = Ease.Linear;

	// Token: 0x040007B7 RID: 1975
	[SerializeField]
	private Event<Void> onSpawn;

	// Token: 0x040007B8 RID: 1976
	[SerializeField]
	private Transform _target;

	// Token: 0x040007B9 RID: 1977
	[SerializeField]
	private Event<float> _OnSpawnTriggered;

	// Token: 0x040007BA RID: 1978
	private Vector3 _initialLocalPosition;

	// Token: 0x040007BB RID: 1979
	private Tween _strengthTween;

	// Token: 0x040007BC RID: 1980
	private float _currentStrength;

	// Token: 0x040007BD RID: 1981
	private float _noiseSeedX;

	// Token: 0x040007BE RID: 1982
	private float _noiseSeedY;

	// Token: 0x040007BF RID: 1983
	private bool _isVibrating;
}
