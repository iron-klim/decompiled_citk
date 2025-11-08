using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(55)]
public class Achievment55 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    HashSet<Countries> source = new HashSet<Countries>()
    {
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative,
      Countries.Texas,
      Countries.NewEngland
    };
    return gameState.achievementsConditions.ContainsKey(55) && (!gameState.countries[Countries.China].activeInGame || gameState.regionsStorage[Countries.China].Count <= 3) && (gameState.countries[Countries.NeoUSA].activeInGame || source.All<Countries>((Func<Countries, bool>) (c => gameState.countries[c].activeInGame))) && !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU));
  }
}
