#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(40)]
public class Achievment40 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    return gameState.activeModificators.TryGetValue(97, out modificatorState) && modificatorState.level == 0;
  }
}
