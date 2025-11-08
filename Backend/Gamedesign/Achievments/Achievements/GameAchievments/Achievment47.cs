#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(47)]
public class Achievment47 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return (double) gameState.FreedomLevel <= 0.0 && (double) gameState.LiberalizationLevel <= 0.0 && (double) gameState.SelfFulfillment >= 100.0 && (double) gameState.SpiritualContentment >= 100.0;
  }
}
