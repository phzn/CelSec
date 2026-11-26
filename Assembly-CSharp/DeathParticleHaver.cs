using System;
using UnityEngine;
using UnityEngine.Animations;

// Token: 0x02000154 RID: 340
public class DeathParticleHaver : MonoBehaviour
{
	// Token: 0x06000938 RID: 2360 RVA: 0x00025CB0 File Offset: 0x00023EB0
	private void OnValidate()
	{
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("Critical"))
			{
				this._particleSystemDeathCritical = transform.gameObject.GetComponent<ParticleSystem>();
			}
			else if (transform.name.Contains("Normal"))
			{
				this._particleSystemDeathNormal = transform.gameObject.GetComponent<ParticleSystem>();
			}
		}
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x00025D4C File Offset: 0x00023F4C
	public void PlayDeathCritical()
	{
		if (this._particleSystemDeathCritical == null)
		{
			Debug.LogError(string.Format("DeathParticleHaver: _particleSystemDeathCritical is null for {0}.", this.Entity()), this);
			return;
		}
		base.GetComponentsInChildren<PositionConstraint>().ForEach<PositionConstraint>(delegate(PositionConstraint x)
		{
			x.enabled = false;
		});
		this._particleSystemDeathCritical.PlayAndUnchild(true);
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x00025DB8 File Offset: 0x00023FB8
	public void PlayDeathNormal()
	{
		if (this._particleSystemDeathNormal == null)
		{
			Debug.LogError(string.Format("DeathParticleHaver: _particleSystemDeathNormal is null for {0}.", this.Entity()), this);
			return;
		}
		base.GetComponentsInChildren<PositionConstraint>().ForEach<PositionConstraint>(delegate(PositionConstraint x)
		{
			x.enabled = false;
		});
		this._particleSystemDeathNormal.PlayAndUnchild(true);
	}

	// Token: 0x040007AC RID: 1964
	[SerializeField]
	private ParticleSystem _particleSystemDeathNormal;

	// Token: 0x040007AD RID: 1965
	[SerializeField]
	private ParticleSystem _particleSystemDeathCritical;
}
