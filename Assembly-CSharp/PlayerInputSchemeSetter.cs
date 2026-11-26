using System;
using QuickLog;
using UnityEngine;
using UnityEngine.InputSystem;
using WorkflowSO;

// Token: 0x020000CE RID: 206
[RequireComponent(typeof(PlayerInput))]
public class PlayerInputSchemeSetter : MonoBehaviour, ILoggable
{
	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001A9ED File Offset: 0x00018BED
	// (set) Token: 0x060005FA RID: 1530 RVA: 0x0001A9F5 File Offset: 0x00018BF5
	public bool debugMessages { get; private set; }

	// Token: 0x060005FB RID: 1531 RVA: 0x0001A9FE File Offset: 0x00018BFE
	private void Awake()
	{
		this._playerInput = base.GetComponent<PlayerInput>();
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x0001AA0C File Offset: 0x00018C0C
	private void OnEnable()
	{
		this._currentControlScheme.OnChange_Register(new Action<string>(this.SetControlScheme), true);
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x0001AA26 File Offset: 0x00018C26
	private void OnDisable()
	{
		this._currentControlScheme.OnChange_Unregister(new Action<string>(this.SetControlScheme));
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0001AA40 File Offset: 0x00018C40
	private void SetControlScheme(string scheme)
	{
		this.Log("Setting control scheme to " + scheme, "SetControlScheme");
		this._playerInput.SwitchCurrentControlScheme(scheme, this._playerInput.devices.ToArray());
		this.Log("Current control scheme is " + this._playerInput.currentControlScheme, "SetControlScheme");
	}

	// Token: 0x040004FA RID: 1274
	[SerializeField]
	private StringSO _currentControlScheme;

	// Token: 0x040004FB RID: 1275
	private PlayerInput _playerInput;
}
