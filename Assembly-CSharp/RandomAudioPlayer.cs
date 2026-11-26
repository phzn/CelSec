using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000173 RID: 371
[RequireComponent(typeof(AudioSource))]
public class RandomAudioPlayer : MonoBehaviour
{
	// Token: 0x060009B8 RID: 2488 RVA: 0x00027BD5 File Offset: 0x00025DD5
	private void Awake()
	{
		this.audioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00027BE3 File Offset: 0x00025DE3
	private void Start()
	{
		if (this.playOnStart)
		{
			this.PlayRandomClip();
		}
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x00027BF4 File Offset: 0x00025DF4
	public void PlayRandomClip()
	{
		if (this.clips.Count == 0)
		{
			return;
		}
		int num = Random.Range(0, this.clips.Count);
		this.audioSource.clip = this.clips[num];
		this.audioSource.pitch = Random.Range(0.9f, 1.1f);
		this.audioSource.Play();
	}

	// Token: 0x0400084A RID: 2122
	[SerializeField]
	private List<AudioClip> clips = new List<AudioClip>();

	// Token: 0x0400084B RID: 2123
	[SerializeField]
	private bool playOnStart;

	// Token: 0x0400084C RID: 2124
	private AudioSource audioSource;
}
