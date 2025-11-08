#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(70)]
public class Achievment70 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    int num;
    return gameState.achievementsConditions.TryGetValue(70, out num) && num == 1 && gameState.date.Year >= 2000;
  }
}
