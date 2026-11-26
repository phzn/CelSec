using System;

// Token: 0x0200010E RID: 270
[Serializable]
public class SpeciesAndStrength
{
	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000771 RID: 1905 RVA: 0x00020769 File Offset: 0x0001E969
	// (set) Token: 0x06000772 RID: 1906 RVA: 0x00020771 File Offset: 0x0001E971
	public SpeciesSO species { get; private set; }

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000773 RID: 1907 RVA: 0x0002077A File Offset: 0x0001E97A
	// (set) Token: 0x06000774 RID: 1908 RVA: 0x00020782 File Offset: 0x0001E982
	public float strength { get; private set; }

	// Token: 0x06000775 RID: 1909 RVA: 0x0002078B File Offset: 0x0001E98B
	public SpeciesAndStrength(SpeciesSO species, float strength)
	{
		this.species = species;
		this.strength = strength;
	}
}
