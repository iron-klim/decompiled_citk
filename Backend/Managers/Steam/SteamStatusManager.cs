using Backend.Interfaces;
using Steamworks;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers.Steam;

public class SteamStatusManager : MonoBehaviour, IInitializable
{
  public static SteamStatusManager inst;

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SteamStatusManager steamStatusManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    SteamStatusManager.inst = steamStatusManager;
    Object.DontDestroyOnLoad((Object) steamStatusManager.gameObject);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void SetStatus(string status)
  {
    if (!SteamManager.Initialized || SteamFriends.SetRichPresence("steam_display", status))
      return;
    Debug.LogError((object) $"Не удалось задать статус \"{status}\" в SetRichPresence");
  }

  public void SetDynamicStats(string key, string value)
  {
    if (!SteamManager.Initialized || SteamFriends.SetRichPresence(key, value))
      return;
    Debug.LogError((object) $"Не удалось задать статус \"{value}\" c ключом \"{key}\" в SetRichPresence");
  }
}
