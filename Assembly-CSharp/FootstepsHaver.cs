using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200015E RID: 350
public class FootstepsHaver : MonoBehaviour, ILoggable
{
	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000964 RID: 2404 RVA: 0x000265C9 File Offset: 0x000247C9
	// (set) Token: 0x06000965 RID: 2405 RVA: 0x000265D1 File Offset: 0x000247D1
	public bool debugMessages { get; private set; }

	// Token: 0x06000966 RID: 2406 RVA: 0x000265DC File Offset: 0x000247DC
	private void OnTriggerEnter2D(Collider2D collision)
	{
		FootstepSurface footstepSurface;
		if (collision.TryGetComponent<FootstepSurface>(out footstepSurface))
		{
			this.currentSurfaces.Add(footstepSurface);
			this.Log("Footstep surface entered: " + footstepSurface.name, "OnTriggerEnter2D");
		}
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0002661C File Offset: 0x0002481C
	private void OnTriggerExit2D(Collider2D collision)
	{
		FootstepSurface footstepSurface;
		if (collision.TryGetComponent<FootstepSurface>(out footstepSurface))
		{
			this.Log("Footstep surface exited: " + footstepSurface.name, "OnTriggerExit2D");
			this.currentSurfaces.Remove(footstepSurface);
		}
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x0002665C File Offset: 0x0002485C
	public void PlayFootstepSFX()
	{
		if (Time.time < this.lastFootstepTime + this.footstepCooldown)
		{
			return;
		}
		this.lastFootstepTime = Time.time;
		if (this.currentSurfaces.Count == 0)
		{
			this.standardFootstepSFX.Play();
			return;
		}
		this.currentSurfaces.First<FootstepSurface>().footstepSFX.Play();
	}

	// Token: 0x040007E1 RID: 2017
	[SerializeField]
	private AudioEffectSO standardFootstepSFX;

	// Token: 0x040007E2 RID: 2018
	[SerializeField]
	private float footstepCooldown = 0.2f;

	// Token: 0x040007E3 RID: 2019
	private List<FootstepSurface> currentSurfaces = new List<FootstepSurface>();

	// Token: 0x040007E4 RID: 2020
	private float lastFootstepTime;
}
