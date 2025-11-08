using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(5)]
public class Ending5 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending5"],
        header = string.Format(LanguageManager.inst["endings_desc", "ending5"], (object) LanguageManager.inst["politics_names", $"pol{(int) gameState.politicPositions[PoliticPosition.President].Value}"].Substring(LanguageManager.inst["politics_names", $"pol{(int) gameState.politicPositions[PoliticPosition.President].Value}"].IndexOf(' ') + 1)),
        markColor = Color.cyan,
        iconId = 5,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
