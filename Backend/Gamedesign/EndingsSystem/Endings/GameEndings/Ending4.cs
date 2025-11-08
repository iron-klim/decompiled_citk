using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(4)]
public class Ending4 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending4"],
        header = LanguageManager.inst["endings_desc", "ending4"],
        markColor = Color.cyan,
        iconId = 4,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
