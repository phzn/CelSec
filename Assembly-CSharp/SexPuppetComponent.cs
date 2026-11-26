using System;
using System.Collections.Generic;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000FA RID: 250
public class SexPuppetComponent : SerializedMonoBehaviour, ILoggable
{
	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001EF08 File Offset: 0x0001D108
	// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0001EF10 File Offset: 0x0001D110
	public bool debugMessages { get; private set; }

	// Token: 0x060006F1 RID: 1777 RVA: 0x0001EF19 File Offset: 0x0001D119
	private static float StruggleLoops(string entityId)
	{
		if (!(entityId == "HypnotizedMan") && !(entityId == "RobotQuadriped"))
		{
			return 3f;
		}
		return 1f;
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x0001EF40 File Offset: 0x0001D140
	private static bool AlwaysPlaysFullStruggle(string entityId)
	{
		return entityId == "Barnacle" || entityId == "RobotQuadriped";
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0001EF5C File Offset: 0x0001D15C
	public void PlaySexPuppetAnimation(Entity entity, string animationName)
	{
		this.Log("entity: " + entity.id.value + ", animationName: " + animationName, "PlaySexPuppetAnimation");
		bool flag = this._currentEntity != null;
		this._currentEntity = entity;
		GameObject gameObject;
		if (!this._sexPuppetsByAnimationTag.TryGetValue(entity.id, out gameObject))
		{
			string text = "No sex puppet found for entity: ";
			StringSO id = entity.id;
			Debug.LogError(text + ((id != null) ? id.ToString() : null));
		}
		entity.gameObject.SetActive(false);
		gameObject.SetActive(true);
		Rigidbody2D rigidbody2D;
		if (entity.gameObject.TryGetComponent<Rigidbody2D>(out rigidbody2D) && rigidbody2D.bodyType != RigidbodyType2D.Dynamic)
		{
			this._rigidbody.bodyType = RigidbodyType2D.Static;
		}
		if (flag)
		{
			animationName = "Stage1";
		}
		float num;
		if (animationName != "Struggle")
		{
			num = 0f;
		}
		else if (SexPuppetComponent.AlwaysPlaysFullStruggle(entity.id.value))
		{
			num = 0f;
		}
		else
		{
			num = Mathf.Lerp(SexPuppetComponent.StruggleLoops(entity.id.value) - 0.0001f, 0f, this._playerClothingPercentage.value);
			if (entity.id.value == "HypnotizedMan")
			{
				num = Mathf.Min(num, 0.465f);
			}
		}
		Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
		componentInChildren.PlayValidated(animationName, 0, num);
		componentInChildren.Update(0f);
		this._currentAnimator = componentInChildren;
		AnimatorStateInfo currentAnimatorStateInfo = componentInChildren.GetCurrentAnimatorStateInfo(0);
		this._lastStateHash = currentAnimatorStateInfo.shortNameHash;
		this.ApplyBarHeightForState(entity.id, currentAnimatorStateInfo);
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0001F0E4 File Offset: 0x0001D2E4
	private void Update()
	{
		if (this._currentEntity == null || this._currentAnimator == null)
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = this._currentAnimator.GetCurrentAnimatorStateInfo(0);
		int shortNameHash = currentAnimatorStateInfo.shortNameHash;
		if (shortNameHash == this._lastStateHash)
		{
			return;
		}
		this._lastStateHash = shortNameHash;
		this.ApplyBarHeightForState(this._currentEntity.id, currentAnimatorStateInfo);
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0001F146 File Offset: 0x0001D346
	private void ApplyBarHeightForState(StringSO enemyId, AnimatorStateInfo stateInfo)
	{
		WorldSpaceBarPlacement.ApplyOffset(base.transform.root, this.ResolveBarHeightOffset(enemyId, stateInfo));
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x0001F160 File Offset: 0x0001D360
	private float ResolveBarHeightOffset(StringSO enemyId, AnimatorStateInfo stateInfo)
	{
		float num = 0f;
		int num2 = -1;
		foreach (BarHeightOverride barHeightOverride in this._barHeightOverrides)
		{
			if (barHeightOverride != null && !(barHeightOverride.enemyId != enemyId))
			{
				bool flag = !string.IsNullOrEmpty(barHeightOverride.stage);
				if (!flag || stateInfo.IsName(barHeightOverride.stage))
				{
					int num3 = (flag ? 1 : 0);
					if (num3 > num2)
					{
						num2 = num3;
						num = barHeightOverride.yOffset;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x0001F204 File Offset: 0x0001D404
	public void StopSexPuppetAnimation()
	{
		GameObject gameObject;
		if (!this._sexPuppetsByAnimationTag.TryGetValue(this._currentEntity.id, out gameObject))
		{
			string text = "No sex puppet found for entity: ";
			StringSO id = this._currentEntity.id;
			Debug.LogError(text + ((id != null) ? id.ToString() : null));
		}
		this._currentEntity.gameObject.SetActive(true);
		gameObject.SetActive(false);
		Rigidbody2D rigidbody2D;
		if (this._currentEntity.gameObject.TryGetComponent<Rigidbody2D>(out rigidbody2D) && rigidbody2D.bodyType != RigidbodyType2D.Dynamic)
		{
			this._rigidbody.bodyType = RigidbodyType2D.Dynamic;
		}
		WorldSpaceBarPlacement.ApplyOffset(base.transform.root, 0f);
		this._currentAnimator = null;
		this._lastStateHash = 0;
		this._currentEntity = null;
	}

	// Token: 0x040005EA RID: 1514
	[SerializeField]
	private Dictionary<StringSO, GameObject> _sexPuppetsByAnimationTag = new Dictionary<StringSO, GameObject>();

	// Token: 0x040005EB RID: 1515
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x040005EC RID: 1516
	[SerializeField]
	private FloatSO _playerClothingPercentage;

	// Token: 0x040005ED RID: 1517
	[SerializeField]
	[Tooltip("Optional per-enemy (and per-stage) vertical offset for the struggle/health bars. Applied once when a SexPuppet animation stage starts. No entry = bars stay where authored.")]
	private List<BarHeightOverride> _barHeightOverrides = new List<BarHeightOverride>();

	// Token: 0x040005EF RID: 1519
	private const string HypnotizedManId = "HypnotizedMan";

	// Token: 0x040005F0 RID: 1520
	private const string RobotQuadripedId = "RobotQuadriped";

	// Token: 0x040005F1 RID: 1521
	private const string BarnacleId = "Barnacle";

	// Token: 0x040005F2 RID: 1522
	private const float DefaultStruggleLoops = 3f;

	// Token: 0x040005F3 RID: 1523
	private const float SinglePlayStruggleLoops = 1f;

	// Token: 0x040005F4 RID: 1524
	private const float HypnotizedManMaxStruggleProgress = 0.465f;

	// Token: 0x040005F5 RID: 1525
	private Entity _currentEntity;

	// Token: 0x040005F6 RID: 1526
	private Animator _currentAnimator;

	// Token: 0x040005F7 RID: 1527
	private int _lastStateHash;
}
