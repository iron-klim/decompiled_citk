#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(39)]
public class Achievment39 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    EventCompletionState eventCompletionState;
    return gameState.eventsDone.TryGetValue(310, out eventCompletionState) && eventCompletionState.choice == 0;
  }
}
