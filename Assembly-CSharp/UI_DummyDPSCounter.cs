using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Token: 0x02000143 RID: 323
public class UI_DummyDPSCounter : MonoBehaviour
{
	// Token: 0x060008B6 RID: 2230 RVA: 0x00024874 File Offset: 0x00022A74
	private void Update()
	{
		this._timeElapsed += Time.deltaTime;
		while (this._damageInstances.Count > 0 && this._timeElapsed - this._damageInstances.Peek().timestamp > this._damageWindow)
		{
			this._totalDamage -= this._damageInstances.Dequeue().damage;
		}
		float num = this._totalDamage / this._damageWindow;
		this._textDPSCounter.text = string.Format("{0:F2}", Mathf.Abs(num));
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x0002490D File Offset: 0x00022B0D
	public void AddDamage(float damage)
	{
		this._totalDamage += damage;
		this._damageInstances.Enqueue(new UI_DummyDPSCounter.DamageInstance(this._timeElapsed, damage));
	}

	// Token: 0x0400074C RID: 1868
	[SerializeField]
	private float _damageWindow = 1f;

	// Token: 0x0400074D RID: 1869
	[SerializeField]
	private TextMeshProUGUI _textDPSCounter;

	// Token: 0x0400074E RID: 1870
	private float _totalDamage;

	// Token: 0x0400074F RID: 1871
	private float _timeElapsed;

	// Token: 0x04000750 RID: 1872
	private Queue<UI_DummyDPSCounter.DamageInstance> _damageInstances = new Queue<UI_DummyDPSCounter.DamageInstance>();

	// Token: 0x02000264 RID: 612
	private class DamageInstance
	{
		// Token: 0x06000D60 RID: 3424 RVA: 0x00031463 File Offset: 0x0002F663
		public DamageInstance(float timestamp, float damage)
		{
			this.timestamp = timestamp;
			this.damage = damage;
		}

		// Token: 0x04000B89 RID: 2953
		public float timestamp;

		// Token: 0x04000B8A RID: 2954
		public float damage;
	}
}
