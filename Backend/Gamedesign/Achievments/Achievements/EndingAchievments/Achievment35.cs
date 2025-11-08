using Backend.Gamedesign.Utils;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(35)]
public class Achievment35 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return (int) CountryUtils.GetCollapsePoints(gameState) == 5 && gameState.date.Year >= 2000;
  }
}
