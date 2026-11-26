using System;
using UnityEngine;

// Token: 0x02000080 RID: 128
[CreateAssetMenu(fileName = "GeneMixer", menuName = "Breeding/GeneMixer", order = 0)]
public class GeneMixer : ScriptableObject
{
	// Token: 0x060003C8 RID: 968 RVA: 0x00012C18 File Offset: 0x00010E18
	public GenesSO MixGenes(GenesSO dominantParent, GenesSO recessiveParent)
	{
		GenesSO genesSO = Object.Instantiate<GenesSO>(dominantParent);
		genesSO.height = Mathf.Lerp(dominantParent.height, recessiveParent.height, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.breastSize = Mathf.Lerp(dominantParent.breastSize, recessiveParent.breastSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.headSize = Mathf.Lerp(dominantParent.headSize, recessiveParent.headSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.headShape = Mathf.Lerp(dominantParent.headShape, recessiveParent.headShape, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.torsoSize = Mathf.Lerp(dominantParent.torsoSize, recessiveParent.torsoSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.armSize = Mathf.Lerp(dominantParent.armSize, recessiveParent.armSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.handSize = Mathf.Lerp(dominantParent.handSize, recessiveParent.handSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.nippleSize = Mathf.Lerp(dominantParent.nippleSize, recessiveParent.nippleSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.thighSize = Mathf.Lerp(dominantParent.thighSize, recessiveParent.thighSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.footSize = Mathf.Lerp(dominantParent.footSize, recessiveParent.footSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		genesSO.waistSize = Mathf.Lerp(dominantParent.waistSize, recessiveParent.waistSize, this._strength + Random.Range(0f, this._strengthVariation) + Random.Range(-this._randomness, this._randomness));
		Color skinColor = dominantParent.skinColor;
		Color skinColor2 = recessiveParent.skinColor;
		genesSO.skinColor = Color.Lerp(skinColor, skinColor2, 0.5f + Random.Range(-this._skinColorRandomness, this._skinColorRandomness));
		Color color = ((Random.Range(0, 2) == 0) ? dominantParent.hairColor : recessiveParent.hairColor);
		Color color2 = new Color
		{
			r = Random.Range(-this._hairColorRandomness, this._hairColorRandomness),
			g = Random.Range(-this._hairColorRandomness, this._hairColorRandomness),
			b = Random.Range(-this._hairColorRandomness, this._hairColorRandomness)
		};
		genesSO.hairColor = new Color(color.r + color2.r, color.g + color2.g, color.b + color2.b);
		genesSO.hairGradientColor = new Color(color.r + color2.r, color.g + color2.g, color.b + color2.b, color.a);
		genesSO.eyeColor = dominantParent.eyeColor;
		genesSO.scleraColor = dominantParent.scleraColor;
		return genesSO;
	}

	// Token: 0x0400034A RID: 842
	[SerializeField]
	private float _strength = 0.2f;

	// Token: 0x0400034B RID: 843
	[SerializeField]
	private float _strengthVariation = 0.2f;

	// Token: 0x0400034C RID: 844
	[SerializeField]
	private float _randomness = 0.05f;

	// Token: 0x0400034D RID: 845
	[SerializeField]
	private float _skinColorRandomness = 0.05f;

	// Token: 0x0400034E RID: 846
	[SerializeField]
	private float _hairColorRandomness = 0.05f;
}
