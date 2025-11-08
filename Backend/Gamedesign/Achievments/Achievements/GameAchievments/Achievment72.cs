using Backend.Gamedesign.WarButtonsSystem;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(72)]
public class Achievment72 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    return gameState.currentWars.All<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (w => w.Value.activateButtons.Contains(WarButtonsTypes.Wizards))) && gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 4 && gameState.currentWars.Count >= 3;
  }
}
