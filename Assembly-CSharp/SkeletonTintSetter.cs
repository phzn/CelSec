using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;

// Token: 0x02000102 RID: 258
public class SkeletonTintSetter : MonoBehaviour, ILoggable
{
	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600071F RID: 1823 RVA: 0x0001FA70 File Offset: 0x0001DC70
	// (set) Token: 0x06000720 RID: 1824 RVA: 0x0001FA78 File Offset: 0x0001DC78
	public bool debugMessages { get; set; }

	// Token: 0x06000721 RID: 1825 RVA: 0x0001FA84 File Offset: 0x0001DC84
	private void Awake()
	{
		this._renderers = from x in this._skeletonGO.GetComponentsInChildren<Renderer>(true)
			where !(x is ParticleSystemRenderer)
			select x;
		this._initialColor = this._renderers.First<Renderer>().sharedMaterial.GetColor(SkeletonTintSetter.ColorID);
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x0001FAE7 File Offset: 0x0001DCE7
	public void SetTint(Color color)
	{
		this.SetTint(color, Color.white);
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x0001FAF8 File Offset: 0x0001DCF8
	public void SetTint(Color color1, Color _)
	{
		this.Log(string.Format("Setting tint to {0}", color1), "SetTint");
		this._block = new MaterialPropertyBlock();
		this._block.SetColor(SkeletonTintSetter.ColorID, color1);
		foreach (Renderer renderer in this._renderers)
		{
			for (int i = 0; i < renderer.materials.Count<Material>(); i++)
			{
				renderer.SetPropertyBlock(this._block, i);
			}
		}
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x0001FB98 File Offset: 0x0001DD98
	public void FadeOut(float duration)
	{
		Color color = this._block.GetColor(SkeletonTintSetter.ColorID);
		Color color2 = color;
		Color color3 = color;
		float? num = new float?(0f);
		this.Fade(color2, color3.Copy(null, null, null, num), duration);
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x0001FBEC File Offset: 0x0001DDEC
	public void Fade(Color startColor1, Color endColor1, float duration)
	{
		Timing.RunCoroutineSingleton(this._HandleFade(startColor1, endColor1, duration).CancelWith(base.gameObject), base.gameObject, this.GetHashCode().ToString() + "_HandleFade", SingletonBehavior.Overwrite);
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0001FC32 File Offset: 0x0001DE32
	private IEnumerator<float> _HandleFade(Color startColor1, Color endColor1, float duration)
	{
		this.Log(string.Format("Fading from {0} to {1} over {2} seconds", startColor1, endColor1, duration), "_HandleFade");
		float t = 0f;
		while (t < duration)
		{
			t += Time.deltaTime;
			float num = t / duration;
			this.SetTint(Color.Lerp(startColor1, endColor1, num));
			yield return float.NegativeInfinity;
		}
		yield break;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0001FC56 File Offset: 0x0001DE56
	public void RemoveTint()
	{
		this.Log("Removing tint", "RemoveTint");
		this.SetTint(this._initialColor);
	}

	// Token: 0x0400061C RID: 1564
	[SerializeField]
	private GameObject _skeletonGO;

	// Token: 0x0400061E RID: 1566
	private MaterialPropertyBlock _block;

	// Token: 0x0400061F RID: 1567
	private IEnumerable<Renderer> _renderers;

	// Token: 0x04000620 RID: 1568
	private Color _initialColor;

	// Token: 0x04000621 RID: 1569
	private static readonly int ColorID = Shader.PropertyToID("_Color");
}
