using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(2)]
public class Ending2 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending2"],
        header = LanguageManager.inst["endings_desc", PoliticUtils.IsAveragePolLoyaltyMore(gameState) ? "ending2var0" : "ending2var1"],
        markColor = Color.cyan,
        iconId = 2,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
