#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(1)]
public class Achievment1 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    int num;
    return gameState.achievementsConditions.TryGetValue(1, out num) && num > 0;
  }
}
