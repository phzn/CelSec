using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000110 RID: 272
[CreateAssetMenu(fileName = "Species", menuName = "Species")]
public class SpeciesSO : SerializedScriptableObject, ISelfValidator
{
	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000778 RID: 1912 RVA: 0x00020891 File Offset: 0x0001EA91
	public IReadOnlyDictionary<StringSO, List<SpeciesSO.PartAndPercentage>> partAndPercentageByPartType
	{
		get
		{
			return this._partAndPercentageByPartType;
		}
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x00020899 File Offset: 0x0001EA99
	public void Validate(SelfValidationResult result)
	{
		if (this._partAndPercentageByPartType.Values.Any<List<SpeciesSO.PartAndPercentage>>((List<SpeciesSO.PartAndPercentage> x) => x.Count <= 0))
		{
			result.AddError("Part name list must have at least one element.");
		}
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x000208D8 File Offset: 0x0001EAD8
	public void InitializeParts(List<StringSO> parts)
	{
		this._partAndPercentageByPartType = new Dictionary<StringSO, List<SpeciesSO.PartAndPercentage>>();
		foreach (StringSO stringSO in parts)
		{
			this._partAndPercentageByPartType.Add(stringSO, new List<SpeciesSO.PartAndPercentage>());
		}
	}

	// Token: 0x04000659 RID: 1625
	[SerializeField]
	private Dictionary<StringSO, List<SpeciesSO.PartAndPercentage>> _partAndPercentageByPartType = new Dictionary<StringSO, List<SpeciesSO.PartAndPercentage>>();

	// Token: 0x0200024A RID: 586
	[Serializable]
	public class PartAndPercentage
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00030B8C File Offset: 0x0002ED8C
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x00030B94 File Offset: 0x0002ED94
		public float percentage { get; private set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00030B9D File Offset: 0x0002ED9D
		public List<StringSO> partNameList
		{
			get
			{
				return this._partNameList.list;
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00030BAA File Offset: 0x0002EDAA
		public PartAndPercentage()
		{
			this._partNameList = new SpeciesSO.PartAndPercentage.PartNameList();
		}

		// Token: 0x04000B40 RID: 2880
		[SerializeField]
		private SpeciesSO.PartAndPercentage.PartNameList _partNameList;

		// Token: 0x020002A3 RID: 675
		public class PartNameList
		{
			// Token: 0x17000242 RID: 578
			// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00034E9E File Offset: 0x0003309E
			// (set) Token: 0x06000E81 RID: 3713 RVA: 0x00034EA6 File Offset: 0x000330A6
			public List<StringSO> list { get; private set; }

			// Token: 0x06000E82 RID: 3714 RVA: 0x00034EAF File Offset: 0x000330AF
			public PartNameList()
			{
				this.list = new List<StringSO>();
			}
		}
	}
}
