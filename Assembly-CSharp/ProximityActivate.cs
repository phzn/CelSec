using System;
using UnityEngine;

// Token: 0x02000182 RID: 386
public class ProximityActivate : MonoBehaviour
{
	// Token: 0x06000A03 RID: 2563 RVA: 0x00029BA0 File Offset: 0x00027DA0
	private void Start()
	{
		this.originRotation = base.transform.rotation;
		this.alpha = (float)(this.activeState ? 1 : (-1));
		if (this.activator == null)
		{
			this.activator = Camera.main.transform;
		}
		this.infoIcon.SetActive(this.infoPanel != null);
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x00029C08 File Offset: 0x00027E08
	private bool IsTargetNear()
	{
		if ((this.distanceActivator.position - this.activator.position).sqrMagnitude < this.distance * this.distance)
		{
			if (this.lookAtActivator != null)
			{
				Vector3 vector = this.lookAtActivator.position - this.activator.position;
				if (Vector3.Dot(this.activator.forward, vector.normalized) > 0.95f)
				{
					return true;
				}
			}
			Vector3 vector2 = this.target.transform.position - this.activator.position;
			if (Vector3.Dot(this.activator.forward, vector2.normalized) > 0.95f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x00029CD8 File Offset: 0x00027ED8
	private void Update()
	{
		if (!this.activeState)
		{
			if (this.IsTargetNear())
			{
				this.alpha = 1f;
				this.activeState = true;
			}
		}
		else if (!this.IsTargetNear())
		{
			this.alpha = -1f;
			this.activeState = false;
			this.enableInfoPanel = false;
		}
		this.target.alpha = Mathf.Clamp01(this.target.alpha + this.alpha * Time.deltaTime);
		if (this.infoPanel != null)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				this.enableInfoPanel = !this.enableInfoPanel;
			}
			this.infoPanel.alpha = Mathf.Lerp(this.infoPanel.alpha, Mathf.Clamp01(this.enableInfoPanel ? this.alpha : 0f), Time.deltaTime * 10f);
		}
		if (this.lookAtCamera)
		{
			if (this.activeState)
			{
				this.targetRotation = Quaternion.LookRotation(this.activator.position - base.transform.position);
			}
			else
			{
				this.targetRotation = this.originRotation;
			}
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, this.targetRotation, Time.deltaTime);
		}
	}

	// Token: 0x04000895 RID: 2197
	public Transform distanceActivator;

	// Token: 0x04000896 RID: 2198
	public Transform lookAtActivator;

	// Token: 0x04000897 RID: 2199
	public float distance;

	// Token: 0x04000898 RID: 2200
	public Transform activator;

	// Token: 0x04000899 RID: 2201
	public bool activeState;

	// Token: 0x0400089A RID: 2202
	public CanvasGroup target;

	// Token: 0x0400089B RID: 2203
	public bool lookAtCamera = true;

	// Token: 0x0400089C RID: 2204
	public bool enableInfoPanel;

	// Token: 0x0400089D RID: 2205
	public GameObject infoIcon;

	// Token: 0x0400089E RID: 2206
	private float alpha;

	// Token: 0x0400089F RID: 2207
	public CanvasGroup infoPanel;

	// Token: 0x040008A0 RID: 2208
	private Quaternion originRotation;

	// Token: 0x040008A1 RID: 2209
	private Quaternion targetRotation;
}
