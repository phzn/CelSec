using System;
using System.Collections.Generic;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000078 RID: 120
public class GalleryAnimationManager : SerializedMonoBehaviour, ILoggable
{
	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060003A6 RID: 934 RVA: 0x000122E6 File Offset: 0x000104E6
	// (set) Token: 0x060003A7 RID: 935 RVA: 0x000122EE File Offset: 0x000104EE
	public bool debugMessages { get; private set; }

	// Token: 0x060003A8 RID: 936 RVA: 0x000122F7 File Offset: 0x000104F7
	private void OnEnable()
	{
		this._autoSequenceActive = false;
		this._autoLoopPending = false;
		this._selectedGalleryEntityTag.OnChange_Register(new Action<StringSO>(this.SetSelectedGalleryEntitySexPuppet), false);
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x0001231F File Offset: 0x0001051F
	private void OnDisable()
	{
		this._selectedGalleryEntityTag.OnChange_Unregister(new Action<StringSO>(this.SetSelectedGalleryEntitySexPuppet));
	}

	// Token: 0x060003AA RID: 938 RVA: 0x00012338 File Offset: 0x00010538
	private void SetSelectedGalleryEntitySexPuppet(StringSO newSelectedGalleryEntityTag)
	{
		this.Log((newSelectedGalleryEntityTag != null) ? newSelectedGalleryEntityTag.name : null, "SetSelectedGalleryEntitySexPuppet");
		this._autoSequenceActive = false;
		this._autoLoopPending = false;
		if (this._selectedGalleryEntitySexPuppet.value != null)
		{
			this._selectedGalleryEntitySexPuppet.value.SetActive(false);
		}
		GameObject gameObject;
		if (newSelectedGalleryEntityTag != null && this._sexPuppetsByEntityTag.TryGetValue(newSelectedGalleryEntityTag, out gameObject))
		{
			gameObject.SetActive(true);
			this._selectedGalleryEntitySexPuppet.value = gameObject;
			return;
		}
		this._selectedGalleryEntitySexPuppet.value = null;
		this._playerAnimator.PlayValidated("StruggleSexStop", 4, 0f);
		this._playerAnimator.SetLayerWeight(1, 1f);
		this._playerAnimator.SetLayerWeight(3, 1f);
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00012400 File Offset: 0x00010600
	public void TryPlayStage(float stage)
	{
		this.Log(stage.ToString(), "TryPlayStage");
		bool flag = stage <= -1f;
		bool flag2 = stage == 0f;
		this._autoSequenceActive = flag;
		this._autoLoopPending = false;
		if (flag)
		{
			this.PlayAnimation(this._selectedGalleryEntityTag.value, "Struggle", false);
			return;
		}
		if (flag2)
		{
			this.PlayAnimation(this._selectedGalleryEntityTag.value, "Struggle", true);
			return;
		}
		this.PlayAnimation(this._selectedGalleryEntityTag.value, "Stage" + stage.ToString(), true);
	}

	// Token: 0x060003AC RID: 940 RVA: 0x0001249B File Offset: 0x0001069B
	public void TryPlayCreampie()
	{
		this.Log("", "TryPlayCreampie");
		this._autoSequenceActive = false;
		this._autoLoopPending = false;
		this.PlayAnimation(this._selectedGalleryEntityTag.value, "Creampie", true);
	}

	// Token: 0x060003AD RID: 941 RVA: 0x000124D4 File Offset: 0x000106D4
	public void TryPlayBirth()
	{
		this.Log("", "TryPlayBirth");
		this._autoSequenceActive = false;
		this._autoLoopPending = false;
		string text = "Birth_" + this._selectedGalleryEntityTag.value.value;
		this._playerAnimator.PlayValidated("StruggleSexStop", 4, 0f);
		this._playerAnimator.PlayValidated(text, 7, 0f);
		this._playerAnimator.SetBool("IsBirthing", true);
		GameObject gameObject;
		if (this._sexPuppetsByEntityTag.TryGetValue(this._selectedGalleryEntityTag.value, out gameObject))
		{
			gameObject.SetActive(false);
		}
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00012574 File Offset: 0x00010774
	private void Update()
	{
		if (!this._autoSequenceActive || this._playerAnimator == null || this._selectedGalleryEntityTag.value == null)
		{
			return;
		}
		if (this._autoLoopPending)
		{
			if (Time.time >= this._autoLoopAtTime)
			{
				this._autoLoopPending = false;
				this.TryPlayStage(-1f);
			}
			return;
		}
		string text = this._selectedGalleryEntityTag.value.value + "_Creampie";
		AnimatorStateInfo currentAnimatorStateInfo = this._playerAnimator.GetCurrentAnimatorStateInfo(4);
		if (currentAnimatorStateInfo.IsName(text) && !this._playerAnimator.IsInTransition(4) && currentAnimatorStateInfo.normalizedTime >= 1f)
		{
			this.Log(string.Format("auto sequence finished, looping in {0}s", this._autoLoopDelay), "Update");
			this._autoLoopPending = true;
			this._autoLoopAtTime = Time.time + this._autoLoopDelay;
		}
	}

	// Token: 0x060003AF RID: 943 RVA: 0x0001265C File Offset: 0x0001085C
	private void PlayAnimation(StringSO entityTag, string animationName, bool transitionsBlocked)
	{
		this.Log(string.Format("entityTag: {0}, animationName: {1}, transitionsBlocked: {2}", entityTag.value, animationName, transitionsBlocked), "PlayAnimation");
		GameObject gameObject;
		if (this._sexPuppetsByEntityTag.TryGetValue(this._selectedGalleryEntityTag.value, out gameObject))
		{
			gameObject.SetActive(true);
		}
		this.PlayPlayerAnimation(entityTag, animationName, transitionsBlocked);
		this.PlayPuppetAnimation(this._selectedGalleryEntitySexPuppet.value, animationName, transitionsBlocked);
		this._playerAnimator.SetBool("IsBirthing", false);
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x000126DC File Offset: 0x000108DC
	private void PlayPlayerAnimation(StringSO entityTag, string animationName, bool transitionsBlocked)
	{
		string text = entityTag.value + "_" + animationName;
		this.Log("playerAnimationName: " + text, "PlayPlayerAnimation");
		this._playerAnimator.PlayValidated(text, 4, 0f);
		this._playerAnimator.SetLayerWeight(1, 0f);
		this._playerAnimator.SetLayerWeight(3, 0f);
		this._playerAnimator.SetBool("TransitionsBlocked", transitionsBlocked);
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00012758 File Offset: 0x00010958
	private void PlayPuppetAnimation(GameObject sexPuppet, string animationName, bool transitionsBlocked)
	{
		Animator componentInChildren = sexPuppet.GetComponentInChildren<Animator>();
		this.Log("animationName: " + animationName, "PlayPuppetAnimation");
		componentInChildren.PlayValidated(animationName, 0, 0f);
		componentInChildren.Update(0f);
		componentInChildren.SetBool("TransitionsBlocked", transitionsBlocked);
	}

	// Token: 0x04000332 RID: 818
	[SerializeField]
	private Dictionary<StringSO, GameObject> _sexPuppetsByEntityTag = new Dictionary<StringSO, GameObject>();

	// Token: 0x04000333 RID: 819
	[SerializeField]
	private Animator _playerAnimator;

	// Token: 0x04000334 RID: 820
	[SerializeField]
	private ReferenceSO<StringSO> _selectedGalleryEntityTag;

	// Token: 0x04000335 RID: 821
	[SerializeField]
	private ReferenceSO<GameObject> _selectedGalleryEntitySexPuppet;

	// Token: 0x04000336 RID: 822
	[SerializeField]
	private float _autoLoopDelay = 2f;

	// Token: 0x04000338 RID: 824
	private const int PlayerSexLayer = 4;

	// Token: 0x04000339 RID: 825
	private bool _autoSequenceActive;

	// Token: 0x0400033A RID: 826
	private bool _autoLoopPending;

	// Token: 0x0400033B RID: 827
	private float _autoLoopAtTime;
}
