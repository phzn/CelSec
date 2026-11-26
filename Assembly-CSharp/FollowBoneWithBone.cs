using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using QuickLog;
using Spine;
using Spine.Unity;
using UnityEngine;

// Token: 0x02000076 RID: 118
public class FollowBoneWithBone : MonoBehaviour, ILoggable
{
	// Token: 0x17000094 RID: 148
	// (get) Token: 0x0600039A RID: 922 RVA: 0x00011CEA File Offset: 0x0000FEEA
	// (set) Token: 0x0600039B RID: 923 RVA: 0x00011CF2 File Offset: 0x0000FEF2
	public bool debugMessages { get; private set; }

	// Token: 0x0600039C RID: 924 RVA: 0x00011CFB File Offset: 0x0000FEFB
	private void OnDisable()
	{
		this.ClearTarget();
	}

	// Token: 0x0600039D RID: 925 RVA: 0x00011D04 File Offset: 0x0000FF04
	public void SetTarget(Entity target)
	{
		SkeletonMecanim skeletonMecanim;
		if (target.TryGet<SkeletonMecanim>(out skeletonMecanim))
		{
			this.SetTarget(skeletonMecanim);
			return;
		}
		this.Log(string.Format("{0} does not have a skeleton", target), "SetTarget");
	}

	// Token: 0x0600039E RID: 926 RVA: 0x00011D39 File Offset: 0x0000FF39
	public void SetTarget(SkeletonMecanim targetSkeleton)
	{
		this.Log(string.Format("Setting target to {0}", targetSkeleton.Entity()), "SetTarget");
		this._skeletonTarget = targetSkeleton;
		targetSkeleton.UpdateLocal += this.UpdateLocal;
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00011D70 File Offset: 0x0000FF70
	public void ClearTarget()
	{
		if (this._skeletonTarget == null)
		{
			return;
		}
		this.Log("Clearing target", "ClearTarget");
		this._skeletonTarget.Entity().OnDestroyed -= this.ClearTarget;
		this._skeletonTarget.UpdateLocal -= this.UpdateLocal;
		this._skeletonTarget = null;
		this._connections.Clear();
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00011DE4 File Offset: 0x0000FFE4
	public void AddConnection(FollowBoneWithBone.BoneIKConnection connection)
	{
		this.Log("Adding connection " + connection.boneSourceName + " -> " + connection.boneTargetName, "AddConnection");
		this._connections.Add(connection);
		if (this._skeletonTarget == null)
		{
			Debug.LogError("Cannot add connection due to no target set", base.gameObject);
			return;
		}
		Bone bone = this._skeletonSource.skeleton.FindBone(connection.boneSourceName);
		Bone boneTarget = this._skeletonTarget.skeleton.FindBone(connection.boneTargetName);
		if (bone == null)
		{
			string[] array = new string[5];
			array[0] = "Bone source '";
			int num = 1;
			FollowBoneWithBone.BoneIKConnection connection2 = connection;
			array[num] = ((connection2 != null) ? connection2.boneSourceName : null);
			array[2] = "' not found in skeleton '";
			int num2 = 3;
			SkeletonMecanim skeletonSource = this._skeletonSource;
			array[num2] = ((skeletonSource != null) ? skeletonSource.name : null);
			array[4] = "' when trying to add connection";
			throw new NullReferenceException(string.Concat(array));
		}
		if (boneTarget == null)
		{
			string[] array2 = new string[5];
			array2[0] = "Bone target '";
			int num3 = 1;
			FollowBoneWithBone.BoneIKConnection connection3 = connection;
			array2[num3] = ((connection3 != null) ? connection3.boneTargetName : null);
			array2[2] = "' not found in skeleton '";
			int num4 = 3;
			SkeletonMecanim skeletonTarget = this._skeletonTarget;
			array2[num4] = ((skeletonTarget != null) ? skeletonTarget.name : null);
			array2[4] = "' when trying to add connection";
			throw new NullReferenceException(string.Concat(array2));
		}
		if (this._blendTime > 0f)
		{
			if (!this._connectionsByLerpPosition.ContainsKey(connection))
			{
				this._connectionsByLerpPosition.Add(connection, bone.GetSkeletonSpacePosition());
			}
			else
			{
				this._connectionsByLerpPosition[connection] = bone.GetSkeletonSpacePosition();
			}
			Vector2 originalPosition = this._connectionsByLerpPosition[connection];
			DOTween.To(() => 0f, delegate(float x)
			{
				this._connectionsByLerpPosition[connection] = Vector2.Lerp(originalPosition, this._skeletonSource.transform.InverseTransformPoint(boneTarget.GetWorldPosition(this._skeletonTarget.transform)), x);
			}, 1f, this._blendTime).SetEase(this._ease).OnComplete(delegate
			{
				this._connectionsByLerpPosition.Remove(connection);
			});
		}
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x0001203B File Offset: 0x0001023B
	public void ClearConnections()
	{
		this.Log("Clearing connections", "ClearConnections");
		this._connections.Clear();
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00012058 File Offset: 0x00010258
	private void UpdateLocal(ISkeletonAnimation animated)
	{
		foreach (FollowBoneWithBone.BoneIKConnection boneIKConnection in this._connections)
		{
			Bone bone = this._skeletonSource.skeleton.FindBone(boneIKConnection.boneSourceName);
			if (bone == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Bone source '",
					boneIKConnection.boneSourceName,
					"' not found in skeleton '",
					this._skeletonSource.name,
					"'"
				}));
			}
			Bone bone2 = bone;
			Bone bone3 = this._skeletonTarget.skeleton.FindBone(boneIKConnection.boneTargetName);
			if (bone3 == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Bone target '",
					boneIKConnection.boneTargetName,
					"' not found in skeleton '",
					this._skeletonTarget.name,
					"'"
				}));
			}
			Bone bone4 = bone3;
			Vector2 vector;
			Vector2 vector2;
			if (this._connectionsByLerpPosition.TryGetValue(boneIKConnection, out vector))
			{
				vector2 = vector;
			}
			else
			{
				vector2 = this._skeletonSource.transform.InverseTransformPoint(bone4.GetWorldPosition(this._skeletonTarget.transform));
			}
			bone2.SetPositionSkeletonSpace(vector2);
			if (boneIKConnection.copyRotation)
			{
				bone2.CopyWorldRotation(bone4);
			}
		}
	}

	// Token: 0x0400032A RID: 810
	[SerializeField]
	private SkeletonMecanim _skeletonSource;

	// Token: 0x0400032B RID: 811
	[SerializeField]
	private float _blendTime = 0.1f;

	// Token: 0x0400032C RID: 812
	[SerializeField]
	private Ease _ease = Ease.InOutQuad;

	// Token: 0x0400032D RID: 813
	private List<FollowBoneWithBone.BoneIKConnection> _connections = new List<FollowBoneWithBone.BoneIKConnection>();

	// Token: 0x0400032F RID: 815
	private SkeletonMecanim _skeletonTarget;

	// Token: 0x04000330 RID: 816
	private Dictionary<FollowBoneWithBone.BoneIKConnection, Vector2> _connectionsByLerpPosition = new Dictionary<FollowBoneWithBone.BoneIKConnection, Vector2>();

	// Token: 0x020001F3 RID: 499
	[Serializable]
	public class BoneIKConnection
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0002EDA6 File Offset: 0x0002CFA6
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x0002EDAE File Offset: 0x0002CFAE
		public string boneSourceName { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x0002EDB7 File Offset: 0x0002CFB7
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x0002EDBF File Offset: 0x0002CFBF
		public string boneTargetName { get; private set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x0002EDC8 File Offset: 0x0002CFC8
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x0002EDD0 File Offset: 0x0002CFD0
		public bool copyRotation { get; private set; }
	}
}
