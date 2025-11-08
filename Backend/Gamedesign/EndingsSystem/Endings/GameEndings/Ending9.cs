using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(9)]
public class Ending9 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending9"],
        header = LanguageManager.inst["endings_desc", $"ending9var{gameState.eventsDone[15].choice}"],
        markColor = Color.cyan,
        iconId = 9,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
