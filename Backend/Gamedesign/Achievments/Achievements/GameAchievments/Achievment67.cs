#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(67)]
public class Achievment67 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState1;
    ModificatorState modificatorState2;
    if (!gameState.activeModificators.TryGetValue(65, out modificatorState1) || modificatorState1.level != 1 || !gameState.activeModificators.TryGetValue(68, out modificatorState2) || modificatorState2.level != 2 || !gameState.characters[gameState.gameCharacter].isWoman || gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.None || gameState.countries[Countries.Iran].economyAlliance != gameState.countries[Countries.USSR].economyAlliance)
      return false;
    Country.GovernmentType? governmentType1 = gameState.countries[Countries.Iran].governmentType;
    Country.GovernmentType governmentType2 = Country.GovernmentType.ReactonaryAuthoritarian;
    return governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue;
  }
}
