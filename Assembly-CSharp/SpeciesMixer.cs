using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200010F RID: 271
[CreateAssetMenu(fileName = "SpeciesMixer", menuName = "GeneMixer/SpeciesMixer", order = 1)]
public class SpeciesMixer : ScriptableObject
{
	// Token: 0x06000776 RID: 1910 RVA: 0x000207A4 File Offset: 0x0001E9A4
	public SpeciesCompositionSO MixSpecies(SpeciesCompositionSO dominantComposition, SpeciesCompositionSO recessiveComposition)
	{
		SpeciesCompositionSO speciesCompositionSO = Object.Instantiate<SpeciesCompositionSO>(dominantComposition);
		Dictionary<SpeciesSO, float> dictionary = new Dictionary<SpeciesSO, float>();
		for (int i = 0; i < dominantComposition.composition.Count; i++)
		{
			SpeciesAndStrength speciesAndStrength = dominantComposition.composition[i];
			SpeciesAndStrength speciesAndStrength2 = recessiveComposition.composition[i];
			dictionary[speciesAndStrength.species] = speciesAndStrength.strength * (1f - this._blendRatio);
			Dictionary<SpeciesSO, float> dictionary2 = dictionary;
			SpeciesSO species = speciesAndStrength2.species;
			dictionary2[species] += speciesAndStrength2.strength * this._blendRatio;
		}
		float totalStrength = dictionary.Values.Sum();
		List<SpeciesAndStrength> list = dictionary.Select<KeyValuePair<SpeciesSO, float>, SpeciesAndStrength>((KeyValuePair<SpeciesSO, float> kvp) => new SpeciesAndStrength(kvp.Key, kvp.Value / totalStrength)).ToList<SpeciesAndStrength>();
		speciesCompositionSO.SetComposition(list);
		return speciesCompositionSO;
	}

	// Token: 0x04000658 RID: 1624
	[SerializeField]
	[Range(0f, 1f)]
	private float _blendRatio = 0.5f;
}
