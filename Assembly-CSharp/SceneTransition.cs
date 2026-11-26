using System;
using System.Collections.Generic;
using MEC;
using QuickLog;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using WorkflowSO;

// Token: 0x020000ED RID: 237
[CreateAssetMenu(menuName = "ScriptableObjects/SceneTransition")]
public class SceneTransition : ScriptableObject, ILoggable
{
	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001E335 File Offset: 0x0001C535
	// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0001E33D File Offset: 0x0001C53D
	public bool debugMessages { get; private set; }

	// Token: 0x060006BA RID: 1722 RVA: 0x0001E348 File Offset: 0x0001C548
	public void Transition(SceneSO scene)
	{
		if (scene == null)
		{
			throw new ArgumentNullException("scene", "SceneSO cannot be null for transition.");
		}
		this._currentTransitionGO = Object.Instantiate<GameObject>(this._transitionAnimationPrefab);
		Object.DontDestroyOnLoad(this._currentTransitionGO);
		EventSystem.current.enabled = false;
		this._currentTransition = this._currentTransitionGO.GetComponentInChildren<ITransitionAnimation>();
		this._currentTransition.PlayTransition_In(this._transitionTimeIn);
		this._transitionIsActive.value = true;
		Action <>9__1;
		this._currentTransition.OnCompleteIn += delegate
		{
			SceneManager.activeSceneChanged += this.TransitionOut;
			this.Log("Transition completed, load next scene after the fake loading time. Also start TransitionOut after scene has changed. Fake loading time: " + this._fakeLoadingTime.ToString(), "Transition");
			float fakeLoadingTime = this._fakeLoadingTime;
			Action action;
			if ((action = <>9__1) == null)
			{
				action = (<>9__1 = delegate
				{
					ILoggable <>4__this = this;
					string text = "Loading Scene: ";
					SceneSO scene2 = scene;
					<>4__this.Log(text + ((scene2 != null) ? scene2.name : null), "Transition");
					scene.Load();
				});
			}
			Timing.CallDelayed(fakeLoadingTime, action, Segment.RealtimeUpdate);
		};
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x0001E3F3 File Offset: 0x0001C5F3
	private void TransitionOut(Scene _, Scene __)
	{
		Timing.RunCoroutine(this._HandleTransitionOut());
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0001E401 File Offset: 0x0001C601
	private IEnumerator<float> _HandleTransitionOut()
	{
		this.Log("Waiting a few frames before transitioning out", "_HandleTransitionOut");
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		yield return float.NegativeInfinity;
		this.Log("Transitioning out", "_HandleTransitionOut");
		this._transitionIsActive.value = false;
		SceneManager.activeSceneChanged -= this.TransitionOut;
		this._currentTransition.PlayTransition_Out(this._transitionTimeOut);
		this._currentTransition.OnCompleteOut += delegate
		{
			Object.Destroy(this._currentTransitionGO);
			this._currentTransitionGO = null;
			this._currentTransition = null;
		};
		yield break;
	}

	// Token: 0x040005B0 RID: 1456
	[SerializeField]
	private GameObject _transitionAnimationPrefab;

	// Token: 0x040005B1 RID: 1457
	[SerializeField]
	private float _transitionTimeIn = 1f;

	// Token: 0x040005B2 RID: 1458
	[SerializeField]
	private float _fakeLoadingTime = 0.5f;

	// Token: 0x040005B3 RID: 1459
	[SerializeField]
	private float _transitionTimeOut = 0.5f;

	// Token: 0x040005B4 RID: 1460
	[SerializeField]
	private BoolSO _transitionIsActive;

	// Token: 0x040005B5 RID: 1461
	private ITransitionAnimation _currentTransition;

	// Token: 0x040005B6 RID: 1462
	private GameObject _currentTransitionGO;
}
