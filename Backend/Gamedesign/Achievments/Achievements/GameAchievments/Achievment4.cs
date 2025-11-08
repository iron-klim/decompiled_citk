using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(4)]
public class Achievment4 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (gameState.activeModificators.ContainsKey(49) && gameState.activeModificators.ContainsKey(89))
    {
      Country.GovernmentType? governmentType1 = gameState.countries[Countries.USSR].governmentType;
      Country.GovernmentType governmentType2 = Country.GovernmentType.ReactonaryAuthoritarian;
      if (governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue)
        return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.zoneType == Country.ZoneType.EastEurope && c.Key != gameState.playerCountry)).All<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries countries = Countries.USSR;
          if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
            return false;
          Country.GovernmentType? governmentType3 = c.Value.governmentType;
          Country.GovernmentType governmentType4 = Country.GovernmentType.ReactonaryAuthoritarian;
          return governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue;
        }));
    }
    return false;
  }
}
