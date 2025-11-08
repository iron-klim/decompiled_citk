using Backend.Gamedesign;
using Backend.Interfaces;
using Discord;
using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class DiscordManager : MonoBehaviour, IInitializable
{
  public static DiscordManager inst;
  private const long clientID = 1309488328214839327;
  private Discord.Discord discord;
  private long startTime;

  private void Update()
  {
    try
    {
      this.discord?.RunCallbacks();
    }
    catch
    {
      this.discord = (Discord.Discord) null;
    }
  }

  public IEnumerator Initialize()
  {
    DiscordManager discordManager = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) discordManager.gameObject);
    DiscordManager.inst = discordManager;
    discordManager.startTime = new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds();
    try
    {
      discordManager.discord = new Discord.Discord(1309488328214839327L, 1UL);
    }
    catch
    {
      discordManager.discord = (Discord.Discord) null;
    }
    yield return (object) null;
  }

  private void OnDestroy() => this.discord?.Dispose();

  public void SetDynamicStatus(GameState gameState)
  {
    if (this.discord == null)
      return;
    ActivityManager activityManager = this.discord.GetActivityManager();
    string str = gameState.gameCharacter == Characters.CustomCharacter ? gameState.characters[Characters.CustomCharacter].customCharacterInfo.politicName : gameState.gameCharacter.ToString();
    Activity activity = new Activity()
    {
      Details = $"Plays as {str} on {gameState.date.ToString("dd.MM.yyyy")}",
      Timestamps = {
        Start = this.startTime
      }
    };
    activityManager.UpdateActivity(activity, (ActivityManager.UpdateActivityHandler) (res =>
    {
      if (res == Result.Ok)
        return;
      Debug.LogWarning((object) "Discord status update failed");
    }));
  }

  public void SetMenuStatus()
  {
    if (this.discord == null)
      return;
    this.discord.GetActivityManager().UpdateActivity(new Activity()
    {
      Details = "In menu",
      Timestamps = {
        Start = this.startTime
      }
    }, (ActivityManager.UpdateActivityHandler) (res =>
    {
      if (res == Result.Ok)
        return;
      Debug.LogWarning((object) "Discord status update failed");
    }));
  }
}
