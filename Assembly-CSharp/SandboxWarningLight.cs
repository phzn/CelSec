using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000175 RID: 373
public class SandboxWarningLight : MonoBehaviour
{
	// Token: 0x060009C5 RID: 2501 RVA: 0x00027F00 File Offset: 0x00026100
	private void Update()
	{
		if (this.targetObject == null)
		{
			return;
		}
		bool flag = this.CheckIfAnyActive();
		if (this.invert ? (!flag) : flag)
		{
			this.blinkTimer += Time.deltaTime;
			if (this.blinkTimer >= this.blinkInterval)
			{
				this.blinkTimer = 0f;
				this.isBlinkStateOn = !this.isBlinkStateOn;
			}
			if (this.targetObject.activeSelf != this.isBlinkStateOn)
			{
				this.targetObject.SetActive(this.isBlinkStateOn);
				return;
			}
		}
		else
		{
			this.blinkTimer = 0f;
			this.isBlinkStateOn = true;
			if (this.targetObject.activeSelf)
			{
				this.targetObject.SetActive(false);
			}
		}
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x00027FC0 File Offset: 0x000261C0
	private bool CheckIfAnyActive()
	{
		for (int i = 0; i < this.watchedObjects.Count; i++)
		{
			GameObject gameObject = this.watchedObjects[i];
			if (!(gameObject == null))
			{
				Transform transform = gameObject.transform.Find(this.childNameToFind);
				if (transform != null && (this.checkHierarchy ? transform.gameObject.activeInHierarchy : transform.gameObject.activeSelf))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04000859 RID: 2137
	[Header("Target")]
	[Tooltip("The GameObject that will blink on and off.")]
	[SerializeField]
	private GameObject targetObject;

	// Token: 0x0400085A RID: 2138
	[Header("Watched Objects")]
	[Tooltip("Each object in this list will be checked for a child named 'childNameToFind'.")]
	[SerializeField]
	private List<GameObject> watchedObjects = new List<GameObject>();

	// Token: 0x0400085B RID: 2139
	[Header("Child Search Settings")]
	[Tooltip("The exact name of the child GameObject to look for inside each watched object.")]
	[SerializeField]
	private string childNameToFind = "On";

	// Token: 0x0400085C RID: 2140
	[Header("Blink Settings")]
	[Tooltip("How long (in seconds) the target stays ON and OFF during each blink.")]
	[SerializeField]
	private float blinkInterval = 0.5f;

	// Token: 0x0400085D RID: 2141
	[Header("Options")]
	[Tooltip("Checks if the child is actually active in the hierarchy (taking parent states into account).")]
	[SerializeField]
	private bool checkHierarchy = true;

	// Token: 0x0400085E RID: 2142
	[Tooltip("If checked, inverts behavior: Target blinks when none are active, turns off when any are active.")]
	[SerializeField]
	private bool invert;

	// Token: 0x0400085F RID: 2143
	private float blinkTimer;

	// Token: 0x04000860 RID: 2144
	private bool isBlinkStateOn = true;
}
