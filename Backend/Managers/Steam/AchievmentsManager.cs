using Backend.Gamedesign;
using Backend.Gamedesign.Achievments;
using Backend.Gamedesign.Achievments.Achievements;
using Backend.Gamedesign.Utils;
using Backend.Interfaces;
using Backend.OtherUtils;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Managers.Steam;

public class AchievmentsManager : MonoBehaviour, IInitializable
{
  public static AchievmentsManager inst;
  private bool initialized;
  private Dictionary<int, GameAchievment> gameAchievments = new Dictionary<int, GameAchievment>();
  private Dictionary<int, EndingAchievment> endingAchievments = new Dictionary<int, EndingAchievment>();
  private CGameID m_GameID;
  private bool m_bRequestedStats;
  private bool m_bStatsValid;
  private bool m_bStoreStats;
  protected Callback<UserStatsReceived_t> m_UserStatsReceived;
  protected Callback<UserStatsStored_t> m_UserStatsStored;
  protected Callback<UserAchievementStored_t> m_UserAchievementStored;
  private bool[] achievmentStatus = new bool[100];

  IEnumerator IInitializable.Initialize()
  {
    AchievmentsManager achievmentsManager = this;
    achievmentsManager.OrganizeAchievements();
    AchievmentsManager.inst = achievmentsManager;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) achievmentsManager.gameObject);
    if (SteamManager.Initialized)
    {
      achievmentsManager.m_GameID = new CGameID(SteamUtils.GetAppID());
      achievmentsManager.m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(new Callback<UserStatsReceived_t>.DispatchDelegate(achievmentsManager.OnUserStatsReceived));
      achievmentsManager.m_UserStatsStored = Callback<UserStatsStored_t>.Create(new Callback<UserStatsStored_t>.DispatchDelegate(achievmentsManager.OnUserStatsStored));
      achievmentsManager.m_UserAchievementStored = Callback<UserAchievementStored_t>.Create(new Callback<UserAchievementStored_t>.DispatchDelegate(achievmentsManager.OnAchievementStored));
      achievmentsManager.m_bRequestedStats = false;
      achievmentsManager.m_bStatsValid = false;
      achievmentsManager.initialized = true;
      yield return (object) null;
    }
  }

  public void OrganizeAchievements()
  {
    IEnumerable<Type> typesByAttributes = ReflectionUtils.GetTypesByAttributes(typeof (AchievmentAttribute));
    List<Type> list1 = typesByAttributes.Where<Type>((Func<Type, bool>) (t => t.IsSubclassOf(typeof (GameAchievment)))).ToList<Type>();
    List<Type> list2 = typesByAttributes.Where<Type>((Func<Type, bool>) (t => t.IsSubclassOf(typeof (EndingAchievment)))).ToList<Type>();
    foreach (Type type in list1)
    {
      GameAchievment instance = Activator.CreateInstance(type) as GameAchievment;
      this.gameAchievments.Add(instance.Type, instance);
    }
    foreach (Type type in list2)
    {
      EndingAchievment instance = Activator.CreateInstance(type) as EndingAchievment;
      this.endingAchievments.Add(instance.Type, instance);
    }
  }

  private void OnUserStatsReceived(UserStatsReceived_t pCallback)
  {
    if (!SteamManager.Initialized || (long) (ulong) this.m_GameID != (long) pCallback.m_nGameID)
      return;
    if (EResult.k_EResultOK == pCallback.m_eResult)
    {
      Debug.Log((object) "Received stats and achievements from Steam\n");
      this.m_bStatsValid = true;
      for (int index = 0; index < this.achievmentStatus.Length; ++index)
      {
        if (SteamUserStats.GetAchievement($"achievment_{index}", out this.achievmentStatus[index]))
          Debug.Log((object) $"Ach loaded:{index.ToString()} {this.achievmentStatus[index].ToString()}");
        else
          Debug.LogWarning((object) $"SteamUserStats.GetAchievement failed for Achievement {index.ToString()}\nIs it registered in the Steam Partner site?");
      }
    }
    else
      Debug.Log((object) ("RequestStats - failed, " + pCallback.m_eResult.ToString()));
  }

  private void OnUserStatsStored(UserStatsStored_t pCallback)
  {
    if ((long) (ulong) this.m_GameID != (long) pCallback.m_nGameID)
      return;
    if (EResult.k_EResultOK == pCallback.m_eResult)
      Debug.Log((object) "StoreStats - success");
    else if (EResult.k_EResultInvalidParam == pCallback.m_eResult)
    {
      Debug.Log((object) "StoreStats - some failed to validate");
      this.OnUserStatsReceived(new UserStatsReceived_t()
      {
        m_eResult = EResult.k_EResultOK,
        m_nGameID = (ulong) this.m_GameID
      });
    }
    else
      Debug.Log((object) ("StoreStats - failed, " + pCallback.m_eResult.ToString()));
  }

  private void OnAchievementStored(UserAchievementStored_t pCallback)
  {
    if ((long) (ulong) this.m_GameID != (long) pCallback.m_nGameID)
      return;
    Debug.Log((object) $"Achievement '{pCallback.m_rgchAchievementName}' unlocked!");
  }

  private void Update()
  {
    if (!this.initialized || !SteamManager.Initialized)
      return;
    if (!this.m_bRequestedStats)
    {
      if (!SteamManager.Initialized)
      {
        this.m_bRequestedStats = true;
        return;
      }
      this.m_bRequestedStats = SteamUserStats.RequestCurrentStats();
    }
    if (!this.m_bStatsValid || !this.m_bStoreStats)
      return;
    this.m_bStoreStats = !SteamUserStats.StoreStats();
  }

  public void TickEndingAchievements(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (!SteamManager.Initialized || !AchievmentUtils.CanUnlockAchievments(gameState))
      return;
    foreach (EndingAchievment endingAchievment in this.endingAchievments.Values)
    {
      if (endingAchievment.CanBeOpened(gameState, gameScenario, gameRules))
        this.UnlockAchievement(endingAchievment.Type, gameState);
    }
  }

  public void TickGameAchievements(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (!SteamManager.Initialized || !AchievmentUtils.CanUnlockAchievments(gameState))
      return;
    foreach (GameAchievment gameAchievment in this.gameAchievments.Values)
    {
      if (gameAchievment.CanBeOpened(gameState, gameScenario, gameRules))
        this.UnlockAchievement(gameAchievment.Type, gameState);
    }
  }

  private void UnlockAchievement(int achievement, GameState gameState)
  {
    if (!SteamManager.Initialized || !AchievmentUtils.CanUnlockAchievments(gameState) || this.achievmentStatus[achievement])
      return;
    this.achievmentStatus[achievement] = true;
    SteamUserStats.SetAchievement($"achievment_{achievement}");
    this.m_bStoreStats = true;
  }
}
