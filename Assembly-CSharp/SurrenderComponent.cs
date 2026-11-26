using System;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000128 RID: 296
public class SurrenderComponent : MonoBehaviour
{
	// Token: 0x060007ED RID: 2029 RVA: 0x00021E25 File Offset: 0x00020025
	public void AllowSurrender()
	{
		this._surrenderAllowed = true;
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x00021E30 File Offset: 0x00020030
	private void Update()
	{
		if (this._surrenderAllowed && Input.GetButtonDown("Surrender"))
		{
			this._surrenderAllowed = false;
			Timing.DoDelayDo(this._surrenderDuration, delegate
			{
				Event<float> onSurrenderBegin = this._onSurrenderBegin;
				if (onSurrenderBegin == null)
				{
					return;
				}
				onSurrenderBegin.Invoke(this._surrenderDuration);
			}, delegate
			{
				Event<Void> onSurrenderDone = this._onSurrenderDone;
				if (onSurrenderDone == null)
				{
					return;
				}
				onSurrenderDone.Invoke();
			}, base.gameObject, this.GetHashCode().ToString(), SingletonBehavior.Overwrite);
		}
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00021E94 File Offset: 0x00020094
	private void DebugSurrender()
	{
		Timing.DoDelayDo(this._surrenderDuration, delegate
		{
			Event<float> onSurrenderBegin = this._onSurrenderBegin;
			if (onSurrenderBegin == null)
			{
				return;
			}
			onSurrenderBegin.Invoke(this._surrenderDuration);
		}, delegate
		{
			Event<Void> onSurrenderDone = this._onSurrenderDone;
			if (onSurrenderDone == null)
			{
				return;
			}
			onSurrenderDone.Invoke();
		}, base.gameObject, this.GetHashCode().ToString(), SingletonBehavior.Overwrite);
	}

	// Token: 0x040006AE RID: 1710
	[SerializeField]
	private float _surrenderDuration = 4f;

	// Token: 0x040006AF RID: 1711
	[SerializeField]
	private Event<float> _onSurrenderBegin;

	// Token: 0x040006B0 RID: 1712
	[SerializeField]
	private Event<Void> _onSurrenderDone;

	// Token: 0x040006B1 RID: 1713
	private bool _surrenderAllowed;
}
