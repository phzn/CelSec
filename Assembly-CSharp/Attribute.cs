using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000123 RID: 291
public class Attribute : MonoBehaviour
{
	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0002194D File Offset: 0x0001FB4D
	// (set) Token: 0x060007D2 RID: 2002 RVA: 0x00021955 File Offset: 0x0001FB55
	public StringSO type { get; private set; }

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060007D3 RID: 2003 RVA: 0x0002195E File Offset: 0x0001FB5E
	// (set) Token: 0x060007D4 RID: 2004 RVA: 0x0002196B File Offset: 0x0001FB6B
	public float baseValue
	{
		get
		{
			return this._baseValue.value;
		}
		set
		{
			this._baseValue.value = value;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0002197C File Offset: 0x0001FB7C
	public float finalValue
	{
		get
		{
			float num = this._baseValue.value;
			float num2 = 1f;
			foreach (Attribute.Modifier modifier in this._modifiers.OrderBy<Attribute.Modifier, Attribute.Modifier.Operation>((Attribute.Modifier m) => m.operation))
			{
				if (modifier.operation == Attribute.Modifier.Operation.Additive)
				{
					num += modifier.value;
				}
				else if (modifier.operation == Attribute.Modifier.Operation.Multiplicative)
				{
					num2 *= modifier.value;
				}
			}
			num *= num2;
			return num;
		}
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x00021A24 File Offset: 0x0001FC24
	public void AddModifier(Attribute.Modifier modifier)
	{
		this._modifiers.Add(modifier);
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00021A32 File Offset: 0x0001FC32
	public void RemoveModifier(Attribute.Modifier modifier)
	{
		this._modifiers.Remove(modifier);
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x00021A41 File Offset: 0x0001FC41
	public bool Contains(Attribute.Modifier modifier)
	{
		return this._modifiers.Contains(modifier);
	}

	// Token: 0x0400069D RID: 1693
	[SerializeField]
	private FloatRef _baseValue;

	// Token: 0x0400069E RID: 1694
	private List<Attribute.Modifier> _modifiers = new List<Attribute.Modifier>();

	// Token: 0x02000256 RID: 598
	[Serializable]
	public class Modifier
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00030DA4 File Offset: 0x0002EFA4
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x00030DAC File Offset: 0x0002EFAC
		public Attribute.Modifier.Operation operation { get; private set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00030DB5 File Offset: 0x0002EFB5
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x00030DBD File Offset: 0x0002EFBD
		public float value { get; private set; }

		// Token: 0x020002A4 RID: 676
		public enum Operation
		{
			// Token: 0x04000C2E RID: 3118
			Additive,
			// Token: 0x04000C2F RID: 3119
			Multiplicative
		}
	}
}
