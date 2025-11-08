using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(12)]
public class Ending12 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending12"],
        header = string.Format(LanguageManager.inst["endings_desc", "ending12"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)),
        markColor = Color.cyan,
        iconId = 12,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState)
  {
    return gameState.eventsDone.ContainsKey(24) && gameState.Reserve < 5;
  }
}
