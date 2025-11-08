#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(71)]
public class Achievment71 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    return gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 5 && gameState.countryFlagId == 15 && gameState.date.Year >= 2000;
  }
}
