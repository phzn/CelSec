using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WorkflowSO;

// Token: 0x0200009D RID: 157
public class InputManager : MonoBehaviour
{
	// Token: 0x060004A2 RID: 1186 RVA: 0x00016047 File Offset: 0x00014247
	private void OnEnable()
	{
		InputSystem.onActionChange += this.OnActionChange;
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x0001605A File Offset: 0x0001425A
	private void OnDisable()
	{
		InputSystem.onActionChange -= this.OnActionChange;
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x00016070 File Offset: 0x00014270
	private void OnActionChange(object obj, InputActionChange change)
	{
		if (change == InputActionChange.ActionPerformed)
		{
			InputAction inputAction = obj as InputAction;
			if (inputAction != null)
			{
				this.DetermineInputType(inputAction.activeControl);
			}
		}
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x00016098 File Offset: 0x00014298
	private void DetermineInputType(InputControl control)
	{
		if (control == null)
		{
			return;
		}
		if (control.device is Keyboard || control.device is Mouse)
		{
			this._isGamepadMode.value = false;
			return;
		}
		if (control.device is Gamepad && this.HasSignificantInput(control))
		{
			this._isGamepadMode.value = true;
		}
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x000160F4 File Offset: 0x000142F4
	private bool HasSignificantInput(InputControl control)
	{
		InputControl<float> inputControl = control as InputControl<float>;
		float num;
		if (inputControl != null)
		{
			num = Mathf.Abs(inputControl.ReadValue());
		}
		else
		{
			InputControl<Vector2> inputControl2 = control as InputControl<Vector2>;
			if (inputControl2 == null)
			{
				return true;
			}
			num = inputControl2.ReadValue().magnitude;
		}
		return num > this._gamepadSwitchThreshold;
	}

	// Token: 0x040003E4 RID: 996
	[SerializeField]
	private BoolSO _isGamepadMode;

	// Token: 0x040003E5 RID: 997
	[SerializeField]
	private float _gamepadSwitchThreshold = 0.5f;
}
