#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(0)]
public class Achievment0 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    EventCompletionState eventCompletionState;
    return gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0;
  }
}
