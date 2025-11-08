#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(38)]
public class Achievment38 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    EventCompletionState eventCompletionState;
    return gameState.eventsDone.TryGetValue(280, out eventCompletionState) && eventCompletionState.choice == 3;
  }
}
