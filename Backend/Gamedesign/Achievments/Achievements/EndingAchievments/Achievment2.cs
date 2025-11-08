using Backend.Gamedesign.Utils;
using Backend.Managers;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(2)]
public class Achievment2 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    GameRules gameRules1 = GameStateManager.inst.GameRules;
    return CountryUtils.GetRegionsOfCountry(gameState, Countries.USSR).SetEquals((IEnumerable<Regions>) gameRules1.sovietStartedRegions.Union<Regions>((IEnumerable<Regions>) gameRules1.sovietPossibleRegions).ToHashSet<Regions>()) && gameState.date.Year >= 2000;
  }
}
