using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200013B RID: 315
public class UI_Console : MonoBehaviour
{
	// Token: 0x06000887 RID: 2183 RVA: 0x00023D5E File Offset: 0x00021F5E
	private void Awake()
	{
		Timing.RunCoroutine(this.ProcessMessageQueue());
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x00023D6C File Offset: 0x00021F6C
	public void ShowMessage(string message)
	{
		if (this._messageQueue.Count <= 0)
		{
			this.SpawnMessage(message);
			return;
		}
		this._messageQueue.Enqueue(message);
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00023D90 File Offset: 0x00021F90
	public void ShowMessage(string message, float value)
	{
		this.ShowMessage(string.Format(message, value));
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x00023DA4 File Offset: 0x00021FA4
	public void ShowMessage(StringSO message)
	{
		this.ShowMessage(message.value);
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00023DB4 File Offset: 0x00021FB4
	private void SpawnMessage(string message)
	{
		GameObject messageGO = Object.Instantiate<GameObject>(this._messagePrefab, Vector3.zero, Quaternion.identity, this._messageHolder);
		UI_ConsoleMessage component = messageGO.GetComponent<UI_ConsoleMessage>();
		component.tmText.text = message;
		if (this._fadeInDuration > 0f)
		{
			component.canvasGroup.alpha = 0f;
			component.canvasGroup.DOFade(1f, this._fadeInDuration);
		}
		component.canvasGroup.DOFade(0f, this._fadeTime).SetDelay(this._timeBeforeFade).OnComplete(delegate
		{
			Object.Destroy(messageGO);
		});
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x00023E67 File Offset: 0x00022067
	private IEnumerator<float> ProcessMessageQueue()
	{
		for (;;)
		{
			if (this._messageQueue.Count > 0)
			{
				this.SpawnMessage(this._messageQueue.Dequeue());
			}
			yield return Timing.WaitForSeconds(this._minTimeBetweenMessages);
		}
		yield break;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x00023E76 File Offset: 0x00022076
	private void PrintDebugMessage()
	{
		this.ShowMessage("The quick brown fox jumped over the lazy dog.");
	}

	// Token: 0x04000719 RID: 1817
	[SerializeField]
	private float _timeBeforeFade = 3f;

	// Token: 0x0400071A RID: 1818
	[SerializeField]
	private float _fadeTime = 2f;

	// Token: 0x0400071B RID: 1819
	[SerializeField]
	private float _minTimeBetweenMessages = 0.2f;

	// Token: 0x0400071C RID: 1820
	[SerializeField]
	private float _fadeInDuration;

	// Token: 0x0400071D RID: 1821
	[Space]
	[SerializeField]
	private GameObject _messagePrefab;

	// Token: 0x0400071E RID: 1822
	[SerializeField]
	private Transform _messageHolder;

	// Token: 0x0400071F RID: 1823
	private Queue<string> _messageQueue = new Queue<string>();
}
