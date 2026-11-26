using System;
using System.Collections.Generic;
using System.Linq;
using Spine.Unity;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000029 RID: 41
public class CharacterPuppetAimBoneComponent : MonoBehaviour
{
	// Token: 0x17000017 RID: 23
	// (get) Token: 0x060000ED RID: 237 RVA: 0x000062C4 File Offset: 0x000044C4
	public GunView gunView
	{
		get
		{
			return this._gunView;
		}
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000062CC File Offset: 0x000044CC
	private void Update()
	{
		bool flag = this._gunViewHiders.Any<BoolRef>((BoolRef x) => x.value);
		if (this._gunView != null)
		{
			this._gunView.gameObject.SetActive(!flag);
		}
		bool flag2 = this._blockers.Any<BoolRef>((BoolRef x) => x.value) || this._gunView == null;
		if (flag2 != this._wasBlockedLastFrame)
		{
			if (flag2)
			{
				this._skeletonUtilityBoneLeft.Reset();
			}
			this._skeletonUtilityBoneLeft.enabled = !flag2;
			if (flag2)
			{
				this._skeletonUtilityBoneRight.Reset();
			}
			this._skeletonUtilityBoneRight.enabled = !flag2;
			this._spineAimTargetGO.SetActive(!flag2);
			this._wasBlockedLastFrame = flag2;
		}
	}

	// Token: 0x060000EF RID: 239 RVA: 0x000063BC File Offset: 0x000045BC
	private void LateUpdate()
	{
		bool flag = this._blockers.Any<BoolRef>((BoolRef x) => x.value);
		if (this._gunView == null || flag)
		{
			return;
		}
		Vector3 vector = this._rotationPivot.transform.position + this._rotationPivot.DirTo3D(this._input.aimPosition) * Mathf.Max(this._aimTargetMinDistance, Vector3.Distance(this._input.aimPosition, this._rotationPivot.transform.position));
		this._aimTargetGO.transform.position = Vector3.SmoothDamp(this._aimTargetGO.transform.position, vector, ref this._aimTargetVelocity, this._aimTargetSmoothingTime);
		bool flag2 = this._isFacingForwards.value && this.DirTo(this._aimTargetGO.transform.position).x < 0f;
		if ((!this._isFacingForwards.value && this.DirTo(this._aimTargetGO.transform.position).x > 0f) || flag2)
		{
			this._aimTargetGO.transform.position = this._aimTargetGO.transform.position.Copy(new float?(base.transform.position.x), null, null);
		}
		if (Vector3.Distance(this._aimTargetGO.transform.position, this._rotationPivot.transform.position) < this._aimTargetMinDistance)
		{
			this._aimTargetGO.transform.position = this._rotationPivot.transform.position + this._rotationPivot.DirTo3D(this._aimTargetGO.transform.position) * this._aimTargetMinDistance;
		}
		this._spineAimTargetGO.transform.position = this._aimTargetGO.transform.position;
		this._skeletonUtilityBoneLeft.transform.position = this._gunView.goHandLeft.transform.position;
		this._skeletonUtilityBoneRight.transform.position = this._gunView.goHandRight.transform.position;
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00006630 File Offset: 0x00004830
	public void SpawnAndEquipGunView(Weapon weapon)
	{
		if (this._gunView != null)
		{
			Object.Destroy(this._gunView.gameObject);
			Object.Destroy(this._sprintGunView);
		}
		if (weapon == null)
		{
			return;
		}
		GunView gunView = weapon.Entity().Get<GunView>();
		GameObject gameObject = Object.Instantiate<GameObject>(gunView.gameObject, this._aimPivotGO.transform);
		GunView component = gameObject.GetComponent<GunView>();
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.SetActive(true);
		gameObject.name = "View_" + weapon.name;
		this._gunView = component;
		GameObject gameObject2 = Object.Instantiate<GameObject>(gunView.gameObject, this._sprintGunHolderTransform.transform);
		GunView component2 = gameObject2.GetComponent<GunView>();
		gameObject2.transform.localPosition = -component2.goHandRight.transform.localPosition;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.SetActive(true);
		gameObject2.name = "SprintView_" + weapon.name;
		this._sprintGunView = gameObject2;
		component2.gamepadAimLineTop.gameObject.SetActive(false);
		component2.gamepadAimLineBottom.gameObject.SetActive(false);
	}

	// Token: 0x04000126 RID: 294
	[SerializeField]
	private InputSO _input;

	// Token: 0x04000127 RID: 295
	[SerializeField]
	private GameObject _spineAimTargetGO;

	// Token: 0x04000128 RID: 296
	[SerializeField]
	private GameObject _aimTargetGO;

	// Token: 0x04000129 RID: 297
	[SerializeField]
	private SkeletonUtilityBone _skeletonUtilityBoneLeft;

	// Token: 0x0400012A RID: 298
	[SerializeField]
	private SkeletonUtilityBone _skeletonUtilityBoneRight;

	// Token: 0x0400012B RID: 299
	[SerializeField]
	private GameObject _aimPivotGO;

	// Token: 0x0400012C RID: 300
	[SerializeField]
	private BoolGO _isFacingForwards;

	// Token: 0x0400012D RID: 301
	[SerializeField]
	private GameObject _rotationPivot;

	// Token: 0x0400012E RID: 302
	[SerializeField]
	private float _aimTargetSmoothingTime = 0.1f;

	// Token: 0x0400012F RID: 303
	[SerializeField]
	private GameObject _sprintGunHolderTransform;

	// Token: 0x04000130 RID: 304
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000131 RID: 305
	[SerializeField]
	private List<BoolRef> _gunViewHiders;

	// Token: 0x04000132 RID: 306
	private GunView _gunView;

	// Token: 0x04000133 RID: 307
	private GameObject _sprintGunView;

	// Token: 0x04000134 RID: 308
	private bool _wasBlockedLastFrame;

	// Token: 0x04000135 RID: 309
	private Vector3 _aimTargetVelocity = Vector3.zero;

	// Token: 0x04000136 RID: 310
	[SerializeField]
	private float _aimTargetMinDistance = 1f;
}
