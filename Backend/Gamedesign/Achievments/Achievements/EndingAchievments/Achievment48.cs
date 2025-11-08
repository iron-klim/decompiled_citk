#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(48 /*0x30*/)]
public class Achievment48 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return !gameState.eventsDone.ContainsKey(85) && gameState.date.Year >= 2000;
  }
}
