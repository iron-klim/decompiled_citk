#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(59)]
public class Achievment59 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    EventCompletionState eventCompletionState;
    if (!gameState.eventsDone.TryGetValue(361, out eventCompletionState))
      return false;
    return eventCompletionState.choice == 0 || eventCompletionState.choice == 1;
  }
}
