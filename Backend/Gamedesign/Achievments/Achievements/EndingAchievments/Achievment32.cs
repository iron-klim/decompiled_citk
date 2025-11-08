#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(32 /*0x20*/)]
public class Achievment32 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    int num;
    return gameState.achievementsConditions.TryGetValue(32 /*0x20*/, out num) && num > 0;
  }
}
