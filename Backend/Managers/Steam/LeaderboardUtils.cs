using Steamworks;
using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Managers.Steam;

public static class LeaderboardUtils
{
  public static IEnumerable<LeaderboardManager.LeaderboardPosition> Enumerate(
    this SteamLeaderboardEntries_t entries,
    int length)
  {
    for (int i = 0; i < length; ++i)
    {
      LeaderboardEntry_t pLeaderboardEntry;
      if (!SteamUserStats.GetDownloadedLeaderboardEntry(entries, i, out pLeaderboardEntry, (int[]) null, 0))
        throw new Exception($"Ошибка при работе с SteamUserStats.GetDownloadedLeaderboardEntry на индексе {i}");
      yield return new LeaderboardManager.LeaderboardPosition()
      {
        steamID = pLeaderboardEntry.m_steamIDUser,
        isPlayer = pLeaderboardEntry.m_steamIDUser == SteamUser.GetSteamID(),
        score = pLeaderboardEntry.m_nScore,
        steamName = SteamFriends.GetFriendPersonaName(pLeaderboardEntry.m_steamIDUser)
      };
    }
  }
}
