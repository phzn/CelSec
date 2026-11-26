using System;
using DG.Tweening;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000008 RID: 8
public class AudioSource2D : MonoBehaviour
{
	// Token: 0x06000014 RID: 20 RVA: 0x000023D5 File Offset: 0x000005D5
	private void OnValidate()
	{
		if (this._audioSource == null)
		{
			this._audioSource = base.GetComponent<AudioSource>();
		}
		if (this._audioSource != null)
		{
			this._audioSource.spatialBlend = 0f;
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000240F File Offset: 0x0000060F
	private void Awake()
	{
		this._audioSource.volume = this._maxVolume;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002422 File Offset: 0x00000622
	private void OnEnable()
	{
		this._currentMaxVolume = this._maxVolume;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002430 File Offset: 0x00000630
	private void Update()
	{
		Camera main = Camera.main;
		if (main == null || this._audioSource == null)
		{
			return;
		}
		float num = 0f;
		Vector3 position = main.transform.position;
		float num2 = main.orthographicSize * 2f;
		float num3 = num2 * main.aspect;
		Rect rect = new Rect(position.x - num3 / 2f, position.y - num2 / 2f, num3, num2);
		Vector2 vector = base.transform.position;
		if (rect.Contains(vector))
		{
			num = this._currentMaxVolume;
		}
		else
		{
			float num4 = Mathf.Max(new float[]
			{
				0f,
				rect.xMin - vector.x,
				vector.x - rect.xMax
			});
			float num5 = Mathf.Max(new float[]
			{
				0f,
				rect.yMin - vector.y,
				vector.y - rect.yMax
			});
			float num6 = Mathf.Sqrt(num4 * num4 + num5 * num5);
			if (num6 <= this._falloffRange && this._falloffRange > 0f)
			{
				num = this._currentMaxVolume * (1f - num6 / this._falloffRange);
			}
		}
		float num7 = ((this._masterVolume != null) ? this._masterVolume.value : 1f);
		this._audioSource.volume = num * num7;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000025A8 File Offset: 0x000007A8
	private void OnDrawGizmosSelected()
	{
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		float num = main.orthographicSize * 2f;
		float num2 = num * main.aspect;
		Vector3 vector = new Vector3(num2, num, 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(base.transform.position, vector);
		Vector3 vector2 = new Vector3(num2 + this._falloffRange * 2f, num + this._falloffRange * 2f, 0.1f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(base.transform.position, vector2);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00002648 File Offset: 0x00000848
	public void FadeIn(float duration)
	{
		if (!this._audioSource.isPlaying)
		{
			this._audioSource.Play();
		}
		DOTween.To(() => this._currentMaxVolume, delegate(float x)
		{
			this._currentMaxVolume = x;
		}, this._maxVolume, duration);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002687 File Offset: 0x00000887
	public void FadeOut(float duration)
	{
		DOTween.To(() => this._currentMaxVolume, delegate(float x)
		{
			this._currentMaxVolume = x;
		}, 0f, duration);
	}

	// Token: 0x0400001A RID: 26
	[Header("Volume Settings")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _maxVolume = 1f;

	// Token: 0x0400001B RID: 27
	[Tooltip("How far the sound travels outside the screen before fading to zero.")]
	[SerializeField]
	private float _falloffRange = 10f;

	// Token: 0x0400001C RID: 28
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x0400001D RID: 29
	[SerializeField]
	private FloatSO _masterVolume;

	// Token: 0x0400001E RID: 30
	private float _currentMaxVolume;
}
