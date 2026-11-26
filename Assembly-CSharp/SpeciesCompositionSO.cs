using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x0200010D RID: 269
[CreateAssetMenu(fileName = "SpeciesComposition", menuName = "SpeciesComposition")]
public class SpeciesCompositionSO : ScriptableObject, ISelfValidator
{
	// Token: 0x17000131 RID: 305
	// (get) Token: 0x0600076D RID: 1901 RVA: 0x000206EC File Offset: 0x0001E8EC
	public IReadOnlyList<SpeciesAndStrength> composition
	{
		get
		{
			return this._composition;
		}
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x000206F4 File Offset: 0x0001E8F4
	public void SetComposition(List<SpeciesAndStrength> composition)
	{
		this._composition = composition;
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00020700 File Offset: 0x0001E900
	public void Validate(SelfValidationResult result)
	{
		List<SpeciesAndStrength> composition = this._composition;
		bool flag;
		if (composition == null)
		{
			flag = true;
		}
		else
		{
			flag = composition.Sum<SpeciesAndStrength>((SpeciesAndStrength x) => x.strength) != 1f;
		}
		if (flag)
		{
			result.AddError("Sum of strengths must be 1");
		}
	}

	// Token: 0x04000655 RID: 1621
	[SerializeField]
	private List<SpeciesAndStrength> _composition = new List<SpeciesAndStrength>();
}
