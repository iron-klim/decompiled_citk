using Backend.Managers;
using Backend.Managers.Steam;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class SteamStatusUtils
{
  public static void SetDynamicSteamStatusTags(GameState gameState)
  {
    SteamStatusManager.inst.SetDynamicStats("PoliticName", PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter) ?? "");
    SteamStatusManager.inst.SetDynamicStats("CountryName", CountryUtils.GetCountryName(gameState, gameState.playerCountry, true) ?? "");
    SteamStatusManager.inst.SetDynamicStats("RegimeName", LanguageManager.inst["government_type", $"{CountryUtils.GetPlayerCountryGovernmentType(gameState)}"]);
    SteamStatusManager.inst.SetDynamicStats("DateYearNow", $"{gameState.date.Year}");
  }

  public static void SetDynamicSteamStatus(GameState gameState)
  {
    SteamStatusUtils.SetDynamicSteamStatusTags(gameState);
    SteamStatusManager.inst.SetStatus("#Status_PlayingTheGame");
  }
}
