#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(49)]
public class Achievment49 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return gameState.activeModificators.ContainsKey(69) && gameState.date.Year >= 2000;
  }
}
