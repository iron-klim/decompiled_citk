#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(63 /*0x3F*/)]
public class Achievment63 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return gameState.difficulty == Difficulty.Year1937 && gameState.date.Year >= 2000;
  }
}
