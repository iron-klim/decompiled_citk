using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(28)]
public class Achievment28 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    DoctrineState doctrineState1;
    DoctrineState doctrineState2;
    return gameState.characters[gameState.gameCharacter].traits.Contains(Traits.ProLiberalDemocrat) && (!gameState.countries[Countries.USA].activeInGame || !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      Country.MilitaryAllianceType militaryAlliance = c.Value.militaryAlliance;
      return (militaryAlliance == Country.MilitaryAllianceType.NATO ? 0 : (militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO ? 1 : 0)) == 0;
    }))) && gameState.doctrines.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineState1) && doctrineState1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrineState1.number == 2 && gameState.doctrines.TryGetValue(DoctrineType.TypeOfGovernment, out doctrineState2) && doctrineState2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrineState2.number == 1;
  }
}
