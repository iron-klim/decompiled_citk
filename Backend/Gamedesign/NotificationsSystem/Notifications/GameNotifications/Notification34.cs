using Backend.Gamedesign.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Notifications.GameNotifications;

[Notification(34)]
public class Notification34 : AbstractNotification
{
  private IEnumerable<Countries> GetCountriesWithLeaderChange(GameState gameState)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.leaderChangeDate.HasValue && (gameState.date - c.Value.leaderChangeDate.Value).TotalDays < 30.0)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key));
  }

  public override NotificationDrawInfo GetTitleDescriptionTargetScene(
    GameState gameState,
    GameRules gameRules)
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (Countries countries in this.GetCountriesWithLeaderChange(gameState))
    {
      string countryName = CountryUtils.GetCountryName(gameState, countries);
      Country.LeaderType? previousLeader = gameState.countries[countries].previousLeader;
      Country.LeaderType? lastLeader = gameState.countries[countries].lastLeader;
      string str1 = LanguageManager.inst["leader_type_name", previousLeader.ToString()];
      string str2 = LanguageManager.inst["leader_type_name", lastLeader.ToString()];
      stringBuilder.AppendLine(string.Format(LanguageManager.inst["notifications_descs", $"notification{this.Id}"], (object) countryName, (object) str1, (object) str2));
    }
    return new NotificationDrawInfo()
    {
      title = LanguageManager.inst["notifications_names", $"notification{this.Id}"],
      description = stringBuilder.ToString()
    };
  }

  public override bool IsBlocking(GameState gameState, GameRules gameRules) => false;

  public override bool ShouldBeDisplayed(GameState gameState, GameRules gameRules)
  {
    CountryUtils.UpdateLeaderChangeHistory(gameState);
    return this.GetCountriesWithLeaderChange(gameState).Any<Countries>();
  }
}
