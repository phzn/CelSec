using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000121 RID: 289
public class StatPopup : MonoBehaviour
{
	// Token: 0x060007C4 RID: 1988 RVA: 0x0002163C File Offset: 0x0001F83C
	private void OnValidate()
	{
		if (this._exampleIcon == null)
		{
			this._exampleIcon = base.GetComponentInChildren<Image>(true);
		}
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00021659 File Offset: 0x0001F859
	private void Awake()
	{
		this._initialScale = base.transform.localScale;
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0002166C File Offset: 0x0001F86C
	public StatPopup SetPosition(Vector3 spawnPosition)
	{
		base.transform.position = spawnPosition + new Vector3(Random.Range(-this._spawnRandomness.x, this._spawnRandomness.x), Random.Range(-this._spawnRandomness.y, this._spawnRandomness.y));
		return this;
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x000216C8 File Offset: 0x0001F8C8
	public StatPopup AddIcon(Sprite iconSprite)
	{
		Image image = Object.Instantiate<Image>(this._exampleIcon, base.transform);
		image.sprite = iconSprite;
		image.gameObject.SetActive(true);
		this._spawnedIcons.Add(image);
		return this;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00021708 File Offset: 0x0001F908
	public void Play()
	{
		Vector3 vector = this._initialScale * 0.5f;
		base.transform.DOScale(vector, this._lifetime - 0.05f).SetEase(this._scaleAnimationEasing).SetTarget(base.gameObject);
		Vector3 vector2 = base.transform.position + this._movement;
		base.transform.DOMove(vector2, this._lifetime, false).SetEase(this._moveAnimationEasing).SetTarget(base.gameObject);
		foreach (Image image in this._spawnedIcons)
		{
			image.DOFade(0f, this._lifetime).SetEase(this._fadeAnimationEasing).SetTarget(base.gameObject);
		}
		DOTween.Sequence().AppendInterval(this._lifetime).OnComplete(delegate
		{
			Object.Destroy(base.gameObject);
		});
	}

	// Token: 0x0400068F RID: 1679
	[SerializeField]
	private Vector2 _movement;

	// Token: 0x04000690 RID: 1680
	[SerializeField]
	private Vector2 _spawnRandomness;

	// Token: 0x04000691 RID: 1681
	[SerializeField]
	private float _lifetime;

	// Token: 0x04000692 RID: 1682
	[SerializeField]
	private Ease _scaleAnimationEasing;

	// Token: 0x04000693 RID: 1683
	[SerializeField]
	private Ease _moveAnimationEasing = Ease.OutQuint;

	// Token: 0x04000694 RID: 1684
	[SerializeField]
	private Ease _fadeAnimationEasing = Ease.InQuint;

	// Token: 0x04000695 RID: 1685
	[SerializeField]
	private Image _exampleIcon;

	// Token: 0x04000696 RID: 1686
	private Vector3 _initialScale;

	// Token: 0x04000697 RID: 1687
	private List<Image> _spawnedIcons = new List<Image>();
}
