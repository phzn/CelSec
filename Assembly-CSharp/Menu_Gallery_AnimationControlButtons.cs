using System;
using System.Collections.Generic;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000B0 RID: 176
public class Menu_Gallery_AnimationControlButtons : MonoBehaviour, ILoggable
{
	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000535 RID: 1333 RVA: 0x000182DA File Offset: 0x000164DA
	// (set) Token: 0x06000536 RID: 1334 RVA: 0x000182E2 File Offset: 0x000164E2
	public bool debugMessages { get; private set; }

	// Token: 0x06000537 RID: 1335 RVA: 0x000182EC File Offset: 0x000164EC
	private void OnEnable()
	{
		this._buttonAuto.OnClick += this.RequestAnimation_Auto;
		foreach (Menu_Gallery_AnimationControlButton menu_Gallery_AnimationControlButton in this._stageButtons)
		{
			menu_Gallery_AnimationControlButton.OnManagedClick += this.RequestAnimation_Stage;
		}
		this._buttonCreampie.OnClick += this.RequestAnimation_Creampie;
		this._buttonBirth.OnClick += this.RequestAnimation_Birth;
		this._selectedGalleryEntitySexPuppet.OnChange_Register(new Action<GameObject>(this.UpdateControlButtons), true);
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x000183A8 File Offset: 0x000165A8
	private void OnDisable()
	{
		this._buttonAuto.OnClick -= this.RequestAnimation_Auto;
		foreach (Menu_Gallery_AnimationControlButton menu_Gallery_AnimationControlButton in this._stageButtons)
		{
			menu_Gallery_AnimationControlButton.OnManagedClick -= this.RequestAnimation_Stage;
		}
		this._buttonCreampie.OnClick -= this.RequestAnimation_Creampie;
		this._buttonBirth.OnClick -= this.RequestAnimation_Birth;
		this._buttonAuto.selectedImage.gameObject.SetActive(false);
		this._stageButtons.ForEach(delegate(Menu_Gallery_AnimationControlButton x)
		{
			x.selectedImage.gameObject.SetActive(false);
		});
		this._buttonCreampie.selectedImage.gameObject.SetActive(false);
		this._buttonBirth.selectedImage.gameObject.SetActive(false);
		this._selectedButton = null;
		this._selectedGalleryEntitySexPuppet.OnChange_Unregister(new Action<GameObject>(this.UpdateControlButtons));
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x000184D4 File Offset: 0x000166D4
	private void RequestAnimation_Auto()
	{
		Menu_Gallery_AnimationControlButton selectedButton = this._selectedButton;
		if (selectedButton != null)
		{
			selectedButton.selectedImage.gameObject.SetActive(false);
		}
		this._buttonAuto.selectedImage.gameObject.SetActive(true);
		this._selectedButton = this._buttonAuto;
		EventSO<float> galleryAnimationStageRequested = this._galleryAnimationStageRequested;
		if (galleryAnimationStageRequested == null)
		{
			return;
		}
		galleryAnimationStageRequested.Invoke(-1f);
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x00018534 File Offset: 0x00016734
	private void RequestAnimation_Stage(Menu_Gallery_AnimationControlButton stageButton)
	{
		Menu_Gallery_AnimationControlButton selectedButton = this._selectedButton;
		if (selectedButton != null)
		{
			selectedButton.selectedImage.gameObject.SetActive(false);
		}
		stageButton.selectedImage.gameObject.SetActive(true);
		this._selectedButton = stageButton;
		int num = this._stageButtons.IndexOf(stageButton);
		EventSO<float> galleryAnimationStageRequested = this._galleryAnimationStageRequested;
		if (galleryAnimationStageRequested == null)
		{
			return;
		}
		galleryAnimationStageRequested.Invoke((float)num);
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x00018594 File Offset: 0x00016794
	private void RequestAnimation_Creampie()
	{
		Menu_Gallery_AnimationControlButton selectedButton = this._selectedButton;
		if (selectedButton != null)
		{
			selectedButton.selectedImage.gameObject.SetActive(false);
		}
		this._buttonCreampie.selectedImage.gameObject.SetActive(true);
		this._selectedButton = this._buttonCreampie;
		EventSO<Void> galleryCreampieRequested = this._galleryCreampieRequested;
		if (galleryCreampieRequested == null)
		{
			return;
		}
		galleryCreampieRequested.Invoke();
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x000185F0 File Offset: 0x000167F0
	private void RequestAnimation_Birth()
	{
		Menu_Gallery_AnimationControlButton selectedButton = this._selectedButton;
		if (selectedButton != null)
		{
			selectedButton.selectedImage.gameObject.SetActive(false);
		}
		this._buttonBirth.selectedImage.gameObject.SetActive(true);
		this._selectedButton = this._buttonBirth;
		EventSO<Void> galleryBirthRequested = this._galleryBirthRequested;
		if (galleryBirthRequested == null)
		{
			return;
		}
		galleryBirthRequested.Invoke();
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x0001864C File Offset: 0x0001684C
	private void UpdateControlButtons(GameObject newSelectedEntitySexPuppet)
	{
		if (newSelectedEntitySexPuppet == null)
		{
			this._buttonAuto.button.interactable = false;
			this._stageButtons.ForEach(delegate(Menu_Gallery_AnimationControlButton x)
			{
				x.button.interactable = false;
			});
			this._buttonCreampie.button.interactable = false;
			this._buttonBirth.button.interactable = false;
			this._buttonAuto.selectedImage.gameObject.SetActive(false);
			this._stageButtons.ForEach(delegate(Menu_Gallery_AnimationControlButton x)
			{
				x.selectedImage.gameObject.SetActive(false);
			});
			this._buttonCreampie.selectedImage.gameObject.SetActive(false);
			this._buttonBirth.selectedImage.gameObject.SetActive(false);
			this._selectedButton = null;
			return;
		}
		this._buttonAuto.button.interactable = true;
		this._stageButtons.ForEach(delegate(Menu_Gallery_AnimationControlButton x)
		{
			x.button.interactable = true;
		});
		this._buttonCreampie.button.interactable = true;
		this.Log(newSelectedEntitySexPuppet.name, "UpdateControlButtons");
		this._stageButtons.ForEach(delegate(Menu_Gallery_AnimationControlButton x)
		{
			x.gameObject.SetActive(false);
		});
		this._stageButtons[0].gameObject.SetActive(true);
		Animator componentInChildren = newSelectedEntitySexPuppet.GetComponentInChildren<Animator>();
		for (int i = 1; i < this._stageButtons.Count; i++)
		{
			int num = Animator.StringToHash(string.Format("Stage{0}", i));
			bool flag = componentInChildren.HasState(0, num);
			this._stageButtons[i].gameObject.SetActive(flag);
		}
		string text = "Birth_" + this._selectedGalleryEntityTag.value.value;
		int num2 = Animator.StringToHash(text);
		bool flag2 = this._playerAnimator.HasState(7, num2);
		this.Log(string.Format("Found {0} in animator?: {1}", text, flag2), "UpdateControlButtons");
		this._buttonBirth.button.interactable = flag2;
		this.RequestAnimation_Auto();
	}

	// Token: 0x0400044B RID: 1099
	[SerializeField]
	private Menu_Gallery_AnimationControlButton _buttonAuto;

	// Token: 0x0400044C RID: 1100
	[SerializeField]
	private List<Menu_Gallery_AnimationControlButton> _stageButtons;

	// Token: 0x0400044D RID: 1101
	[SerializeField]
	private Menu_Gallery_AnimationControlButton _buttonCreampie;

	// Token: 0x0400044E RID: 1102
	[SerializeField]
	private Menu_Gallery_AnimationControlButton _buttonBirth;

	// Token: 0x0400044F RID: 1103
	[SerializeField]
	private EventSO<float> _galleryAnimationStageRequested;

	// Token: 0x04000450 RID: 1104
	[SerializeField]
	private EventSO<Void> _galleryCreampieRequested;

	// Token: 0x04000451 RID: 1105
	[SerializeField]
	private EventSO<Void> _galleryBirthRequested;

	// Token: 0x04000452 RID: 1106
	[SerializeField]
	private ReferenceSO<GameObject> _selectedGalleryEntitySexPuppet;

	// Token: 0x04000453 RID: 1107
	[SerializeField]
	private Animator _playerAnimator;

	// Token: 0x04000454 RID: 1108
	[SerializeField]
	private ReferenceSO<StringSO> _selectedGalleryEntityTag;

	// Token: 0x04000456 RID: 1110
	private Menu_Gallery_AnimationControlButton _selectedButton;
}
