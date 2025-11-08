using Backend.Gamedesign.Utils;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(68)]
public class Achievment68 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    return CountryUtils.CheckIfCountryHasRegion(gameState, Countries.USA, Regions.Greenland);
  }
}
