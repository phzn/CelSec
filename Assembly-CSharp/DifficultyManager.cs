using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
[DefaultExecutionOrder(-999999)]
public sealed class DifficultyManager : MonoBehaviour
{
	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000280 RID: 640 RVA: 0x0000DD75 File Offset: 0x0000BF75
	// (set) Token: 0x06000281 RID: 641 RVA: 0x0000DD7C File Offset: 0x0000BF7C
	public static DifficultyManager Instance { get; private set; }

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000282 RID: 642 RVA: 0x0000DD84 File Offset: 0x0000BF84
	public static bool IsHard
	{
		get
		{
			return DifficultyManager.Instance != null && DifficultyManager.Instance.Current == DifficultyMode.Hard;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x06000283 RID: 643 RVA: 0x0000DDA2 File Offset: 0x0000BFA2
	public static DifficultyProfile Tuning
	{
		get
		{
			if (!(DifficultyManager.Instance != null))
			{
				return null;
			}
			return DifficultyManager.Instance._profile;
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000284 RID: 644 RVA: 0x0000DDBD File Offset: 0x0000BFBD
	// (set) Token: 0x06000285 RID: 645 RVA: 0x0000DDC5 File Offset: 0x0000BFC5
	public DifficultyMode Current { get; private set; }

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x06000286 RID: 646 RVA: 0x0000DDCE File Offset: 0x0000BFCE
	// (set) Token: 0x06000287 RID: 647 RVA: 0x0000DDD6 File Offset: 0x0000BFD6
	public bool RunStarted { get; private set; }

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000288 RID: 648 RVA: 0x0000DDDF File Offset: 0x0000BFDF
	// (set) Token: 0x06000289 RID: 649 RVA: 0x0000DDE7 File Offset: 0x0000BFE7
	public bool StartedOnHard { get; private set; }

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x0600028A RID: 650 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
	// (set) Token: 0x0600028B RID: 651 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
	public bool Violated { get; private set; }

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x0600028C RID: 652 RVA: 0x0000DE01 File Offset: 0x0000C001
	// (set) Token: 0x0600028D RID: 653 RVA: 0x0000DE09 File Offset: 0x0000C009
	public bool Completed { get; private set; }

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x0600028E RID: 654 RVA: 0x0000DE12 File Offset: 0x0000C012
	public bool HasSave
	{
		get
		{
			return this._save != null && this._save.SaveFileExists;
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x0600028F RID: 655 RVA: 0x0000DE2F File Offset: 0x0000C02F
	public bool Eligible
	{
		get
		{
			return this.RunStarted && this.StartedOnHard && !this.Violated && this.Current == DifficultyMode.Hard;
		}
	}

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000290 RID: 656 RVA: 0x0000DE54 File Offset: 0x0000C054
	// (remove) Token: 0x06000291 RID: 657 RVA: 0x0000DE8C File Offset: 0x0000C08C
	public event Action Changed;

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000292 RID: 658 RVA: 0x0000DEC1 File Offset: 0x0000C0C1
	// (set) Token: 0x06000293 RID: 659 RVA: 0x0000DEC9 File Offset: 0x0000C0C9
	public string LastError { get; private set; }

	// Token: 0x06000294 RID: 660 RVA: 0x0000DED2 File Offset: 0x0000C0D2
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		DifficultyManager.Instance = null;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000DEDA File Offset: 0x0000C0DA
	private void Awake()
	{
		DifficultyManager.Instance = this;
		this.Load();
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	private void OnDestroy()
	{
		if (DifficultyManager.Instance == this)
		{
			DifficultyManager.Instance = null;
		}
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000DF00 File Offset: 0x0000C100
	private void Load()
	{
		this.Current = DifficultyMode.Normal;
		this.RunStarted = (this.StartedOnHard = (this.Violated = (this.Completed = false)));
		if (this._save == null)
		{
			return;
		}
		try
		{
			int @int = this._save.GetInt("Difficulty_Version", 0);
			int int2 = this._save.GetInt("Difficulty_Current", 0);
			this.Completed = this._save.GetBool("Difficulty_CompletedOnHard", false);
			if (this._save.HasDifficultyMetadata && @int == 1 && (int2 == 0 || int2 == 1))
			{
				this.Current = (DifficultyMode)int2;
				this.RunStarted = this._save.GetBool("Difficulty_RunStarted", false);
				this.StartedOnHard = this._save.GetBool("Difficulty_StartedOnHard", false);
				this.Violated = this._save.GetBool("Difficulty_HardRunViolated", false);
			}
		}
		catch (Exception ex)
		{
			this.Current = DifficultyMode.Normal;
			this.RunStarted = (this.StartedOnHard = (this.Violated = false));
			this.LastError = "Could not read difficulty metadata. " + ex.Message;
			Debug.LogWarning(this.LastError, this);
		}
	}

	// Token: 0x06000298 RID: 664 RVA: 0x0000E048 File Offset: 0x0000C248
	public bool BeginNewRun(DifficultyMode mode)
	{
		if (this.HasSave)
		{
			this.LastError = "A saved playthrough already exists. Continue it instead.";
			return false;
		}
		return this.Commit(mode, true, mode == DifficultyMode.Hard, false, false, true);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0000E06E File Offset: 0x0000C26E
	public bool RequiresLeaveConfirmation(DifficultyMode mode)
	{
		return mode != this.Current && this.Eligible && mode != DifficultyMode.Hard;
	}

	// Token: 0x0600029A RID: 666 RVA: 0x0000E08C File Offset: 0x0000C28C
	public bool ChangeMode(DifficultyMode mode, bool confirmedLeaveHard = false)
	{
		if (mode == this.Current)
		{
			return true;
		}
		if (!this.HasSave)
		{
			this.LastError = "Start a new playthrough before changing difficulty.";
			return false;
		}
		return (!this.RequiresLeaveConfirmation(mode) || confirmedLeaveHard) && this.Commit(mode, this.RunStarted, this.StartedOnHard, this.Violated || (this.Eligible && mode != DifficultyMode.Hard), this.Completed, false);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000E0FE File Offset: 0x0000C2FE
	public bool RecordCompletion()
	{
		return !this.Eligible || this.Completed || this.Commit(this.Current, this.RunStarted, this.StartedOnHard, this.Violated, true, false);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0000E134 File Offset: 0x0000C334
	private bool Commit(DifficultyMode mode, bool started, bool startedHard, bool violated, bool completed, bool create)
	{
		if (mode != DifficultyMode.Normal && mode != DifficultyMode.Hard)
		{
			return false;
		}
		string text;
		if (!this._save.CommitDifficultyMetadata((int)mode, started, startedHard, violated, completed, create, out text))
		{
			this.LastError = text;
			return false;
		}
		this.Current = mode;
		this.RunStarted = started;
		this.StartedOnHard = startedHard;
		this.Violated = violated;
		this.Completed = completed;
		this.LastError = null;
		Action changed = this.Changed;
		if (changed != null)
		{
			changed();
		}
		return true;
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x0600029D RID: 669 RVA: 0x0000E1A9 File Offset: 0x0000C3A9
	public string Status
	{
		get
		{
			if (this.Completed)
			{
				return "Hard run: completed";
			}
			if (!this.Eligible)
			{
				return "Hard run: not eligible";
			}
			return "Hard run: eligible";
		}
	}

	// Token: 0x04000241 RID: 577
	[SerializeField]
	private SaveSO _save;

	// Token: 0x04000242 RID: 578
	[SerializeField]
	private DifficultyProfile _profile;
}
