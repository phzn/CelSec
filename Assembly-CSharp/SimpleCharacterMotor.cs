using System;
using UnityEngine;

// Token: 0x02000183 RID: 387
[RequireComponent(typeof(CharacterController))]
public class SimpleCharacterMotor : MonoBehaviour
{
	// Token: 0x06000A07 RID: 2567 RVA: 0x00029E34 File Offset: 0x00028034
	private void Awake()
	{
		this.controller = base.GetComponent<CharacterController>();
		Cursor.lockState = this.cursorLockMode;
		Cursor.visible = this.cursorVisible;
		this.targetRotation = (this.targetPivotRotation = Quaternion.identity);
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x00029E77 File Offset: 0x00028077
	private void Update()
	{
		this.UpdateTranslation();
		this.UpdateLookRotation();
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x00029E88 File Offset: 0x00028088
	private void UpdateLookRotation()
	{
		float num = Input.GetAxis("Mouse Y");
		float axis = Input.GetAxis("Mouse X");
		num *= (float)(this.invertY ? (-1) : 1);
		this.targetRotation = base.transform.localRotation * Quaternion.AngleAxis(axis * this.lookSpeed * Time.deltaTime, Vector3.up);
		this.targetPivotRotation = this.cameraPivot.localRotation * Quaternion.AngleAxis(num * this.lookSpeed * Time.deltaTime, Vector3.right);
		base.transform.localRotation = this.targetRotation;
		this.cameraPivot.localRotation = this.targetPivotRotation;
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x00029F3C File Offset: 0x0002813C
	private void UpdateTranslation()
	{
		if (this.controller.isGrounded)
		{
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			bool key = Input.GetKey(KeyCode.LeftShift);
			Vector3 vector = new Vector3(axis, 0f, axis2);
			this.speed = (key ? this.runSpeed : this.walkSpeed);
			this.movement = base.transform.TransformDirection(vector * this.speed);
		}
		else
		{
			this.movement.y = this.movement.y - this.gravity * Time.deltaTime;
		}
		this.finalMovement = Vector3.Lerp(this.finalMovement, this.movement, Time.deltaTime * this.movementAcceleration);
		this.controller.Move(this.finalMovement * Time.deltaTime);
	}

	// Token: 0x040008A2 RID: 2210
	public CursorLockMode cursorLockMode = CursorLockMode.Locked;

	// Token: 0x040008A3 RID: 2211
	public bool cursorVisible;

	// Token: 0x040008A4 RID: 2212
	[Header("Movement")]
	public float walkSpeed = 2f;

	// Token: 0x040008A5 RID: 2213
	public float runSpeed = 4f;

	// Token: 0x040008A6 RID: 2214
	public float gravity = 9.8f;

	// Token: 0x040008A7 RID: 2215
	[Space]
	[Header("Look")]
	public Transform cameraPivot;

	// Token: 0x040008A8 RID: 2216
	public float lookSpeed = 45f;

	// Token: 0x040008A9 RID: 2217
	public bool invertY = true;

	// Token: 0x040008AA RID: 2218
	[Space]
	[Header("Smoothing")]
	public float movementAcceleration = 1f;

	// Token: 0x040008AB RID: 2219
	private CharacterController controller;

	// Token: 0x040008AC RID: 2220
	private Vector3 movement;

	// Token: 0x040008AD RID: 2221
	private Vector3 finalMovement;

	// Token: 0x040008AE RID: 2222
	private float speed;

	// Token: 0x040008AF RID: 2223
	private Quaternion targetRotation;

	// Token: 0x040008B0 RID: 2224
	private Quaternion targetPivotRotation;
}
