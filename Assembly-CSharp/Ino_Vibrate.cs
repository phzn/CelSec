using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class Ino_Vibrate : MonoBehaviour
{
	// Token: 0x06000498 RID: 1176 RVA: 0x00015E19 File Offset: 0x00014019
	private void Awake()
	{
		this._initialPosition = this._target.localPosition;
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x00015E2C File Offset: 0x0001402C
	public void Vibrate()
	{
		this._target.DOShakePosition(this._duration, this._strength, this._vibrato, this._randomness, false, true, ShakeRandomnessMode.Full).OnComplete(delegate
		{
			this._target.transform.localPosition = this._initialPosition;
		});
	}

	// Token: 0x040003D5 RID: 981
	[SerializeField]
	private Transform _target;

	// Token: 0x040003D6 RID: 982
	[Space]
	[SerializeField]
	private float _duration = 0.4f;

	// Token: 0x040003D7 RID: 983
	[SerializeField]
	private float _strength = 0.4f;

	// Token: 0x040003D8 RID: 984
	[SerializeField]
	private int _vibrato = 13;

	// Token: 0x040003D9 RID: 985
	[SerializeField]
	private float _randomness = 90f;

	// Token: 0x040003DA RID: 986
	private Vector3 _initialPosition;
}
