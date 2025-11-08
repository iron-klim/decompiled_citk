#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(64 /*0x40*/)]
public class Achievment64 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return gameState.difficulty == Difficulty.AntiRevisionism && gameState.date.Year >= 2000;
  }
}
