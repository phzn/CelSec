using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000061 RID: 97
public class Entity : MonoBehaviour
{
	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060002F7 RID: 759 RVA: 0x000104A7 File Offset: 0x0000E6A7
	// (set) Token: 0x060002F8 RID: 760 RVA: 0x000104AF File Offset: 0x0000E6AF
	public StringSO id
	{
		get
		{
			return this._id;
		}
		private set
		{
			this._id = value;
		}
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x000104B8 File Offset: 0x0000E6B8
	public T GetNullable<T>()
	{
		List<T> all = this.GetAll<T>();
		if (all.Count > 1)
		{
			throw new InvalidOperationException(string.Format("Entity {0} has multiple components of type {1}, cannot get singular component! Use GetAll<T>() instead.", this.name, typeof(T)));
		}
		return all.FirstOrDefault<T>();
	}

	// Token: 0x060002FA RID: 762 RVA: 0x000104F0 File Offset: 0x0000E6F0
	public T Get<T>()
	{
		T nullable = this.GetNullable<T>();
		if (nullable != null)
		{
			return nullable;
		}
		throw new InvalidOperationException(string.Format("Entity {0} does not have required component {1}!", this.name, typeof(T)));
	}

	// Token: 0x060002FB RID: 763 RVA: 0x0001052D File Offset: 0x0000E72D
	public bool TryGet<T>(out T component)
	{
		component = this.GetNullable<T>();
		return component != null;
	}

	// Token: 0x060002FC RID: 764 RVA: 0x0001054C File Offset: 0x0000E74C
	public List<T> GetAll<T>()
	{
		List<T> list = base.GetComponentsInChildren<T>(true).ToList<T>();
		if (list.Count >= 0)
		{
			return list;
		}
		throw new InvalidOperationException(string.Format("Entity {0} does not have required component {1}!", this.name, typeof(T)));
	}

	// Token: 0x060002FD RID: 765 RVA: 0x00010590 File Offset: 0x0000E790
	public List<T> GetAllNullable<T>()
	{
		return base.GetComponentsInChildren<T>(true).ToList<T>();
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0001059E File Offset: 0x0000E79E
	public bool TryGetAll<T>(out List<T> components)
	{
		components = this.GetAll<T>();
		return components.Count > 0;
	}

	// Token: 0x060002FF RID: 767 RVA: 0x000105B2 File Offset: 0x0000E7B2
	public bool Has<T>()
	{
		return this.GetNullable<T>() != null;
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000300 RID: 768 RVA: 0x000105C2 File Offset: 0x0000E7C2
	// (set) Token: 0x06000301 RID: 769 RVA: 0x000105CF File Offset: 0x0000E7CF
	public Vector3 position
	{
		get
		{
			return base.transform.position;
		}
		set
		{
			base.transform.position = value;
		}
	}

	// Token: 0x06000302 RID: 770 RVA: 0x000105DD File Offset: 0x0000E7DD
	public void Destroy()
	{
		Object.Destroy(base.gameObject);
	}

	// Token: 0x06000303 RID: 771 RVA: 0x000105EA File Offset: 0x0000E7EA
	public override string ToString()
	{
		return base.gameObject.name;
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000304 RID: 772 RVA: 0x000105F7 File Offset: 0x0000E7F7
	public new string name
	{
		get
		{
			return base.gameObject.name;
		}
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00010604 File Offset: 0x0000E804
	private void OnDestroy()
	{
		Action onDestroyed = this.OnDestroyed;
		if (onDestroyed == null)
		{
			return;
		}
		onDestroyed();
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00010616 File Offset: 0x0000E816
	internal object TryGet<T>()
	{
		throw new NotImplementedException();
	}

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x06000307 RID: 775 RVA: 0x00010620 File Offset: 0x0000E820
	// (remove) Token: 0x06000308 RID: 776 RVA: 0x00010658 File Offset: 0x0000E858
	public event Action OnDestroyed;

	// Token: 0x040002D1 RID: 721
	[SerializeField]
	private StringSO _id;
}
