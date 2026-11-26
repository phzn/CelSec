using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000153 RID: 339
public class Weapon : MonoBehaviour, ILoggable
{
	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060008F8 RID: 2296 RVA: 0x00025623 File Offset: 0x00023823
	// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0002562B File Offset: 0x0002382B
	public FloatRef bulletSpeed { get; private set; }

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060008FA RID: 2298 RVA: 0x00025634 File Offset: 0x00023834
	// (set) Token: 0x060008FB RID: 2299 RVA: 0x0002563C File Offset: 0x0002383C
	public FloatRef range { get; private set; }

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x060008FC RID: 2300 RVA: 0x00025645 File Offset: 0x00023845
	// (set) Token: 0x060008FD RID: 2301 RVA: 0x0002564D File Offset: 0x0002384D
	public FloatRef rpm { get; private set; }

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x060008FE RID: 2302 RVA: 0x00025656 File Offset: 0x00023856
	// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002565E File Offset: 0x0002385E
	public FloatRef projectileCount { get; private set; }

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000900 RID: 2304 RVA: 0x00025667 File Offset: 0x00023867
	// (set) Token: 0x06000901 RID: 2305 RVA: 0x0002566F File Offset: 0x0002386F
	public FloatRef damage { get; private set; }

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06000902 RID: 2306 RVA: 0x00025678 File Offset: 0x00023878
	// (set) Token: 0x06000903 RID: 2307 RVA: 0x00025680 File Offset: 0x00023880
	public FloatRef knockback { get; private set; }

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000904 RID: 2308 RVA: 0x00025689 File Offset: 0x00023889
	// (set) Token: 0x06000905 RID: 2309 RVA: 0x00025691 File Offset: 0x00023891
	public FloatRef penetrations { get; private set; }

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002569A File Offset: 0x0002389A
	// (set) Token: 0x06000907 RID: 2311 RVA: 0x000256A2 File Offset: 0x000238A2
	public FloatRef bounces { get; private set; }

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000908 RID: 2312 RVA: 0x000256AB File Offset: 0x000238AB
	// (set) Token: 0x06000909 RID: 2313 RVA: 0x000256B3 File Offset: 0x000238B3
	public FloatRef ammoCapacity { get; private set; }

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x0600090A RID: 2314 RVA: 0x000256BC File Offset: 0x000238BC
	// (set) Token: 0x0600090B RID: 2315 RVA: 0x000256C4 File Offset: 0x000238C4
	public FloatRef ammoPerReload { get; private set; }

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x0600090C RID: 2316 RVA: 0x000256CD File Offset: 0x000238CD
	// (set) Token: 0x0600090D RID: 2317 RVA: 0x000256D5 File Offset: 0x000238D5
	public FloatRef reloadTime { get; private set; }

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x0600090E RID: 2318 RVA: 0x000256DE File Offset: 0x000238DE
	// (set) Token: 0x0600090F RID: 2319 RVA: 0x000256E6 File Offset: 0x000238E6
	public FloatRef spreadMin { get; private set; }

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06000910 RID: 2320 RVA: 0x000256EF File Offset: 0x000238EF
	// (set) Token: 0x06000911 RID: 2321 RVA: 0x000256F7 File Offset: 0x000238F7
	public FloatRef spreadMax { get; private set; }

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000912 RID: 2322 RVA: 0x00025700 File Offset: 0x00023900
	// (set) Token: 0x06000913 RID: 2323 RVA: 0x00025708 File Offset: 0x00023908
	public FloatRef recoil { get; private set; }

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06000914 RID: 2324 RVA: 0x00025711 File Offset: 0x00023911
	// (set) Token: 0x06000915 RID: 2325 RVA: 0x00025719 File Offset: 0x00023919
	public FloatRef stagger { get; private set; }

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000916 RID: 2326 RVA: 0x00025722 File Offset: 0x00023922
	// (set) Token: 0x06000917 RID: 2327 RVA: 0x0002572A File Offset: 0x0002392A
	public FloatRef recoilFalloff { get; private set; }

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000918 RID: 2328 RVA: 0x00025733 File Offset: 0x00023933
	// (set) Token: 0x06000919 RID: 2329 RVA: 0x0002573B File Offset: 0x0002393B
	public FloatRef walkingRecoil { get; private set; }

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x0600091A RID: 2330 RVA: 0x00025744 File Offset: 0x00023944
	// (set) Token: 0x0600091B RID: 2331 RVA: 0x0002574C File Offset: 0x0002394C
	public StringRef weaponType { get; private set; }

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x0600091C RID: 2332 RVA: 0x00025755 File Offset: 0x00023955
	// (set) Token: 0x0600091D RID: 2333 RVA: 0x0002575D File Offset: 0x0002395D
	public Sprite icon { get; private set; }

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x0600091E RID: 2334 RVA: 0x00025766 File Offset: 0x00023966
	// (set) Token: 0x0600091F RID: 2335 RVA: 0x0002576E File Offset: 0x0002396E
	public FloatRef currentAmmo { get; private set; }

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000920 RID: 2336 RVA: 0x00025777 File Offset: 0x00023977
	// (set) Token: 0x06000921 RID: 2337 RVA: 0x0002577F File Offset: 0x0002397F
	public FloatRef reserveAmmoCurrent { get; private set; }

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06000922 RID: 2338 RVA: 0x00025788 File Offset: 0x00023988
	// (set) Token: 0x06000923 RID: 2339 RVA: 0x00025790 File Offset: 0x00023990
	public FloatRef reserveAmmoMax { get; private set; }

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06000924 RID: 2340 RVA: 0x00025799 File Offset: 0x00023999
	public bool canReload
	{
		get
		{
			return this.currentAmmo.value < this.ammoCapacity.value && (this.reserveAmmoCurrent.value > 0f || this._infiniteReserveAmmo) && !this.isCoolingDownForReload;
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06000925 RID: 2341 RVA: 0x000257D8 File Offset: 0x000239D8
	public bool canFire
	{
		get
		{
			return this.currentAmmo.value > 0f;
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06000926 RID: 2342 RVA: 0x000257EC File Offset: 0x000239EC
	public bool isAutomatic
	{
		get
		{
			return this._isAutomatic;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000927 RID: 2343 RVA: 0x000257F4 File Offset: 0x000239F4
	public bool isBurst
	{
		get
		{
			return this._burstCount > 1;
		}
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06000928 RID: 2344 RVA: 0x000257FF File Offset: 0x000239FF
	public bool infiniteReserveAmmo
	{
		get
		{
			return this._infiniteReserveAmmo;
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x00025807 File Offset: 0x00023A07
	public bool isCoolingDown
	{
		get
		{
			return Time.time - this._lastShotTime < this.timeBetweenShots;
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x0600092A RID: 2346 RVA: 0x0002581D File Offset: 0x00023A1D
	public bool isCoolingDownForReload
	{
		get
		{
			return this.ammoPerReload.value != this.ammoCapacity.value && Time.time - this._lastShotTime < this.timeBetweenShots * 3f;
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x00025853 File Offset: 0x00023A53
	private float timeBetweenShots
	{
		get
		{
			return 60f / this.rpm.value;
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x0600092C RID: 2348 RVA: 0x00025866 File Offset: 0x00023A66
	// (set) Token: 0x0600092D RID: 2349 RVA: 0x0002586E File Offset: 0x00023A6E
	public bool debugMessages { get; private set; }

	// Token: 0x0600092E RID: 2350 RVA: 0x00025877 File Offset: 0x00023A77
	public void Initialize(int currentAmmo)
	{
		this.currentAmmo.value = (float)currentAmmo;
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x00025886 File Offset: 0x00023A86
	private void Awake()
	{
		if (this._infiniteReserveAmmo)
		{
			this.reserveAmmoCurrent.value = 32767f;
		}
		this._lastShotTime = -this.timeBetweenShots;
		this.currentAmmo.value = (float)((int)this.ammoCapacity.value);
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x000258C5 File Offset: 0x00023AC5
	private void OnDisable()
	{
		this._triggerHeld = false;
		this._burstShotsRemaining = 0;
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x000258D5 File Offset: 0x00023AD5
	private void Update()
	{
		if (this._isAutomatic)
		{
			if (this._triggerHeld)
			{
				this.TryFire();
				return;
			}
		}
		else if (this._burstShotsRemaining > 0)
		{
			this.TryFire();
		}
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x00025900 File Offset: 0x00023B00
	public bool PullTrigger()
	{
		if (!this.isBurst)
		{
			if (!this._triggerHeld)
			{
				this.Log("Trigger pulled", "PullTrigger");
				this._triggerHeld = true;
			}
			return this.TryFire();
		}
		if (this._burstShotsRemaining > 0)
		{
			return this.TryFire();
		}
		if (this._triggerHeld || Time.time - this._lastShotTime < this._burstCooldown)
		{
			return false;
		}
		if (!this.TryFire())
		{
			return false;
		}
		this.Log("Trigger pulled", "PullTrigger");
		this._triggerHeld = true;
		this._burstShotsRemaining = this._burstCount - 1;
		return true;
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x00025999 File Offset: 0x00023B99
	public void ReleaseTrigger()
	{
		if (this._triggerHeld)
		{
			this.Log("Trigger released", "ReleaseTrigger");
		}
		this._triggerHeld = false;
		this._outOfAmmoNotified = false;
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x000259C1 File Offset: 0x00023BC1
	public void StartReload()
	{
		Event<Void> onReloadStart = this._OnReloadStart;
		if (onReloadStart == null)
		{
			return;
		}
		onReloadStart.Invoke();
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x000259D4 File Offset: 0x00023BD4
	public bool TryReload()
	{
		if (!this.canReload)
		{
			this.Log("Cannot start reload, aborting", "TryReload");
			return false;
		}
		float value = this.currentAmmo.value;
		int num = (int)this.ammoPerReload.value;
		if (!this._infiniteReserveAmmo)
		{
			num = Mathf.Min((int)this.reserveAmmoCurrent.value, (int)this.ammoPerReload.value);
		}
		this.currentAmmo.value = (float)Mathf.Min((int)this.currentAmmo.value + num, (int)this.ammoCapacity.value);
		if (!this._infiniteReserveAmmo)
		{
			float num2 = (float)((int)this.currentAmmo.value) - value;
			this.reserveAmmoCurrent.value -= num2;
		}
		Event<Void> onReloadDone = this._OnReloadDone;
		if (onReloadDone != null)
		{
			onReloadDone.Invoke();
		}
		return true;
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x00025AA4 File Offset: 0x00023CA4
	private bool TryFire()
	{
		this.Log("Attempting to fire", "TryFire");
		if (this.currentAmmo.value <= 0f)
		{
			this._burstShotsRemaining = 0;
			if (!this._outOfAmmoNotified)
			{
				this.Log("No ammo remaining, notifying once", "TryFire");
				Event<Void> onFireFailedNoAmmo = this._OnFireFailedNoAmmo;
				if (onFireFailedNoAmmo != null)
				{
					onFireFailedNoAmmo.Invoke();
				}
				this._outOfAmmoNotified = true;
			}
			return false;
		}
		if (this.isCoolingDown)
		{
			this.Log(string.Format("Still cooling down from last shot, aborting. Time remaining: {0}", this.timeBetweenShots - (Time.time - this._lastShotTime)), "TryFire");
			return false;
		}
		this._lastShotTime = Time.time;
		FloatRef currentAmmo = this.currentAmmo;
		float value = currentAmmo.value;
		currentAmmo.value = value - 1f;
		if (this.isBurst && this._burstShotsRemaining > 0)
		{
			this._burstShotsRemaining--;
		}
		Event<Void> onFire = this._OnFire;
		if (onFire != null)
		{
			onFire.Invoke();
		}
		this.Log(string.Format("Fired. Ammo remaining: {0}", this.currentAmmo), "TryFire");
		int num = 0;
		while ((float)num < this.projectileCount.value)
		{
			Bullet component = Object.Instantiate<GameObject>(this._bulletPrefab, this._muzzlePosition.position, this._muzzlePosition.rotation).GetComponent<Bullet>();
			float num2 = Mathf.Lerp(this.spreadMin.value, this.spreadMax.value, this._currentPlayerRecoil.value);
			Vector2 vector = Random.insideUnitCircle * num2;
			Vector2 vector2 = this._muzzlePosition.right + vector;
			vector2.Normalize();
			component.Initialize(vector2 * this.bulletSpeed.value, (int)this.damage.value, (int)this.penetrations.value, (int)this.bounces.value, this.range.value, this.knockback.value, this._team);
			num++;
		}
		return true;
	}

	// Token: 0x04000797 RID: 1943
	[SerializeField]
	private bool _isAutomatic;

	// Token: 0x04000798 RID: 1944
	[Tooltip("Shots fired per trigger pull. 0 or 1 disables burst fire depending on _isAutomatic; greater than 1 fires a burst.")]
	[SerializeField]
	[Min(0f)]
	private int _burstCount;

	// Token: 0x04000799 RID: 1945
	[Tooltip("Seconds to wait after a burst finishes before another burst can start.")]
	[SerializeField]
	[Min(0f)]
	private float _burstCooldown;

	// Token: 0x0400079A RID: 1946
	[SerializeField]
	private FloatRef _currentPlayerRecoil;

	// Token: 0x0400079B RID: 1947
	[SerializeField]
	private bool _infiniteReserveAmmo;

	// Token: 0x0400079C RID: 1948
	[SerializeField]
	private Team _team = Team.Player;

	// Token: 0x040007A1 RID: 1953
	[SerializeField]
	private Transform _muzzlePosition;

	// Token: 0x040007A2 RID: 1954
	[SerializeField]
	private GameObject _bulletPrefab;

	// Token: 0x040007A3 RID: 1955
	[SerializeField]
	private Event<Void> _OnFire;

	// Token: 0x040007A4 RID: 1956
	[SerializeField]
	private Event<Void> _OnFireFailedNoAmmo;

	// Token: 0x040007A5 RID: 1957
	[SerializeField]
	private Event<Void> _OnReloadStart;

	// Token: 0x040007A6 RID: 1958
	[SerializeField]
	private Event<Void> _OnReloadDone;

	// Token: 0x040007A7 RID: 1959
	private bool _triggerHeld;

	// Token: 0x040007A8 RID: 1960
	private int _burstShotsRemaining;

	// Token: 0x040007A9 RID: 1961
	private float _lastShotTime;

	// Token: 0x040007AA RID: 1962
	private bool _outOfAmmoNotified;
}
