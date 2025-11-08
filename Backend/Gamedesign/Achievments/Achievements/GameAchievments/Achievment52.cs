using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(52)]
public class Achievment52 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    bool flag = !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame || c.Key == gameState.playerCountry)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return !(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue);
    }));
    return gameState.eventsDone.ContainsKey(288) | flag;
  }
}
