#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(41)]
public class Achievment41 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    return gameState.activeModificators.TryGetValue(97, out modificatorState) && modificatorState.level == 2;
  }
}
