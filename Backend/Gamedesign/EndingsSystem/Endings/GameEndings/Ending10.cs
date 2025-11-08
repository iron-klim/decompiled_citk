using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(10)]
public class Ending10 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    AchievmentUtils.AddAchievementCondition(gameState, 55, 1);
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending10"],
        header = string.Format(LanguageManager.inst["endings_desc", "ending10"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)),
        markColor = Color.cyan,
        iconId = 10,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
