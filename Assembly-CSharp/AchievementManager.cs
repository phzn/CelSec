using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using StatusEffects;
using Steamworks;
using Steamworks.Data;
using UnityEngine;
using UnityEngine.SceneManagement;
using WorkflowSO;

// Token: 0x0200000D RID: 13
public class AchievementManager : MonoBehaviour, ILoggable
{
	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000028 RID: 40 RVA: 0x00002798 File Offset: 0x00000998
	// (set) Token: 0x06000029 RID: 41 RVA: 0x0000279F File Offset: 0x0000099F
	public static AchievementManager Instance { get; private set; }

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600002A RID: 42 RVA: 0x000027A7 File Offset: 0x000009A7
	// (set) Token: 0x0600002B RID: 43 RVA: 0x000027AF File Offset: 0x000009AF
	public bool debugMessages { get; private set; }

	// Token: 0x0600002C RID: 44 RVA: 0x000027B8 File Offset: 0x000009B8
	private void Awake()
	{
		if (AchievementManager.Instance != null && AchievementManager.Instance != this)
		{
			this.Log("Duplicate AchievementManager found, destroying this instance.", "Awake");
			Object.Destroy(this);
			return;
		}
		AchievementManager.Instance = this;
		this.Log("Became the active AchievementManager instance.", "Awake");
		if (SteamClient.IsValid)
		{
			this.Log("Steam is valid; achievements are enabled.", "Awake");
			return;
		}
		this.Log("Steam is not valid; achievements are disabled for this build.", "Awake");
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00002834 File Offset: 0x00000A34
	private void OnDestroy()
	{
		if (AchievementManager.Instance == this)
		{
			AchievementManager.Instance = null;
			this.Log("Cleared the active AchievementManager instance.", "OnDestroy");
			return;
		}
		this.Log("Was not the active instance; leaving the singleton untouched.", "OnDestroy");
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0000286A File Offset: 0x00000A6A
	private void OnEnable()
	{
		this.Log("Starting delayed collection subscription.", "OnEnable");
		this._subscribeHandle = Timing.RunCoroutine(this._SubscribeCollectionsDelayed().CancelWith(base.gameObject));
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00002898 File Offset: 0x00000A98
	private void OnDisable()
	{
		Timing.KillCoroutines(this._subscribeHandle);
		if (!this._listsSubscribed)
		{
			this.Log("Collections were not subscribed; nothing to unsubscribe.", "OnDisable");
			return;
		}
		this._ownedEquipables.OnChange_Unregister(new Action<ListSO<Equipable>>(this.HandleOwnedEquipablesChanged));
		this._ownedWeapons.OnAdd_Unregister(new Action<Weapon>(this.HandleWeaponAdded));
		this._listsSubscribed = false;
		this.Log("Unsubscribed from owned equipables and weapons collections.", "OnDisable");
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0000290F File Offset: 0x00000B0F
	private IEnumerator<float> _SubscribeCollectionsDelayed()
	{
		yield return Timing.WaitForSeconds(4f);
		if (this._listsSubscribed)
		{
			this.Log("Collections already subscribed; skipping.", "_SubscribeCollectionsDelayed");
			yield break;
		}
		this._ownedEquipables.OnChange_Register(new Action<ListSO<Equipable>>(this.HandleOwnedEquipablesChanged));
		this._ownedWeapons.OnAdd_Register(new Action<Weapon>(this.HandleWeaponAdded));
		this._listsSubscribed = true;
		this.Log("Subscribed to owned equipables and weapons collections.", "_SubscribeCollectionsDelayed");
		yield break;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00002920 File Offset: 0x00000B20
	private void RetryHardCompletion()
	{
		DifficultyManager instance = DifficultyManager.Instance;
		if (instance == null)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name == "Elevator" && instance.Eligible && !instance.Completed)
		{
			instance.RecordCompletion();
		}
		if (!instance.Completed || !SteamClient.IsValid || this._hardSteamConfirmed)
		{
			return;
		}
		this.TryUnlock("ACH_19");
		IEnumerable<Achievement> achievements = SteamUserStats.Achievements;
		bool flag;
		if (achievements == null)
		{
			flag = false;
		}
		else
		{
			flag = achievements.Any<Achievement>((Achievement a) => a.Identifier == "ACH_19" && a.State);
		}
		this._hardSteamConfirmed = flag;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x000029C8 File Offset: 0x00000BC8
	private void Update()
	{
		if (Time.unscaledTime >= this._nextHardRetry)
		{
			this._nextHardRetry = Time.unscaledTime + 5f;
			this.SafeRun(new Action(this.RetryHardCompletion));
		}
		if (this._cumflationEffects.Count == 0 || this._lactationEffects.Count == 0)
		{
			return;
		}
		if (!this.AnyRelevantEffectActive())
		{
			this._cumflationLactationLoggedLocked = false;
			return;
		}
		this.SafeRun(new Action(this.CheckMaxedCumflationLactation));
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002A44 File Offset: 0x00000C44
	private bool AnyRelevantEffectActive()
	{
		foreach (StatusEffectHaver.EffectAndDuration effectAndDuration in this._playerStatusEffects.value)
		{
			if (this._cumflationEffects.Contains(effectAndDuration.effect) || this._lactationEffects.Contains(effectAndDuration.effect))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00002AC4 File Offset: 0x00000CC4
	private void Start()
	{
		this.SafeRun(new Action(this.RetryHardCompletion));
		if (SceneManager.GetActiveScene().name != "Elevator")
		{
			this.Log("Scene '" + SceneManager.GetActiveScene().name + "' is not 'Elevator'; skipping end-of-run checks.", "Start");
			return;
		}
		this.Log("Elevator scene loaded, clearing game", "Start");
		this.SafeRun(delegate
		{
			this.TryUnlock("ACH_12");
		});
		this.SafeRun(new Action(this.CheckPistolOnlyRun));
		this.SafeRun(new Action(this.CheckVirginRun));
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00002B6A File Offset: 0x00000D6A
	public void HandleWormBossDeath()
	{
		this.SafeRun(delegate
		{
			this.Log("Worm boss died.", "HandleWormBossDeath");
			this.TryUnlock("ACH_2");
		});
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002B7E File Offset: 0x00000D7E
	public void HandleSurrenderEnd()
	{
		this.SafeRun(delegate
		{
			this.Log("Surrender ended.", "HandleSurrenderEnd");
			this.TryUnlock("ACH_10");
		});
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002B94 File Offset: 0x00000D94
	public void HandleStatusEffectAdded(StatusEffect effect)
	{
		this.SafeRun(delegate
		{
			this.Log("Status effect added: '" + effect.name + "'.", "HandleStatusEffectAdded");
			if (effect == this._hypnoGogglesEffect)
			{
				this.TryUnlock("ACH_5");
				return;
			}
			this.Log("'" + effect.name + "' is not the hypno goggles effect.", "HandleStatusEffectAdded");
		});
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00002BC8 File Offset: 0x00000DC8
	public void HandleBirthEnd(Entity child)
	{
		this.SafeRun(delegate
		{
			this.AddBirth();
			if (child == null || child.id == null)
			{
				this.Log("Birth ended without a valid child entity; counted the birth but did not record a type.", "HandleBirthEnd");
				return;
			}
			this.Log("Birth ended for child '" + child.name + "'.", "HandleBirthEnd");
			this._save.SetInt("Birthed_" + child.id.value, 1);
			this.CheckBirthAllEnemies();
		});
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00002BFB File Offset: 0x00000DFB
	public void HandlePlayerRapeStart(Entity _)
	{
		this.SafeRun(delegate
		{
			this.Log("Player was grabbed; marking the virgin run as violated.", "HandlePlayerRapeStart");
			this._save.SetBool("VirginRun_Violated", true);
		});
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00002C0F File Offset: 0x00000E0F
	public void HandleEnemyDeath()
	{
		this.SafeRun(delegate
		{
			this.Log("Enemy died.", "HandleEnemyDeath");
			this.AddSteamStat("stat_kills", 1, 1000, "ACH_14");
		});
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002C23 File Offset: 0x00000E23
	public void HandleWeaponFired()
	{
		this.SafeRun(delegate
		{
			this.Log("Weapon fired.", "HandleWeaponFired");
			this.AddSteamStat("stat_bullets_fired", 1, 30000, "ACH_15");
		});
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00002C37 File Offset: 0x00000E37
	public void HandleCriticalKill()
	{
		this.SafeRun(delegate
		{
			this.Log("Enemy killed by a critical hit.", "HandleCriticalKill");
			this.AddSteamStat("stat_crit_kills", 1, 250, "ACH_16");
		});
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00002C4B File Offset: 0x00000E4B
	public void HandlePlayerCreampied()
	{
		this.SafeRun(delegate
		{
			this.Log("Player was creampied.", "HandlePlayerCreampied");
			this.AddSteamStat("stat_finishes", 1, 1000, "ACH_18");
		});
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00002C5F File Offset: 0x00000E5F
	public void CheckGallery()
	{
		this.SafeRun(delegate
		{
			this.Log("Checking gallery completion.", "CheckGallery");
			this.CheckGalleryInternal();
		});
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00002C73 File Offset: 0x00000E73
	private void HandleOwnedEquipablesChanged(ListSO<Equipable> _)
	{
		this.SafeRun(delegate
		{
			this.Log("Owned equipables changed.", "HandleOwnedEquipablesChanged");
			this.CheckAllClothesInternal();
		});
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00002C87 File Offset: 0x00000E87
	private void HandleWeaponAdded(Weapon _)
	{
		this.SafeRun(delegate
		{
			this.Log("Weapon added.", "HandleWeaponAdded");
			this.CheckAllGunsInternal();
		});
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00002C9C File Offset: 0x00000E9C
	public void TryUnlock(string steamApiName)
	{
		this.Log("Looking up achievement '" + steamApiName + "'.", "TryUnlock");
		AchievementSO achievementSO = this._achievements.FirstOrDefault<AchievementSO>((AchievementSO a) => a.steamApiName == steamApiName);
		if (achievementSO == null)
		{
			this.LogWarning("No AchievementSO found for '" + steamApiName + "'.", "TryUnlock");
			return;
		}
		this.TryUnlock(achievementSO);
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00002D20 File Offset: 0x00000F20
	public void TryUnlock(AchievementSO achievement)
	{
		try
		{
			if (!SteamClient.IsValid)
			{
				this.Log("Steam is not valid, skipping unlock of " + achievement.steamApiName, "TryUnlock");
			}
			else
			{
				IEnumerable<Achievement> achievements = SteamUserStats.Achievements;
				if (achievements == null)
				{
					this.Log("Steam achievements are not available yet", "TryUnlock");
				}
				else
				{
					Achievement achievement2 = achievements.FirstOrDefault<Achievement>((Achievement a) => a.Identifier == achievement.steamApiName);
					if (string.IsNullOrEmpty(achievement2.Identifier))
					{
						this.LogWarning("Steam achievement '" + achievement.steamApiName + "' was not found.", "TryUnlock");
					}
					else if (achievement2.State)
					{
						this.Log("Achievement '" + achievement.steamApiName + "' is already unlocked.", "TryUnlock");
					}
					else
					{
						this.Log("Unlocking " + achievement.steamApiName, "TryUnlock");
						achievement2.Trigger(true);
						SteamUserStats.StoreStats();
					}
				}
			}
		}
		catch (Exception ex)
		{
			this.LogError("Failed to unlock '" + achievement.steamApiName + "': " + ex.Message, "TryUnlock");
			Debug.LogException(ex, this);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00002E78 File Offset: 0x00001078
	private void AddBirth()
	{
		this.AddSteamStat("stat_births", 1, 100, "ACH_13");
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002E90 File Offset: 0x00001090
	private void AddSteamStat(string statName, int amount, int threshold, string achievementName)
	{
		try
		{
			if (!SteamClient.IsValid)
			{
				this.Log("Steam is not valid; not adding to '" + statName + "'.", "AddSteamStat");
			}
			else
			{
				SteamUserStats.AddStat(statName, amount);
				int statInt = SteamUserStats.GetStatInt(statName);
				this.Log(string.Format("Stat '{0}' is now {1}.", statName, statInt), "AddSteamStat");
				if (statInt >= threshold)
				{
					this.TryUnlock(achievementName);
				}
				else
				{
					this.Log(string.Format("Stat '{0}' is below {1}; '{2}' stays locked.", statName, threshold, achievementName), "AddSteamStat");
				}
			}
		}
		catch (Exception ex)
		{
			this.LogError("Failed to add to stat '" + statName + "': " + ex.Message, "AddSteamStat");
			Debug.LogException(ex, this);
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00002F58 File Offset: 0x00001158
	private void CheckMaxedCumflationLactation()
	{
		if (this._playerStatusEffects.value.Where<StatusEffectHaver.EffectAndDuration>((StatusEffectHaver.EffectAndDuration effectAndDuration) => this._cumflationEffects.Contains(effectAndDuration.effect) || this._lactationEffects.Contains(effectAndDuration.effect)).ToList<StatusEffectHaver.EffectAndDuration>().Count == 0)
		{
			this._cumflationLactationLoggedLocked = false;
			return;
		}
		bool flag = this._cumflationEffects.All<StatusEffect>(new Func<StatusEffect, bool>(this.IsEffectMaxed));
		bool flag2 = this._lactationEffects.All<StatusEffect>(new Func<StatusEffect, bool>(this.IsEffectMaxed));
		if (flag && flag2)
		{
			this.Log("Cumflation and lactation are both maxed.", "CheckMaxedCumflationLactation");
			this.TryUnlock("ACH_17");
			return;
		}
		if (!this._cumflationLactationLoggedLocked)
		{
			this.Log(string.Format("Cumflation/lactation not maxed yet (cumflation: {0}, lactation: {1}).", flag, flag2), "CheckMaxedCumflationLactation");
			this._cumflationLactationLoggedLocked = true;
		}
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00003018 File Offset: 0x00001218
	private bool IsEffectMaxed(StatusEffect effect)
	{
		return this._playerStatusEffects.value.Any<StatusEffectHaver.EffectAndDuration>((StatusEffectHaver.EffectAndDuration effectAndDuration) => effectAndDuration.effect == effect && effectAndDuration.maxDuration > 0f && effectAndDuration.remainingDuration >= effectAndDuration.maxDuration - 0.1f);
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00003050 File Offset: 0x00001250
	private void CheckAllClothesInternal()
	{
		List<EquipablePart> list = this._allEquipables.value.OfType<EquipablePart>().ToList<EquipablePart>();
		if (list.Count == 0)
		{
			this.Log("No clothing parts configured; skipping clothes check.", "CheckAllClothesInternal");
			return;
		}
		List<EquipablePart> list2 = list.Where<EquipablePart>((EquipablePart part) => !this._ownedEquipables.value.Contains(part)).ToList<EquipablePart>();
		if (list2.Count == 0)
		{
			this.TryUnlock("ACH_1");
			return;
		}
		this.Log(string.Format("Missing {0}/{1} clothing parts.", list2.Count, list.Count), "CheckAllClothesInternal");
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000030E4 File Offset: 0x000012E4
	private void CheckAllGunsInternal()
	{
		List<string> list = (from go in this._allWeapons.value
			select go.GetComponentInChildren<Entity>(true) into entity
			where entity.id != null
			select entity.id.value into id
			where !string.IsNullOrEmpty(id2)
			select id).Distinct<string>().ToList<string>();
		if (list.Count == 0)
		{
			this.Log("No weapon ids configured; skipping guns check.", "CheckAllGunsInternal");
			return;
		}
		HashSet<string> ownedIds = (from id in this._ownedWeapons.value.Where<Weapon>((Weapon weapon) => weapon != null).Select<Weapon, string>(delegate(Weapon weapon)
			{
				StringSO id2 = weapon.Entity().id;
				if (id2 == null)
				{
					return null;
				}
				return id2.value;
			})
			where !string.IsNullOrEmpty(id)
			select id).ToHashSet<string>();
		List<string> list2 = list.Where<string>((string id) => !ownedIds.Contains(id)).ToList<string>();
		if (list2.Count == 0)
		{
			this.TryUnlock("ACH_11");
			return;
		}
		this.Log(string.Format("Missing {0}/{1} weapons: {2}", list2.Count, list.Count, string.Join(", ", list2)), "CheckAllGunsInternal");
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0000329C File Offset: 0x0000149C
	private void CheckGalleryInternal()
	{
		if (this._allGalleryEntityTags.Count == 0)
		{
			this.Log("No gallery entity tags configured; skipping gallery check.", "CheckGalleryInternal");
			return;
		}
		List<StringSO> list = this._allGalleryEntityTags.Where<StringSO>((StringSO tag) => this._save.GetInt("Unlocked_" + tag.value, 0) != 1).ToList<StringSO>();
		if (list.Count == 0)
		{
			this.TryUnlock("ACH_3");
			return;
		}
		this.Log(string.Format("Gallery has {0}/{1} locked entries.", list.Count, this._allGalleryEntityTags.Count), "CheckGalleryInternal");
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00003328 File Offset: 0x00001528
	private void CheckBirthAllEnemies()
	{
		if (this._birthableEnemyPrefabs.Count == 0)
		{
			this.Log("No birthable enemy prefabs configured; skipping birth check.", "CheckBirthAllEnemies");
			return;
		}
		List<string> list = (from prefab in this._birthableEnemyPrefabs
			select prefab.GetComponentInChildren<Entity>(true) into entity
			where entity.id != null
			select entity.id.value into id
			where !string.IsNullOrEmpty(id)
			select id).Distinct<string>().ToList<string>();
		if (list.Count == 0)
		{
			this.Log("No birthable enemy ids found; skipping birth check.", "CheckBirthAllEnemies");
			return;
		}
		List<string> list2 = list.Where<string>((string id) => this._save.GetInt("Birthed_" + id, 0) != 1).ToList<string>();
		if (list2.Count == 0)
		{
			this.TryUnlock("ACH_4");
			return;
		}
		this.Log(string.Format("Birthed {0}/{1} enemy types.", list.Count - list2.Count, list.Count), "CheckBirthAllEnemies");
	}

	// Token: 0x0600004B RID: 75 RVA: 0x0000346C File Offset: 0x0000166C
	private void CheckPistolOnlyRun()
	{
		List<Weapon> list = this._ownedWeapons.value.Where<Weapon>((Weapon weapon) => weapon != null).ToList<Weapon>();
		if (list.Count == 0)
		{
			this.Log("No owned weapons; skipping pistol-only check.", "CheckPistolOnlyRun");
			return;
		}
		List<Weapon> list2 = list.Where<Weapon>(delegate(Weapon weapon)
		{
			StringSO id = weapon.Entity().id;
			return ((id != null) ? id.value : null) != "Starter";
		}).ToList<Weapon>();
		if (list2.Count == 0)
		{
			this.TryUnlock("ACH_8");
			return;
		}
		this.Log(string.Format("Pistol-only run failed: {0} non-starter weapon(s) owned.", list2.Count), "CheckPistolOnlyRun");
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00003526 File Offset: 0x00001726
	private void CheckVirginRun()
	{
		if (this._save.GetBool("VirginRun_Violated", false))
		{
			this.Log("Virgin run failed: the player was grabbed.", "CheckVirginRun");
			return;
		}
		this.TryUnlock("ACH_9");
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00003558 File Offset: 0x00001758
	private void SafeRun(Action action)
	{
		try
		{
			if (action != null)
			{
				action();
			}
		}
		catch (Exception ex)
		{
			this.LogError("Achievement handler threw: " + ex.Message, "SafeRun");
			Debug.LogException(ex, this);
		}
	}

	// Token: 0x04000026 RID: 38
	public const string ACH_COLLECT_ALL_CLOTHES = "ACH_1";

	// Token: 0x04000027 RID: 39
	public const string ACH_DEFEAT_WORM_BOSS = "ACH_2";

	// Token: 0x04000028 RID: 40
	public const string ACH_CLEAR_GALLERY = "ACH_3";

	// Token: 0x04000029 RID: 41
	public const string ACH_BIRTH_ALL_ENEMIES = "ACH_4";

	// Token: 0x0400002A RID: 42
	public const string ACH_EQUIP_HYPNO_MASK = "ACH_5";

	// Token: 0x0400002B RID: 43
	public const string ACH_CLEAR_SECTOR_A = "ACH_6";

	// Token: 0x0400002C RID: 44
	public const string ACH_CLEAR_SECTOR_B = "ACH_7";

	// Token: 0x0400002D RID: 45
	public const string ACH_PISTOL_ONLY_RUN = "ACH_8";

	// Token: 0x0400002E RID: 46
	public const string ACH_VIRGIN_RUN = "ACH_9";

	// Token: 0x0400002F RID: 47
	public const string ACH_FIRST_DEFEAT = "ACH_10";

	// Token: 0x04000030 RID: 48
	public const string ACH_COLLECT_ALL_GUNS = "ACH_11";

	// Token: 0x04000031 RID: 49
	public const string ACH_CLEAR_GAME = "ACH_12";

	// Token: 0x04000032 RID: 50
	public const string ACH_BIRTH_100_TIMES = "ACH_13";

	// Token: 0x04000033 RID: 51
	public const string ACH_KILL_1000_ENEMIES = "ACH_14";

	// Token: 0x04000034 RID: 52
	public const string ACH_FIRE_30000_BULLETS = "ACH_15";

	// Token: 0x04000035 RID: 53
	public const string ACH_CRIT_KILL_250 = "ACH_16";

	// Token: 0x04000036 RID: 54
	public const string ACH_MAX_CUMFLATION_LACTATION = "ACH_17";

	// Token: 0x04000037 RID: 55
	public const string ACH_CREAMPIE_1000 = "ACH_18";

	// Token: 0x04000038 RID: 56
	public const string ACH_HARD_RUN = "ACH_19";

	// Token: 0x04000039 RID: 57
	private const string BirthStat = "stat_births";

	// Token: 0x0400003A RID: 58
	private const string KillsStat = "stat_kills";

	// Token: 0x0400003B RID: 59
	private const string BulletsFiredStat = "stat_bullets_fired";

	// Token: 0x0400003C RID: 60
	private const string CritKillsStat = "stat_crit_kills";

	// Token: 0x0400003D RID: 61
	private const string FinishesStat = "stat_finishes";

	// Token: 0x0400003E RID: 62
	private const int Birth100Threshold = 100;

	// Token: 0x0400003F RID: 63
	private const int KillsThreshold = 1000;

	// Token: 0x04000040 RID: 64
	private const int BulletsFiredThreshold = 30000;

	// Token: 0x04000041 RID: 65
	private const int CritKillsThreshold = 250;

	// Token: 0x04000042 RID: 66
	private const int FinishesThreshold = 1000;

	// Token: 0x04000043 RID: 67
	private const float MaxedDurationTolerance = 0.1f;

	// Token: 0x04000044 RID: 68
	public const string VirginRunKey = "VirginRun_Violated";

	// Token: 0x04000045 RID: 69
	private const string BirthedKeyPrefix = "Birthed_";

	// Token: 0x04000046 RID: 70
	private const string UnlockedGalleryKeyPrefix = "Unlocked_";

	// Token: 0x04000047 RID: 71
	private const string ClearGameSceneName = "Elevator";

	// Token: 0x04000048 RID: 72
	private const string StarterWeaponId = "Starter";

	// Token: 0x04000049 RID: 73
	[Header("Definitions")]
	[SerializeField]
	private List<AchievementSO> _achievements = new List<AchievementSO>();

	// Token: 0x0400004A RID: 74
	[Header("References")]
	[SerializeField]
	private SaveSO _save;

	// Token: 0x0400004B RID: 75
	[SerializeField]
	private StatusEffect _hypnoGogglesEffect;

	// Token: 0x0400004C RID: 76
	[Header("Collections")]
	[SerializeField]
	private ListSO<Equipable> _allEquipables;

	// Token: 0x0400004D RID: 77
	[SerializeField]
	private ListSO<Equipable> _ownedEquipables;

	// Token: 0x0400004E RID: 78
	[SerializeField]
	private ListSO<GameObject> _allWeapons;

	// Token: 0x0400004F RID: 79
	[SerializeField]
	private ListSO<Weapon> _ownedWeapons;

	// Token: 0x04000050 RID: 80
	[SerializeField]
	private List<StringSO> _allGalleryEntityTags = new List<StringSO>();

	// Token: 0x04000051 RID: 81
	[SerializeField]
	private List<GameObject> _birthableEnemyPrefabs = new List<GameObject>();

	// Token: 0x04000052 RID: 82
	[Header("Status Effect Achievements")]
	[SerializeField]
	private ListSO<StatusEffectHaver.EffectAndDuration> _playerStatusEffects;

	// Token: 0x04000053 RID: 83
	[SerializeField]
	private List<StatusEffect> _cumflationEffects = new List<StatusEffect>();

	// Token: 0x04000054 RID: 84
	[SerializeField]
	private List<StatusEffect> _lactationEffects = new List<StatusEffect>();

	// Token: 0x04000056 RID: 86
	private bool _listsSubscribed;

	// Token: 0x04000057 RID: 87
	private CoroutineHandle _subscribeHandle;

	// Token: 0x04000058 RID: 88
	private bool _cumflationLactationLoggedLocked;

	// Token: 0x04000059 RID: 89
	private float _nextHardRetry;

	// Token: 0x0400005A RID: 90
	private bool _hardSteamConfirmed;
}
