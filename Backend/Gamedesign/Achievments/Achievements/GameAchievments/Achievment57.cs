using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(57)]
public class Achievment57 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return gameState.characters[gameState.gameCharacter].traits.Contains(Traits.Maoist) && !gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.traits.Contains(Traits.Partocrat))) && DoctrineUtils.IsOneParty(gameState) && DoctrineUtils.IsPlannedEconomy(gameState) && gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.COMECON && gameState.doctrines[DoctrineType.TradeUnions].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TradeUnions].number > 0;
  }
}
