#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(36)]
public class Achievment36 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState1;
    ModificatorState modificatorState2;
    return gameState.activeModificators.TryGetValue(68, out modificatorState1) && modificatorState1.level == 3 && gameState.activeModificators.TryGetValue(17, out modificatorState2) && modificatorState2.level > 5;
  }
}
