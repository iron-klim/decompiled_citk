using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(8)]
public class Ending8 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending8"],
        header = string.Format(LanguageManager.inst["endings_desc", "ending8"], (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1),
        markColor = Color.cyan,
        iconId = 8,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
