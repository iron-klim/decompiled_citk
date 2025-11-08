#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(46)]
public class Achievment46 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return gameState.activeModificators.ContainsKey(96 /*0x60*/) && gameState.activeModificators.ContainsKey(53);
  }
}
