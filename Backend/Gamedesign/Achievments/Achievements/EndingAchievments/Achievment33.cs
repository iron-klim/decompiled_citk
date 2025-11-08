#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(33)]
public class Achievment33 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return !gameState.achievementsConditions.ContainsKey(33) && gameState.date.Year >= 2000;
  }
}
