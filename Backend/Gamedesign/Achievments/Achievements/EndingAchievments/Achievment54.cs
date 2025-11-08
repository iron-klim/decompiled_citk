#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(54)]
public class Achievment54 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return gameState.difficulty == Difficulty.AntiSovietDream && gameState.date.Year >= 2000;
  }
}
