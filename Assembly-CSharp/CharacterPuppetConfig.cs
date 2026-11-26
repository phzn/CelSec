using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000037 RID: 55
[CreateAssetMenu]
public class CharacterPuppetConfig : SerializedScriptableObject
{
	// Token: 0x17000029 RID: 41
	// (get) Token: 0x0600014D RID: 333 RVA: 0x00007A35 File Offset: 0x00005C35
	public IReadOnlyDictionary<StringSO, StringSO> partsByPartType
	{
		get
		{
			return this._partsByPartType;
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x0600014E RID: 334 RVA: 0x00007A3D File Offset: 0x00005C3D
	public IReadOnlyDictionary<ListSO<StringSO>, Color> colorBySlotNameLists
	{
		get
		{
			return this._colorBySlotNameLists;
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00007A48 File Offset: 0x00005C48
	public void SetColor(ListSO<StringSO> slotNameList, Color color)
	{
		if (slotNameList == null)
		{
			Debug.LogWarning("Tried to set color of NULL on " + base.name + ". Was this intended? (Temporary until PawnGraphicsComponent rewritten)");
			return;
		}
		this._colorBySlotNameLists[slotNameList] = color;
		Action action = this.onValidate;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00007A96 File Offset: 0x00005C96
	public void SetPart(StringSO partType, StringSO partName)
	{
		this._partsByPartType[partType] = partName;
		Action action = this.onValidate;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000151 RID: 337 RVA: 0x00007AB5 File Offset: 0x00005CB5
	// (set) Token: 0x06000152 RID: 338 RVA: 0x00007ABD File Offset: 0x00005CBD
	public float height
	{
		get
		{
			return this._height;
		}
		set
		{
			if (this._height != value)
			{
				this._height = value;
				Action<float> onChangedHeight = this.OnChangedHeight;
				if (onChangedHeight == null)
				{
					return;
				}
				onChangedHeight(this._height);
			}
		}
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000153 RID: 339 RVA: 0x00007AE8 File Offset: 0x00005CE8
	// (remove) Token: 0x06000154 RID: 340 RVA: 0x00007B20 File Offset: 0x00005D20
	public event Action<float> OnChangedHeight;

	// Token: 0x06000155 RID: 341 RVA: 0x00007B55 File Offset: 0x00005D55
	private void TryInvokeOnChangedHeight()
	{
		Action<float> onChangedHeight = this.OnChangedHeight;
		if (onChangedHeight == null)
		{
			return;
		}
		onChangedHeight(this._height);
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000156 RID: 342 RVA: 0x00007B6D File Offset: 0x00005D6D
	// (set) Token: 0x06000157 RID: 343 RVA: 0x00007B75 File Offset: 0x00005D75
	public float headSize
	{
		get
		{
			return this._headSize;
		}
		set
		{
			if (this._headSize != value)
			{
				this._headSize = value;
				Action<float> onChangedHeadSize = this.OnChangedHeadSize;
				if (onChangedHeadSize == null)
				{
					return;
				}
				onChangedHeadSize(this._headSize);
			}
		}
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000158 RID: 344 RVA: 0x00007BA0 File Offset: 0x00005DA0
	// (remove) Token: 0x06000159 RID: 345 RVA: 0x00007BD8 File Offset: 0x00005DD8
	public event Action<float> OnChangedHeadSize;

	// Token: 0x0600015A RID: 346 RVA: 0x00007C0D File Offset: 0x00005E0D
	private void TryInvokeOnChangedHeadSize()
	{
		Action<float> onChangedHeadSize = this.OnChangedHeadSize;
		if (onChangedHeadSize == null)
		{
			return;
		}
		onChangedHeadSize(this._headSize);
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x0600015B RID: 347 RVA: 0x00007C25 File Offset: 0x00005E25
	// (set) Token: 0x0600015C RID: 348 RVA: 0x00007C2D File Offset: 0x00005E2D
	public float headShape
	{
		get
		{
			return this._headShape;
		}
		set
		{
			if (this._headShape != value)
			{
				this._headShape = value;
				Action<float> onChangedHeadShape = this.OnChangedHeadShape;
				if (onChangedHeadShape == null)
				{
					return;
				}
				onChangedHeadShape(this._headShape);
			}
		}
	}

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600015D RID: 349 RVA: 0x00007C58 File Offset: 0x00005E58
	// (remove) Token: 0x0600015E RID: 350 RVA: 0x00007C90 File Offset: 0x00005E90
	public event Action<float> OnChangedHeadShape;

	// Token: 0x0600015F RID: 351 RVA: 0x00007CC5 File Offset: 0x00005EC5
	private void TryInvokeOnChangedHeadShape()
	{
		Action<float> onChangedHeadShape = this.OnChangedHeadShape;
		if (onChangedHeadShape == null)
		{
			return;
		}
		onChangedHeadShape(this._headShape);
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000160 RID: 352 RVA: 0x00007CDD File Offset: 0x00005EDD
	// (set) Token: 0x06000161 RID: 353 RVA: 0x00007CE5 File Offset: 0x00005EE5
	public float torsoSize
	{
		get
		{
			return this._torsoSize;
		}
		set
		{
			if (this._torsoSize != value)
			{
				this._torsoSize = value;
				Action<float> onChangedTorsoSize = this.OnChangedTorsoSize;
				if (onChangedTorsoSize == null)
				{
					return;
				}
				onChangedTorsoSize(this._torsoSize);
			}
		}
	}

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000162 RID: 354 RVA: 0x00007D10 File Offset: 0x00005F10
	// (remove) Token: 0x06000163 RID: 355 RVA: 0x00007D48 File Offset: 0x00005F48
	public event Action<float> OnChangedTorsoSize;

	// Token: 0x06000164 RID: 356 RVA: 0x00007D7D File Offset: 0x00005F7D
	private void TryInvokeOnChangedTorsoSize()
	{
		Action<float> onChangedTorsoSize = this.OnChangedTorsoSize;
		if (onChangedTorsoSize == null)
		{
			return;
		}
		onChangedTorsoSize(this._torsoSize);
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000165 RID: 357 RVA: 0x00007D95 File Offset: 0x00005F95
	// (set) Token: 0x06000166 RID: 358 RVA: 0x00007D9D File Offset: 0x00005F9D
	public float armSize
	{
		get
		{
			return this._armSize;
		}
		set
		{
			if (this._armSize != value)
			{
				this._armSize = value;
				Action<float> onChangedArmSize = this.OnChangedArmSize;
				if (onChangedArmSize == null)
				{
					return;
				}
				onChangedArmSize(this._armSize);
			}
		}
	}

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06000167 RID: 359 RVA: 0x00007DC8 File Offset: 0x00005FC8
	// (remove) Token: 0x06000168 RID: 360 RVA: 0x00007E00 File Offset: 0x00006000
	public event Action<float> OnChangedArmSize;

	// Token: 0x06000169 RID: 361 RVA: 0x00007E35 File Offset: 0x00006035
	private void TryInvokeOnChangedArmSize()
	{
		Action<float> onChangedArmSize = this.OnChangedArmSize;
		if (onChangedArmSize == null)
		{
			return;
		}
		onChangedArmSize(this._armSize);
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600016A RID: 362 RVA: 0x00007E4D File Offset: 0x0000604D
	// (set) Token: 0x0600016B RID: 363 RVA: 0x00007E55 File Offset: 0x00006055
	public float handsSize
	{
		get
		{
			return this._handSize;
		}
		set
		{
			if (this._handSize != value)
			{
				this._handSize = value;
				Action<float> onChangedHandSize = this.OnChangedHandSize;
				if (onChangedHandSize == null)
				{
					return;
				}
				onChangedHandSize(this._handSize);
			}
		}
	}

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x0600016C RID: 364 RVA: 0x00007E80 File Offset: 0x00006080
	// (remove) Token: 0x0600016D RID: 365 RVA: 0x00007EB8 File Offset: 0x000060B8
	public event Action<float> OnChangedHandSize;

	// Token: 0x0600016E RID: 366 RVA: 0x00007EED File Offset: 0x000060ED
	private void TryInvokeOnChangedHandSize()
	{
		Action<float> onChangedHandSize = this.OnChangedHandSize;
		if (onChangedHandSize == null)
		{
			return;
		}
		onChangedHandSize(this._handSize);
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600016F RID: 367 RVA: 0x00007F05 File Offset: 0x00006105
	// (set) Token: 0x06000170 RID: 368 RVA: 0x00007F0D File Offset: 0x0000610D
	public float breastSize
	{
		get
		{
			return this._breastSize;
		}
		set
		{
			if (this._breastSize != value)
			{
				this._breastSize = value;
				Action<float> onChangedBreastSize = this.OnChangedBreastSize;
				if (onChangedBreastSize == null)
				{
					return;
				}
				onChangedBreastSize(this._breastSize);
			}
		}
	}

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x06000171 RID: 369 RVA: 0x00007F38 File Offset: 0x00006138
	// (remove) Token: 0x06000172 RID: 370 RVA: 0x00007F70 File Offset: 0x00006170
	public event Action<float> OnChangedBreastSize;

	// Token: 0x06000173 RID: 371 RVA: 0x00007FA5 File Offset: 0x000061A5
	private void TryInvokeOnChangedBreastSize()
	{
		Action<float> onChangedBreastSize = this.OnChangedBreastSize;
		if (onChangedBreastSize == null)
		{
			return;
		}
		onChangedBreastSize(this._breastSize);
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000174 RID: 372 RVA: 0x00007FBD File Offset: 0x000061BD
	// (set) Token: 0x06000175 RID: 373 RVA: 0x00007FC5 File Offset: 0x000061C5
	public float nippleSize
	{
		get
		{
			return this._nippleSize;
		}
		set
		{
			if (this._nippleSize != value)
			{
				this._nippleSize = value;
				Action<float> onChangedNippleSize = this.OnChangedNippleSize;
				if (onChangedNippleSize == null)
				{
					return;
				}
				onChangedNippleSize(this._nippleSize);
			}
		}
	}

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000176 RID: 374 RVA: 0x00007FF0 File Offset: 0x000061F0
	// (remove) Token: 0x06000177 RID: 375 RVA: 0x00008028 File Offset: 0x00006228
	public event Action<float> OnChangedNippleSize;

	// Token: 0x06000178 RID: 376 RVA: 0x0000805D File Offset: 0x0000625D
	private void TryInvokeOnChangedNippleSize()
	{
		Action<float> onChangedNippleSize = this.OnChangedNippleSize;
		if (onChangedNippleSize == null)
		{
			return;
		}
		onChangedNippleSize(this._nippleSize);
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000179 RID: 377 RVA: 0x00008075 File Offset: 0x00006275
	// (set) Token: 0x0600017A RID: 378 RVA: 0x0000807D File Offset: 0x0000627D
	public float stomachSize
	{
		get
		{
			return this._stomachSize;
		}
		set
		{
			if (this._stomachSize != value)
			{
				this._stomachSize = value;
				Action<float> onChangedStomachSize = this.OnChangedStomachSize;
				if (onChangedStomachSize == null)
				{
					return;
				}
				onChangedStomachSize(this._stomachSize);
			}
		}
	}

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x0600017B RID: 379 RVA: 0x000080A8 File Offset: 0x000062A8
	// (remove) Token: 0x0600017C RID: 380 RVA: 0x000080E0 File Offset: 0x000062E0
	public event Action<float> OnChangedStomachSize;

	// Token: 0x0600017D RID: 381 RVA: 0x00008115 File Offset: 0x00006315
	private void TryInvokeOnChangedStomachSize()
	{
		Action<float> onChangedStomachSize = this.OnChangedStomachSize;
		if (onChangedStomachSize == null)
		{
			return;
		}
		onChangedStomachSize(this._stomachSize);
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x0600017E RID: 382 RVA: 0x0000812D File Offset: 0x0000632D
	// (set) Token: 0x0600017F RID: 383 RVA: 0x00008135 File Offset: 0x00006335
	public float waistSize
	{
		get
		{
			return this._waistSize;
		}
		set
		{
			if (this._waistSize != value)
			{
				this._waistSize = value;
				Action<float> onChangedWaistSize = this.OnChangedWaistSize;
				if (onChangedWaistSize == null)
				{
					return;
				}
				onChangedWaistSize(this._waistSize);
			}
		}
	}

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x06000180 RID: 384 RVA: 0x00008160 File Offset: 0x00006360
	// (remove) Token: 0x06000181 RID: 385 RVA: 0x00008198 File Offset: 0x00006398
	public event Action<float> OnChangedWaistSize;

	// Token: 0x06000182 RID: 386 RVA: 0x000081CD File Offset: 0x000063CD
	private void TryInvokeOnChangedWaistSize()
	{
		Action<float> onChangedWaistSize = this.OnChangedWaistSize;
		if (onChangedWaistSize == null)
		{
			return;
		}
		onChangedWaistSize(this._waistSize);
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000183 RID: 387 RVA: 0x000081E5 File Offset: 0x000063E5
	// (set) Token: 0x06000184 RID: 388 RVA: 0x000081ED File Offset: 0x000063ED
	public float hipSize
	{
		get
		{
			return this._hipSize;
		}
		set
		{
			if (this._hipSize != value)
			{
				this._hipSize = value;
				Action<float> onChangedHipSize = this.OnChangedHipSize;
				if (onChangedHipSize == null)
				{
					return;
				}
				onChangedHipSize(this._hipSize);
			}
		}
	}

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06000185 RID: 389 RVA: 0x00008218 File Offset: 0x00006418
	// (remove) Token: 0x06000186 RID: 390 RVA: 0x00008250 File Offset: 0x00006450
	public event Action<float> OnChangedHipSize;

	// Token: 0x06000187 RID: 391 RVA: 0x00008285 File Offset: 0x00006485
	private void TryInvokeOnChangedHipSize()
	{
		Action<float> onChangedHipSize = this.OnChangedHipSize;
		if (onChangedHipSize == null)
		{
			return;
		}
		onChangedHipSize(this._hipSize);
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000188 RID: 392 RVA: 0x0000829D File Offset: 0x0000649D
	// (set) Token: 0x06000189 RID: 393 RVA: 0x000082A5 File Offset: 0x000064A5
	public float buttSize
	{
		get
		{
			return this._buttSize;
		}
		set
		{
			if (this._buttSize != value)
			{
				this._buttSize = value;
				Action<float> onChangedButtSize = this.OnChangedButtSize;
				if (onChangedButtSize == null)
				{
					return;
				}
				onChangedButtSize(this._buttSize);
			}
		}
	}

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x0600018A RID: 394 RVA: 0x000082D0 File Offset: 0x000064D0
	// (remove) Token: 0x0600018B RID: 395 RVA: 0x00008308 File Offset: 0x00006508
	public event Action<float> OnChangedButtSize;

	// Token: 0x0600018C RID: 396 RVA: 0x0000833D File Offset: 0x0000653D
	private void TryInvokeOnChangedButtSize()
	{
		Action<float> onChangedButtSize = this.OnChangedButtSize;
		if (onChangedButtSize == null)
		{
			return;
		}
		onChangedButtSize(this._buttSize);
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600018D RID: 397 RVA: 0x00008355 File Offset: 0x00006555
	// (set) Token: 0x0600018E RID: 398 RVA: 0x0000835D File Offset: 0x0000655D
	public float thighSize
	{
		get
		{
			return this._thighSize;
		}
		set
		{
			if (this._thighSize != value)
			{
				this._thighSize = value;
				Action<float> onChangedThighSize = this.OnChangedThighSize;
				if (onChangedThighSize == null)
				{
					return;
				}
				onChangedThighSize(this._thighSize);
			}
		}
	}

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x0600018F RID: 399 RVA: 0x00008388 File Offset: 0x00006588
	// (remove) Token: 0x06000190 RID: 400 RVA: 0x000083C0 File Offset: 0x000065C0
	public event Action<float> OnChangedThighSize;

	// Token: 0x06000191 RID: 401 RVA: 0x000083F5 File Offset: 0x000065F5
	private void TryInvokeOnChangedThighSize()
	{
		Action<float> onChangedThighSize = this.OnChangedThighSize;
		if (onChangedThighSize == null)
		{
			return;
		}
		onChangedThighSize(this._thighSize);
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000192 RID: 402 RVA: 0x0000840D File Offset: 0x0000660D
	// (set) Token: 0x06000193 RID: 403 RVA: 0x00008415 File Offset: 0x00006615
	public float footSize
	{
		get
		{
			return this._footSize;
		}
		set
		{
			if (this._footSize != value)
			{
				this._footSize = value;
				Action<float> onChangedFootSize = this.OnChangedFootSize;
				if (onChangedFootSize == null)
				{
					return;
				}
				onChangedFootSize(this._footSize);
			}
		}
	}

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06000194 RID: 404 RVA: 0x00008440 File Offset: 0x00006640
	// (remove) Token: 0x06000195 RID: 405 RVA: 0x00008478 File Offset: 0x00006678
	public event Action<float> OnChangedFootSize;

	// Token: 0x06000196 RID: 406 RVA: 0x000084AD File Offset: 0x000066AD
	private void TryInvokeOnChangedFootSize()
	{
		Action<float> onChangedFootSize = this.OnChangedFootSize;
		if (onChangedFootSize == null)
		{
			return;
		}
		onChangedFootSize(this._footSize);
	}

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06000197 RID: 407 RVA: 0x000084C8 File Offset: 0x000066C8
	// (remove) Token: 0x06000198 RID: 408 RVA: 0x00008500 File Offset: 0x00006700
	public event Action onValidate;

	// Token: 0x06000199 RID: 409 RVA: 0x00008535 File Offset: 0x00006735
	private void OnValidate()
	{
		Action action = this.onValidate;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00008547 File Offset: 0x00006747
	private void OnEnable()
	{
		Application.quitting += this.Reset;
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000855C File Offset: 0x0000675C
	private void Reset()
	{
		this.onValidate = null;
		this.OnChangedHeight = null;
		this.OnChangedHeadSize = null;
		this.OnChangedHeadShape = null;
		this.OnChangedTorsoSize = null;
		this.OnChangedArmSize = null;
		this.OnChangedHandSize = null;
		this.OnChangedBreastSize = null;
		this.OnChangedNippleSize = null;
		this.OnChangedStomachSize = null;
		this.OnChangedWaistSize = null;
		this.OnChangedHipSize = null;
		this.OnChangedButtSize = null;
		this.OnChangedThighSize = null;
		this.OnChangedFootSize = null;
	}

	// Token: 0x0600019C RID: 412 RVA: 0x000085D4 File Offset: 0x000067D4
	public void CopyFrom(CharacterPuppetConfig other)
	{
		this._partsByPartType = new Dictionary<StringSO, StringSO>(other._partsByPartType);
		this._height = other._height;
		this._headSize = other._headSize;
		this._headShape = other._headShape;
		this._torsoSize = other._torsoSize;
		this._armSize = other._armSize;
		this._handSize = other._handSize;
		this._breastSize = other._breastSize;
		this._nippleSize = other._nippleSize;
		this._stomachSize = other._stomachSize;
		this._waistSize = other._waistSize;
		this._hipSize = other._hipSize;
		this._buttSize = other._buttSize;
		this._thighSize = other._thighSize;
		this._footSize = other._footSize;
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000869C File Offset: 0x0000689C
	public void InitializePartDictionaryFromPartTypes(List<StringSO> partTypes)
	{
		if (this._partsByPartType == null)
		{
			this._partsByPartType = new Dictionary<StringSO, StringSO>();
		}
		else
		{
			this._partsByPartType.Clear();
		}
		foreach (StringSO stringSO in partTypes)
		{
			this._partsByPartType.Add(stringSO, null);
		}
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00008710 File Offset: 0x00006910
	public void InitializeColorDictionaryFromColorTypes(List<ListSO<StringSO>> listOfColorNameLists)
	{
		if (this._colorBySlotNameLists == null)
		{
			this._colorBySlotNameLists = new Dictionary<ListSO<StringSO>, Color>();
		}
		else
		{
			this._colorBySlotNameLists.Clear();
		}
		foreach (ListSO<StringSO> listSO in listOfColorNameLists)
		{
			this._colorBySlotNameLists.Add(listSO, Color.white);
		}
	}

	// Token: 0x04000172 RID: 370
	[SerializeField]
	private Dictionary<StringSO, StringSO> _partsByPartType = new Dictionary<StringSO, StringSO>();

	// Token: 0x04000173 RID: 371
	[SerializeField]
	private Dictionary<ListSO<StringSO>, Color> _colorBySlotNameLists = new Dictionary<ListSO<StringSO>, Color>();

	// Token: 0x04000174 RID: 372
	[SerializeField]
	[Range(0f, 1f)]
	private float _height = 0.5f;

	// Token: 0x04000176 RID: 374
	[SerializeField]
	[Range(0f, 1f)]
	private float _headSize = 0.5f;

	// Token: 0x04000178 RID: 376
	[SerializeField]
	[Range(0f, 1f)]
	private float _headShape = 0.5f;

	// Token: 0x0400017A RID: 378
	[SerializeField]
	[Range(0f, 1f)]
	private float _torsoSize = 0.5f;

	// Token: 0x0400017C RID: 380
	[SerializeField]
	[Range(0f, 1f)]
	private float _armSize = 0.5f;

	// Token: 0x0400017E RID: 382
	[SerializeField]
	[Range(0f, 1f)]
	private float _handSize = 0.5f;

	// Token: 0x04000180 RID: 384
	[SerializeField]
	[Range(0f, 1f)]
	private float _breastSize = 0.5f;

	// Token: 0x04000182 RID: 386
	[SerializeField]
	[Range(0f, 1f)]
	private float _nippleSize = 0.5f;

	// Token: 0x04000184 RID: 388
	[SerializeField]
	[Range(0f, 1f)]
	private float _stomachSize = 0.5f;

	// Token: 0x04000186 RID: 390
	[SerializeField]
	[Range(0f, 1f)]
	private float _waistSize = 0.5f;

	// Token: 0x04000188 RID: 392
	[HideInInspector]
	[SerializeField]
	[Range(0f, 1f)]
	private float _hipSize = 0.5f;

	// Token: 0x0400018A RID: 394
	[HideInInspector]
	[SerializeField]
	[Range(0f, 1f)]
	private float _buttSize = 0.5f;

	// Token: 0x0400018C RID: 396
	[SerializeField]
	[Range(0f, 1f)]
	private float _thighSize = 0.5f;

	// Token: 0x0400018E RID: 398
	[SerializeField]
	[Range(0f, 1f)]
	private float _footSize = 0.5f;
}
