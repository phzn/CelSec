using System;
using UnityEngine;

// Token: 0x0200016D RID: 365
public class PhysicsFollow : MonoBehaviour
{
	// Token: 0x060009A3 RID: 2467 RVA: 0x000275B6 File Offset: 0x000257B6
	private void Awake()
	{
		this.parentTransform = base.transform.parent;
		if (this.parentTransform == null)
		{
			Debug.LogError("PhysicsFollow Error: This object has no parent! Script will be disabled.", this);
			base.enabled = false;
			return;
		}
		this.ResetPhysicsState();
	}

	// Token: 0x060009A4 RID: 2468 RVA: 0x000275F0 File Offset: 0x000257F0
	private void OnEnable()
	{
		if (this.parentTransform != null)
		{
			this.ResetPhysicsState();
		}
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x00027608 File Offset: 0x00025808
	private void FixedUpdate()
	{
		this.previousPhysicsPosition = this.physicsPosition;
		this.mass = Mathf.Max(0.01f, this.mass);
		float fixedDeltaTime = Time.fixedDeltaTime;
		Vector3 vector = (this.parentTransform.position - this.lastParentPosition) / fixedDeltaTime;
		this.lastParentPosition = this.parentTransform.position;
		Vector3 position = this.parentTransform.position;
		Vector3 vector2 = this.physicsPosition - position;
		Vector3 vector3 = this.currentVelocity - vector;
		float num = ((vector3.y > 0f) ? this.upwardStiffness : this.downwardStiffness);
		Vector3 vector4 = new Vector3(-vector2.x * this.horizontalStiffness, -vector2.y * num, -vector2.z * this.horizontalStiffness);
		Vector3 vector5 = -vector3 * this.damping;
		Vector3 vector6 = vector4 + vector5;
		if (!this.affectX)
		{
			vector6.x = 0f;
		}
		if (!this.affectY)
		{
			vector6.y = 0f;
		}
		if (!this.affectZ)
		{
			vector6.z = 0f;
		}
		Vector3 vector7 = vector6 / this.mass;
		this.currentVelocity += vector7 * fixedDeltaTime;
		this.physicsPosition += this.currentVelocity * fixedDeltaTime;
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x0002777C File Offset: 0x0002597C
	private void LateUpdate()
	{
		float num = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
		Vector3 vector = Vector3.Lerp(this.previousPhysicsPosition, this.physicsPosition, num);
		base.transform.position = new Vector3(this.affectX ? vector.x : this.parentTransform.position.x, this.affectY ? vector.y : this.parentTransform.position.y, this.affectZ ? vector.z : this.parentTransform.position.z);
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x00027820 File Offset: 0x00025A20
	public void ResetPhysicsState()
	{
		if (this.parentTransform == null)
		{
			return;
		}
		this.physicsPosition = this.parentTransform.position;
		this.previousPhysicsPosition = this.parentTransform.position;
		this.lastParentPosition = this.parentTransform.position;
		this.currentVelocity = Vector3.zero;
		base.transform.position = this.physicsPosition;
	}

	// Token: 0x0400082C RID: 2092
	[Header("Physics Settings")]
	[Tooltip("Stiffness for the X and Z axes.")]
	public float horizontalStiffness = 150f;

	// Token: 0x0400082D RID: 2093
	[Tooltip("Stiffness when the object is moving UP relative to its parent. Lower values feel 'floatier' when going up.")]
	public float upwardStiffness = 100f;

	// Token: 0x0400082E RID: 2094
	[Tooltip("Stiffness when the object is moving DOWN relative to its parent. Higher values make it 'snap back' faster when falling.")]
	public float downwardStiffness = 200f;

	// Token: 0x0400082F RID: 2095
	[Tooltip("The damping factor. This resists motion relative to the parent and prevents oscillation. Higher values stop bouncing faster.")]
	public float damping = 20f;

	// Token: 0x04000830 RID: 2096
	[Tooltip("The simulated mass of the object. Higher mass means it will be harder to start and stop moving, giving it a 'heavier' feel.")]
	public float mass = 2f;

	// Token: 0x04000831 RID: 2097
	[Header("Affected Axes")]
	[Tooltip("Apply the spring effect to the X axis.")]
	public bool affectX;

	// Token: 0x04000832 RID: 2098
	[Tooltip("Apply the spring effect to the Y axis.")]
	public bool affectY = true;

	// Token: 0x04000833 RID: 2099
	[Tooltip("Apply the spring effect to the Z axis.")]
	public bool affectZ;

	// Token: 0x04000834 RID: 2100
	private Transform parentTransform;

	// Token: 0x04000835 RID: 2101
	private Vector3 physicsPosition;

	// Token: 0x04000836 RID: 2102
	private Vector3 previousPhysicsPosition;

	// Token: 0x04000837 RID: 2103
	private Vector3 currentVelocity;

	// Token: 0x04000838 RID: 2104
	private Vector3 lastParentPosition;
}
