#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(20)]
public class Achievment20 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    return gameState.activeModificators.ContainsKey(46) && gameState.activeModificators.TryGetValue(53, out modificatorState) && modificatorState.level == 6;
  }
}
