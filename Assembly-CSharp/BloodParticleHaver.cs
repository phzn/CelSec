using System;
using QuickLog;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class BloodParticleHaver : MonoBehaviour, ILoggable
{
	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060000B6 RID: 182 RVA: 0x0000505C File Offset: 0x0000325C
	// (set) Token: 0x060000B7 RID: 183 RVA: 0x00005064 File Offset: 0x00003264
	public bool debugMessages { get; private set; }

	// Token: 0x060000B8 RID: 184 RVA: 0x00005070 File Offset: 0x00003270
	public void PlayAtPosition(Vector3 position, Vector3 direction)
	{
		base.transform.position = position + direction * this._distanceFromPosition;
		if (direction != Vector3.zero)
		{
			float num = Mathf.Atan2(direction.y, direction.x) * 57.29578f;
			base.transform.rotation = Quaternion.Euler(0f, 0f, num);
		}
		foreach (ParticleSystem particleSystem in base.transform.GetComponentsInChildren<ParticleSystem>(true))
		{
			particleSystem.gameObject.SetActive(true);
			particleSystem.Play();
		}
		this.Log(string.Format("Playing blood particle at {0} with direction {1}", position, direction), "PlayAtPosition");
	}

	// Token: 0x040000DD RID: 221
	[SerializeField]
	private float _distanceFromPosition = 0.1f;
}
