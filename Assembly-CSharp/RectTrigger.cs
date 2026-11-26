using System;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000174 RID: 372
public class RectTrigger : MonoBehaviour, ILoggable
{
	// Token: 0x17000179 RID: 377
	// (get) Token: 0x060009BC RID: 2492 RVA: 0x00027C70 File Offset: 0x00025E70
	// (set) Token: 0x060009BD RID: 2493 RVA: 0x00027C78 File Offset: 0x00025E78
	public bool debugMessages { get; private set; }

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x060009BE RID: 2494 RVA: 0x00027C84 File Offset: 0x00025E84
	private Vector2 targetPosition
	{
		get
		{
			RectTrigger.TargetType targetType = this.targetType;
			Vector2 vector;
			if (targetType != RectTrigger.TargetType.Transform)
			{
				if (targetType != RectTrigger.TargetType.Vector2SO)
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

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x060009BF RID: 2495 RVA: 0x00027CC9 File Offset: 0x00025EC9
	private Vector2 RectangleCenter
	{
		get
		{
			return base.transform.position + this.offset;
		}
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x00027CE8 File Offset: 0x00025EE8
	private void OnEnable()
	{
		if (this._invokeOnEnable)
		{
			this.isWithinRange = this.CheckIsWithinRange();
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
			this.Log(string.Format("RectTrigger state initialized on enable. Is within range: {0}", this.isWithinRange), "OnEnable");
		}
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x00027D84 File Offset: 0x00025F84
	private void Update()
	{
		bool flag = this.isWithinRange;
		this.isWithinRange = this.CheckIsWithinRange();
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
			this.Log(string.Format("RectTrigger state changed. Is within range: {0}", this.isWithinRange), "Update");
		}
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x00027E24 File Offset: 0x00026024
	private bool CheckIsWithinRange()
	{
		Vector2 rectangleCenter = this.RectangleCenter;
		Vector2 targetPosition = this.targetPosition;
		float num = this.size.x / 2f;
		float num2 = this.size.y / 2f;
		bool flag = Mathf.Abs(targetPosition.x - rectangleCenter.x) <= num;
		bool flag2 = Mathf.Abs(targetPosition.y - rectangleCenter.y) <= num2;
		return flag && flag2;
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00027E98 File Offset: 0x00026098
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = (this.isWithinRange ? Color.green : Color.red);
		Gizmos.DrawWireCube(this.RectangleCenter, this.size);
	}

	// Token: 0x0400084D RID: 2125
	[SerializeField]
	private RectTrigger.TargetType targetType;

	// Token: 0x0400084E RID: 2126
	[SerializeField]
	private Transform targetTransform;

	// Token: 0x0400084F RID: 2127
	[SerializeField]
	private Vector2SO targetSO;

	// Token: 0x04000850 RID: 2128
	[Tooltip("The total width and height of the rectangular trigger area.")]
	[SerializeField]
	private Vector2 size = new Vector2(2f, 2f);

	// Token: 0x04000851 RID: 2129
	[Tooltip("The offset of the rectangle's center from this object's position.")]
	[SerializeField]
	private Vector2 offset = Vector2.zero;

	// Token: 0x04000852 RID: 2130
	[SerializeField]
	private ExtEvent<bool> onRangeStateChanged;

	// Token: 0x04000853 RID: 2131
	[SerializeField]
	private ExtEvent onRangeEnter;

	// Token: 0x04000854 RID: 2132
	[SerializeField]
	private ExtEvent onRangeExit;

	// Token: 0x04000855 RID: 2133
	[SerializeField]
	private bool _invert;

	// Token: 0x04000856 RID: 2134
	[SerializeField]
	private bool _invokeOnEnable = true;

	// Token: 0x04000857 RID: 2135
	private bool isWithinRange;

	// Token: 0x02000281 RID: 641
	private enum TargetType
	{
		// Token: 0x04000BE3 RID: 3043
		Transform,
		// Token: 0x04000BE4 RID: 3044
		Vector2SO
	}
}
