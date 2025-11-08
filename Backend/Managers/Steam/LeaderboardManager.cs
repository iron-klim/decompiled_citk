using Backend.Interfaces;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Managers.Steam;

public class LeaderboardManager : MonoBehaviour, IInitializable
{
  public static LeaderboardManager inst;
  private CallResult<LeaderboardFindResult_t> OnLeaderboardFindResultCallResult;
  private CallResult<LeaderboardScoresDownloaded_t> OnLeaderboardScoresDownloadedCallResult;
  private CallResult<LeaderboardScoreUploaded_t> OnLeaderboardScoreUploadedCallResult;
  private SteamLeaderboard_t m_SteamLeaderboard;
  private SteamLeaderboardEntries_t m_SteamLeaderboardEntries;
  private int entryCount;
  private bool dataEverReceived;
  public List<Action> newDataArrived = new List<Action>();

  public bool IsDataAvalible => this.dataEverReceived;

  IEnumerator IInitializable.Initialize()
  {
    LeaderboardManager leaderboardManager = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) leaderboardManager.gameObject);
    LeaderboardManager.inst = leaderboardManager;
    if (SteamManager.Initialized)
    {
      leaderboardManager.OnLeaderboardFindResultCallResult = CallResult<LeaderboardFindResult_t>.Create(new CallResult<LeaderboardFindResult_t>.APIDispatchDelegate(leaderboardManager.OnLeaderboardFindResult));
      leaderboardManager.OnLeaderboardScoresDownloadedCallResult = CallResult<LeaderboardScoresDownloaded_t>.Create(new CallResult<LeaderboardScoresDownloaded_t>.APIDispatchDelegate(leaderboardManager.OnLeaderboardScoresDownloaded));
      leaderboardManager.OnLeaderboardScoreUploadedCallResult = CallResult<LeaderboardScoreUploaded_t>.Create(new CallResult<LeaderboardScoreUploaded_t>.APIDispatchDelegate(leaderboardManager.OnLeaderboardScoreUploaded));
      SteamAPICall_t leaderboard = SteamUserStats.FindLeaderboard("rating");
      leaderboardManager.OnLeaderboardFindResultCallResult.Set(leaderboard);
      yield return (object) null;
    }
  }

  public void UploadData(int result)
  {
    if (!SteamManager.Initialized)
      return;
    this.OnLeaderboardScoreUploadedCallResult.Set(SteamUserStats.UploadLeaderboardScore(this.m_SteamLeaderboard, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest, result, (int[]) null, 0));
  }

  public void UpdateData()
  {
    if (!SteamManager.Initialized)
      return;
    this.OnLeaderboardScoresDownloadedCallResult.Set(SteamUserStats.DownloadLeaderboardEntries(this.m_SteamLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, 0, 0));
  }

  public IEnumerable<LeaderboardManager.LeaderboardPosition> GetCurrentData()
  {
    return !SteamManager.Initialized ? Enumerable.Empty<LeaderboardManager.LeaderboardPosition>() : this.m_SteamLeaderboardEntries.Enumerate(this.entryCount);
  }

  public void DebugCurrentData()
  {
    foreach (LeaderboardManager.LeaderboardPosition leaderboardPosition in this.GetCurrentData())
      Debug.Log((object) $"{leaderboardPosition.steamName} - {leaderboardPosition.score}");
  }

  private void OnLeaderboardFindResult(LeaderboardFindResult_t pCallback, bool bIOFailure)
  {
    Debug.Log((object) $"[{1104.ToString()} - LeaderboardFindResult] - {pCallback.m_hSteamLeaderboard.ToString()} -- {pCallback.m_bLeaderboardFound.ToString()}");
    if (bIOFailure || pCallback.m_bLeaderboardFound == (byte) 0)
      return;
    this.m_SteamLeaderboard = pCallback.m_hSteamLeaderboard;
    this.UpdateData();
  }

  private void OnLeaderboardScoresDownloaded(
    LeaderboardScoresDownloaded_t pCallback,
    bool bIOFailure)
  {
    Debug.Log((object) $"[{1105.ToString()} - LeaderboardScoresDownloaded] - {pCallback.m_hSteamLeaderboard.ToString()} -- {pCallback.m_hSteamLeaderboardEntries.ToString()} -- {pCallback.m_cEntryCount.ToString()}");
    if (bIOFailure)
      return;
    this.m_SteamLeaderboardEntries = pCallback.m_hSteamLeaderboardEntries;
    this.entryCount = pCallback.m_cEntryCount;
    this.dataEverReceived = true;
    this.newDataArrived.ForEach((Action<Action>) (action => action()));
  }

  private void OnLeaderboardScoreUploaded(LeaderboardScoreUploaded_t pCallback, bool bIOFailure)
  {
    Debug.Log((object) $"[{1106.ToString()} - LeaderboardScoreUploaded] - {pCallback.m_bSuccess.ToString()} -- {pCallback.m_hSteamLeaderboard.ToString()} -- {pCallback.m_nScore.ToString()} -- {pCallback.m_bScoreChanged.ToString()} -- {pCallback.m_nGlobalRankNew.ToString()} -- {pCallback.m_nGlobalRankPrevious.ToString()}");
  }

  public class LeaderboardPosition
  {
    public CSteamID steamID;
    public string steamName = "";
    public int score;
    public bool isPlayer;
  }
}
