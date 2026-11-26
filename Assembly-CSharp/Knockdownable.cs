using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000A7 RID: 167
public class Knockdownable : MonoBehaviour, ILoggable
{
	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060004DE RID: 1246 RVA: 0x0001681B File Offset: 0x00014A1B
	// (set) Token: 0x060004DF RID: 1247 RVA: 0x00016823 File Offset: 0x00014A23
	public bool debugMessages { get; private set; }

	// Token: 0x060004E0 RID: 1248 RVA: 0x0001682C File Offset: 0x00014A2C
	private void OnEnable()
	{
		this._isKnockedDown.value = false;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0001683C File Offset: 0x00014A3C
	public void Knockdown()
	{
		this.Log("", "Knockdown");
		this._isKnockedDown.value = true;
		Event<Void> onKnockedDown = this._OnKnockedDown;
		if (onKnockedDown != null)
		{
			onKnockedDown.Invoke();
		}
		if (!this._isMindBroken.value)
		{
			this.Log("Is not mind broken, starting struggle", "Knockdown");
			this._struggleComponent.Struggle(false, delegate(StruggleComponent.Result result)
			{
				this.GetUp();
			}, this._struggleEaseMultiplier);
		}
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x000168B1 File Offset: 0x00014AB1
	public void GetUp()
	{
		this.Log("", "GetUp");
		this._struggleComponent.StopStruggle();
		this._isKnockedDown.value = false;
		Event<Void> onGetUp = this._OnGetUp;
		if (onGetUp == null)
		{
			return;
		}
		onGetUp.Invoke();
	}

	// Token: 0x04000408 RID: 1032
	[SerializeField]
	private float _struggleEaseMultiplier = 3f;

	// Token: 0x04000409 RID: 1033
	[SerializeField]
	private BoolRef _isKnockedDown;

	// Token: 0x0400040A RID: 1034
	[SerializeField]
	private BoolRef _isMindBroken;

	// Token: 0x0400040B RID: 1035
	[SerializeField]
	private StruggleComponent _struggleComponent;

	// Token: 0x0400040C RID: 1036
	[SerializeField]
	private Event<Void> _OnKnockedDown;

	// Token: 0x0400040D RID: 1037
	[SerializeField]
	private Event<Void> _OnGetUp;
}
