using System;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000E2 RID: 226
public class RangeTrigger : MonoBehaviour, ILoggable
{
	// Token: 0x17000100 RID: 256
	// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001C444 File Offset: 0x0001A644
	// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001C44C File Offset: 0x0001A64C
	public bool debugMessages { get; private set; }

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001C458 File Offset: 0x0001A658
	private Vector2 targetPosition
	{
		get
		{
			RangeTrigger.TargetType targetType = this.targetType;
			Vector2 vector;
			if (targetType != RangeTrigger.TargetType.Transform)
			{
				if (targetType != RangeTrigger.TargetType.Vector2SO)
				{
					vector = Vector2.zero;
				}
				else
				{
					vector = this.targetSO.value;
				}
			}
			else
			{
				vector = this.targetTransform.position;
			}
			return vector;
		}
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x0001C4A0 File Offset: 0x0001A6A0
	private void OnEnable()
	{
		if (this._invokeOnEnable)
		{
			float num = Vector2.Distance(base.transform.position, this.targetPosition);
			this.isWithinRange = num <= this.range;
			ExtEvent<bool> extEvent = this.onRangeStateChanged;
			if (extEvent != null)
			{
				extEvent.Invoke(this._invert ? (!this.isWithinRange) : this.isWithinRange);
			}
			if (this.isWithinRange)
			{
				ExtEvent extEvent2 = this.onRangeEnter;
				if (extEvent2 != null)
				{
					extEvent2.Invoke();
				}
			}
			else
			{
				ExtEvent extEvent3 = this.onRangeExit;
				if (extEvent3 != null)
				{
					extEvent3.Invoke();
				}
			}
			this.Log(string.Format("Range state initialized on enable. Is within range: {0}", this.isWithinRange), "OnEnable");
		}
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0001C55C File Offset: 0x0001A75C
	private void Update()
	{
		Vector2 targetPosition = this.targetPosition;
		float num = Vector2.Distance(base.transform.position, targetPosition);
		bool flag = this.isWithinRange;
		this.isWithinRange = num <= this.range;
		if (flag != this.isWithinRange)
		{
			ExtEvent<bool> extEvent = this.onRangeStateChanged;
			if (extEvent != null)
			{
				extEvent.Invoke(this._invert ? (!this.isWithinRange) : this.isWithinRange);
			}
			if (this.isWithinRange)
			{
				ExtEvent extEvent2 = this.onRangeEnter;
				if (extEvent2 != null)
				{
					extEvent2.Invoke();
				}
			}
			else
			{
				ExtEvent extEvent3 = this.onRangeExit;
				if (extEvent3 != null)
				{
					extEvent3.Invoke();
				}
			}
			this.Log(string.Format("Range state changed. Is within range: {0}", this.isWithinRange), "Update");
		}
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0001C61D File Offset: 0x0001A81D
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = (this.isWithinRange ? Color.green : Color.red);
		this.DrawWireCircle2D(base.transform.position, this.range);
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x0001C650 File Offset: 0x0001A850
	private void DrawWireCircle2D(Vector3 position, float radius)
	{
		int num = 32;
		float num2 = 360f / (float)num;
		Vector3 vector = Vector3.zero;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i <= num; i++)
		{
			float num3 = (float)i * num2;
			zero.x = position.x + radius * Mathf.Cos(num3 * 0.017453292f);
			zero.y = position.y + radius * Mathf.Sin(num3 * 0.017453292f);
			if (i > 0)
			{
				Gizmos.DrawLine(vector, zero);
			}
			vector = zero;
		}
	}

	// Token: 0x04000553 RID: 1363
	[SerializeField]
	private RangeTrigger.TargetType targetType;

	// Token: 0x04000554 RID: 1364
	[SerializeField]
	private Transform targetTransform;

	// Token: 0x04000555 RID: 1365
	[SerializeField]
	private Vector2SO targetSO;

	// Token: 0x04000556 RID: 1366
	[SerializeField]
	private float range;

	// Token: 0x04000557 RID: 1367
	[SerializeField]
	private ExtEvent<bool> onRangeStateChanged;

	// Token: 0x04000558 RID: 1368
	[SerializeField]
	private ExtEvent onRangeEnter;

	// Token: 0x04000559 RID: 1369
	[SerializeField]
	private ExtEvent onRangeExit;

	// Token: 0x0400055A RID: 1370
	[SerializeField]
	private bool _invert;

	// Token: 0x0400055B RID: 1371
	[SerializeField]
	private bool _invokeOnEnable = true;

	// Token: 0x0400055C RID: 1372
	private bool isWithinRange;

	// Token: 0x0200022A RID: 554
	private enum TargetType
	{
		// Token: 0x04000AF4 RID: 2804
		Transform,
		// Token: 0x04000AF5 RID: 2805
		Vector2SO
	}
}
