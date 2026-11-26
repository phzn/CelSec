using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class GenerationalGeneMixer : ScriptableObject
{
	// Token: 0x060003CA RID: 970 RVA: 0x00013058 File Offset: 0x00011258
	public GenesSO GenerateNewGenesFromCrossBreeding()
	{
		List<GenesSO> list = new List<GenesSO>(this._genePool);
		GenesSO genesSO = this._genePool.GetRandom<GenesSO>();
		for (int i = 0; i < this._generationsPerCharacter; i++)
		{
			GenesSO genesSO2 = this._mixer.MixGenes(genesSO, list.GetRandom<GenesSO>());
			list.Add(genesSO2);
			genesSO = genesSO2;
		}
		return genesSO;
	}

	// Token: 0x0400034F RID: 847
	[SerializeField]
	private int _generationsPerCharacter = 12;

	// Token: 0x04000350 RID: 848
	[SerializeField]
	private List<GenesSO> _genePool;

	// Token: 0x04000351 RID: 849
	[SerializeField]
	private GeneMixer _mixer;
}
