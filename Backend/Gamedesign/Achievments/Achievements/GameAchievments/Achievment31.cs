using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(31 /*0x1F*/)]
public class Achievment31 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return new HashSet<Countries>()
    {
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative,
      Countries.NewEngland,
      Countries.Texas
    }.All<Countries>((Func<Countries, bool>) (c => gameState.countries[c].activeInGame)) && !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      Country.MilitaryAllianceType militaryAlliance = c.Value.militaryAlliance;
      return (militaryAlliance == Country.MilitaryAllianceType.NATO ? 0 : (militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO ? 1 : 0)) == 0;
    }));
  }
}
