using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WorkflowSO;

// Token: 0x02000045 RID: 69
[DefaultExecutionOrder(-1000)]
public class PlayerInputComponent : MonoBehaviour
{
	// Token: 0x060001FB RID: 507 RVA: 0x0000A4DD File Offset: 0x000086DD
	private void Awake()
	{
		this.emptyInput = ScriptableObject.CreateInstance<InputSO>();
		this._actions = new PlayerInputActions();
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000A4F8 File Offset: 0x000086F8
	private void OnEnable()
	{
		InputSystem.onBeforeUpdate += this.ClearInputs;
		this._actions.Gameplay.Enable();
		this._actions.Gameplay.Movement.performed += this.OnPerformed_Movement;
		this._actions.Gameplay.Movement.canceled += this.OnCanceled_Movement;
		this._actions.Gameplay.Fire.performed += this.OnPerformed_Fire;
		this._actions.Gameplay.Fire.canceled += this.OnCanceled_Fire;
		this._actions.Gameplay.Reload.started += this.OnStarted_Reload;
		this._actions.Gameplay.Reload.canceled += this.OnCanceled_Reload;
		this._actions.Gameplay.Sprint.performed += this.OnPerformed_Sprint;
		this._actions.Gameplay.Sprint.canceled += this.OnCanceled_Sprint;
		this._actions.Gameplay.Interact.started += this.OnStarted_Interact;
		this._actions.Gameplay.Interact.canceled += this.OnCanceled_Interact;
		this._actions.Gameplay.Surrender.started += this.OnStarted_Surrender;
		this._actions.Gameplay.Surrender.canceled += this.OnCanceled_Surrender;
		this._actions.Gameplay.Surrender.performed += this.OnPerformed_Surrender;
		this._actions.Gameplay.Jump.started += this.OnStarted_Jump;
		this._actions.Gameplay.Jump.canceled += this.OnCanceled_Jump;
		this._actions.Gameplay.SwitchWeapons.started += this.OnStarted_SwitchWeapon;
		this._actions.Gameplay.SwitchWeapons.canceled += this.OnCanceled_SwitchWeapon;
		this._actions.Gameplay.ToggleFlashlight.started += this.OnStarted_ToggleFlashlight;
		this._actions.Gameplay.ToggleFlashlight.canceled += this.OnCanceled_ToggleFlashlight;
		this._actions.Gameplay.ToggleZoom.performed += this.OnStarted_ToggleZoom;
		this._actions.Gameplay.SkipWaveWait.performed += this.OnPerformed_SkipWaveWait;
		this._actions.Gameplay.SelectWeaponType1.performed += this.OnPerformed_SelectWeaponType1;
		this._actions.Gameplay.SelectWeaponType2.performed += this.OnPerformed_SelectWeaponType2;
		this._actions.Gameplay.SelectWeaponType3.performed += this.OnPerformed_SelectWeaponType3;
		this._actions.Gameplay.SelectWeaponType4.performed += this.OnPerformed_SelectWeaponType4;
		this._actions.Gameplay.SelectWeaponType5.performed += this.OnPerformed_SelectWeaponType5;
		this._actions.Gameplay.SelectWeaponType6.performed += this.OnPerformed_SelectWeaponType6;
		this._actions.Gameplay.SelectWeaponType7.performed += this.OnPerformed_SelectWeaponType7;
		this._actions.Gameplay.SelectWeaponType8.performed += this.OnPerformed_SelectWeaponType8;
		this._actions.Gameplay.SelectWeaponType9.performed += this.OnPerformed_SelectWeaponType9;
		this._actions.Gameplay.IncrementWeaponType.performed += this.OnPerformed_IncrementWeaponType;
		this._actions.Gameplay.DecrementWeaponType.performed += this.OnPerformed_DecrementWeaponType;
		this._actions.Gameplay.IncrementWeaponSlotIndex.performed += this.OnPerformed_IncrementWeaponSlotIndex;
		this._actions.Gameplay.DecrementWeaponSlotIndex.performed += this.OnPerformed_DecrementWeaponSlotIndex;
		this._actions.Gameplay.IncrementWeapon.performed += this.OnPerformed_IncrementWeapon;
		this._actions.Gameplay.DecrementWeapon.performed += this.OnPerformed_DecrementWeapon;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000AA3C File Offset: 0x00008C3C
	private void OnDisable()
	{
		InputSystem.onBeforeUpdate -= this.ClearInputs;
		this._actions.Gameplay.Disable();
		this._actions.Gameplay.Movement.performed -= this.OnPerformed_Movement;
		this._actions.Gameplay.Movement.canceled -= this.OnCanceled_Movement;
		this._actions.Gameplay.Fire.performed -= this.OnPerformed_Fire;
		this._actions.Gameplay.Fire.canceled -= this.OnCanceled_Fire;
		this._actions.Gameplay.Reload.started -= this.OnStarted_Reload;
		this._actions.Gameplay.Reload.canceled -= this.OnCanceled_Reload;
		this._actions.Gameplay.Sprint.performed -= this.OnPerformed_Sprint;
		this._actions.Gameplay.Sprint.canceled -= this.OnCanceled_Sprint;
		this._actions.Gameplay.Interact.started -= this.OnStarted_Interact;
		this._actions.Gameplay.Interact.canceled -= this.OnCanceled_Interact;
		this._actions.Gameplay.Surrender.started -= this.OnStarted_Surrender;
		this._actions.Gameplay.Surrender.canceled -= this.OnCanceled_Surrender;
		this._actions.Gameplay.Surrender.performed -= this.OnPerformed_Surrender;
		this._actions.Gameplay.Jump.started -= this.OnStarted_Jump;
		this._actions.Gameplay.Jump.canceled -= this.OnCanceled_Jump;
		this._actions.Gameplay.SwitchWeapons.started -= this.OnStarted_SwitchWeapon;
		this._actions.Gameplay.SwitchWeapons.canceled -= this.OnCanceled_SwitchWeapon;
		this._actions.Gameplay.ToggleFlashlight.started -= this.OnStarted_ToggleFlashlight;
		this._actions.Gameplay.ToggleFlashlight.canceled -= this.OnCanceled_ToggleFlashlight;
		this._actions.Gameplay.ToggleZoom.performed -= this.OnStarted_ToggleZoom;
		this._actions.Gameplay.SkipWaveWait.performed -= this.OnPerformed_SkipWaveWait;
		this._actions.Gameplay.SelectWeaponType1.performed -= this.OnPerformed_SelectWeaponType1;
		this._actions.Gameplay.SelectWeaponType2.performed -= this.OnPerformed_SelectWeaponType2;
		this._actions.Gameplay.SelectWeaponType3.performed -= this.OnPerformed_SelectWeaponType3;
		this._actions.Gameplay.SelectWeaponType4.performed -= this.OnPerformed_SelectWeaponType4;
		this._actions.Gameplay.SelectWeaponType5.performed -= this.OnPerformed_SelectWeaponType5;
		this._actions.Gameplay.SelectWeaponType6.performed -= this.OnPerformed_SelectWeaponType6;
		this._actions.Gameplay.SelectWeaponType7.performed -= this.OnPerformed_SelectWeaponType7;
		this._actions.Gameplay.SelectWeaponType8.performed -= this.OnPerformed_SelectWeaponType8;
		this._actions.Gameplay.SelectWeaponType9.performed -= this.OnPerformed_SelectWeaponType9;
		this._actions.Gameplay.IncrementWeaponType.performed -= this.OnPerformed_IncrementWeaponType;
		this._actions.Gameplay.DecrementWeaponType.performed -= this.OnPerformed_DecrementWeaponType;
		this._actions.Gameplay.IncrementWeaponSlotIndex.performed -= this.OnPerformed_IncrementWeaponSlotIndex;
		this._actions.Gameplay.DecrementWeaponSlotIndex.performed -= this.OnPerformed_DecrementWeaponSlotIndex;
		this._actions.Gameplay.IncrementWeapon.performed -= this.OnPerformed_IncrementWeapon;
		this._actions.Gameplay.DecrementWeapon.performed -= this.OnPerformed_DecrementWeapon;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000AF80 File Offset: 0x00009180
	private void OnPerformed_Movement(InputAction.CallbackContext ctx)
	{
		this._current.movement = ctx.ReadValue<Vector2>();
		this._current.escapeLeft = this._current.movement.x < -0.5f;
		this._current.escapeRight = this._current.movement.x > 0.5f;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000AFE3 File Offset: 0x000091E3
	private void OnCanceled_Movement(InputAction.CallbackContext ctx)
	{
		this._current.movement = Vector2.zero;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000AFF5 File Offset: 0x000091F5
	private void OnPerformed_Fire(InputAction.CallbackContext ctx)
	{
		this._current.fire = true;
		this._current.fireHold = true;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000B00F File Offset: 0x0000920F
	private void OnCanceled_Fire(InputAction.CallbackContext ctx)
	{
		this._current.fire = false;
		this._current.fireHold = false;
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000B029 File Offset: 0x00009229
	private void OnStarted_Reload(InputAction.CallbackContext ctx)
	{
		this._current.reload = true;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000B037 File Offset: 0x00009237
	private void OnCanceled_Reload(InputAction.CallbackContext ctx)
	{
		this._current.reload = false;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000B045 File Offset: 0x00009245
	private void OnPerformed_Sprint(InputAction.CallbackContext ctx)
	{
		this._current.sprinting = true;
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000B053 File Offset: 0x00009253
	private void OnCanceled_Sprint(InputAction.CallbackContext ctx)
	{
		this._current.sprinting = false;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000B061 File Offset: 0x00009261
	private void OnStarted_Interact(InputAction.CallbackContext ctx)
	{
		this._current.interactHold = true;
		this._current.interact = true;
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000B07B File Offset: 0x0000927B
	private void OnCanceled_Interact(InputAction.CallbackContext ctx)
	{
		this._current.interactHold = false;
		this._current.interact = false;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000B095 File Offset: 0x00009295
	private void OnStarted_Surrender(InputAction.CallbackContext ctx)
	{
		this._current.surrendering = true;
		this._current.surrendered = false;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0000B0AF File Offset: 0x000092AF
	private void OnCanceled_Surrender(InputAction.CallbackContext ctx)
	{
		this._current.surrendering = false;
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000B0BD File Offset: 0x000092BD
	private void OnPerformed_Surrender(InputAction.CallbackContext ctx)
	{
		this._current.surrendering = false;
		this._current.surrendered = true;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000B0D7 File Offset: 0x000092D7
	private void OnStarted_Jump(InputAction.CallbackContext ctx)
	{
		this._current.jump = true;
		this._current.jumpReleased = false;
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000B0F1 File Offset: 0x000092F1
	private void OnCanceled_Jump(InputAction.CallbackContext ctx)
	{
		this._current.jump = false;
		this._current.jumpReleased = true;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000B10B File Offset: 0x0000930B
	private void OnPerformed_SkipWaveWait(InputAction.CallbackContext ctx)
	{
		this._current.skipWaveWait = true;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000B119 File Offset: 0x00009319
	private void OnStarted_SwitchWeapon(InputAction.CallbackContext ctx)
	{
		this._current.switchWeapon = true;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000B127 File Offset: 0x00009327
	private void OnCanceled_SwitchWeapon(InputAction.CallbackContext ctx)
	{
		this._current.switchWeapon = false;
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000B135 File Offset: 0x00009335
	private void OnStarted_ToggleFlashlight(InputAction.CallbackContext ctx)
	{
		this._current.toggleFlashlight = true;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000B143 File Offset: 0x00009343
	private void OnCanceled_ToggleFlashlight(InputAction.CallbackContext ctx)
	{
		this._current.toggleFlashlight = false;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000B151 File Offset: 0x00009351
	private void OnStarted_ToggleZoom(InputAction.CallbackContext ctx)
	{
		this._current.toggleZoom = true;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000B15F File Offset: 0x0000935F
	private void OnPerformed_SelectWeaponType1(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType1 = true;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000B16D File Offset: 0x0000936D
	private void OnPerformed_SelectWeaponType2(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType2 = true;
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000B17B File Offset: 0x0000937B
	private void OnPerformed_SelectWeaponType3(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType3 = true;
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000B189 File Offset: 0x00009389
	private void OnPerformed_SelectWeaponType4(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType4 = true;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000B197 File Offset: 0x00009397
	private void OnPerformed_SelectWeaponType5(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType5 = true;
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000B1A5 File Offset: 0x000093A5
	private void OnPerformed_SelectWeaponType6(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType6 = true;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000B1B3 File Offset: 0x000093B3
	private void OnPerformed_SelectWeaponType7(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType7 = true;
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000B1C1 File Offset: 0x000093C1
	private void OnPerformed_SelectWeaponType8(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType8 = true;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000B1CF File Offset: 0x000093CF
	private void OnPerformed_SelectWeaponType9(InputAction.CallbackContext context)
	{
		this._current.selectWeaponType9 = true;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000B1DD File Offset: 0x000093DD
	private void OnPerformed_IncrementWeaponType(InputAction.CallbackContext context)
	{
		this._current.incrementWeaponType = true;
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000B1EB File Offset: 0x000093EB
	private void OnPerformed_DecrementWeaponType(InputAction.CallbackContext context)
	{
		this._current.decrementWeaponType = true;
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000B1F9 File Offset: 0x000093F9
	private void OnPerformed_IncrementWeaponSlotIndex(InputAction.CallbackContext context)
	{
		this._current.incrementWeaponSlot = true;
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000B207 File Offset: 0x00009407
	private void OnPerformed_DecrementWeaponSlotIndex(InputAction.CallbackContext context)
	{
		this._current.decrementWeaponSlot = true;
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000B215 File Offset: 0x00009415
	private void OnPerformed_IncrementWeapon(InputAction.CallbackContext context)
	{
		this._current.incrementWeapon = true;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000B223 File Offset: 0x00009423
	private void OnPerformed_DecrementWeapon(InputAction.CallbackContext context)
	{
		this._current.decrementWeapon = true;
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000B234 File Offset: 0x00009434
	private void Update()
	{
		if (this._currentGameState.value != GameState.Running)
		{
			this._current.Copy(this.emptyInput);
			this._isGamepadAiming.value = false;
			return;
		}
		this.HandleAiming();
		Debug.DrawLine(base.transform.position, this._current.aimPosition, Color.red);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000B298 File Offset: 0x00009498
	private void HandleAiming()
	{
		if (this._isGamepadMode.value)
		{
			if (Mathf.Abs(this._actions.Gameplay.Movement.ReadValue<Vector2>().x) > 0.01f)
			{
				this._lastReceivedAimDirection = ((this._current.movement.x > 0f) ? Vector2.right : Vector2.left);
			}
			Vector2 vector = this._actions.Gameplay.AimDirection.ReadValue<Vector2>();
			if (vector.magnitude > 0.1f)
			{
				Vector2 vector2 = vector;
				float? num = new float?(0f);
				this._lastReceivedAimDirection = vector2.Copy(null, num);
				this._isGamepadAiming.value = true;
			}
			else
			{
				vector = this._lastReceivedAimDirection;
				this._isGamepadAiming.value = false;
			}
			this._current.aimPosition = base.transform.position.AsVector2() + vector * 3f;
			return;
		}
		Vector2 vector3 = this._actions.Gameplay.AimPosition.ReadValue<Vector2>();
		Vector3 vector4 = Camera.main.ScreenToWorldPoint(vector3);
		this._current.aimPosition = vector4;
		this._isGamepadAiming.value = false;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000B3E8 File Offset: 0x000095E8
	private void ClearInputs()
	{
		this._current.jump = false;
		this._current.reload = false;
		this._current.fire = false;
		this._current.interact = false;
		this._current.aimPosition = Vector3.zero;
		this._current.switchWeapon = false;
		this._current.toggleFlashlight = false;
		this._current.toggleZoom = false;
		this._current.selectWeaponType1 = false;
		this._current.selectWeaponType2 = false;
		this._current.selectWeaponType3 = false;
		this._current.selectWeaponType4 = false;
		this._current.selectWeaponType5 = false;
		this._current.selectWeaponType6 = false;
		this._current.selectWeaponType7 = false;
		this._current.selectWeaponType8 = false;
		this._current.selectWeaponType9 = false;
		this._current.incrementWeaponType = false;
		this._current.decrementWeaponType = false;
		this._current.incrementWeaponSlot = false;
		this._current.decrementWeaponSlot = false;
		this._current.incrementWeapon = false;
		this._current.decrementWeapon = false;
	}

	// Token: 0x040001EA RID: 490
	[SerializeField]
	private EnumSO<GameState> _currentGameState;

	// Token: 0x040001EB RID: 491
	[SerializeField]
	private InputSO _current;

	// Token: 0x040001EC RID: 492
	[SerializeField]
	private bool _debugMessages;

	// Token: 0x040001ED RID: 493
	private InputSO emptyInput;

	// Token: 0x040001EE RID: 494
	private PlayerInputActions _actions;

	// Token: 0x040001EF RID: 495
	[SerializeField]
	private BoolSO _isGamepadMode;

	// Token: 0x040001F0 RID: 496
	[SerializeField]
	private BoolSO _isGamepadAiming;

	// Token: 0x040001F1 RID: 497
	private Vector2 _lastReceivedAimDirection = Vector2.right;
}
