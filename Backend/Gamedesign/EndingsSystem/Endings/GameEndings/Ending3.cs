using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(3)]
public class Ending3 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    int num;
    if ((double) gameState.SpecialServicesLoyalty > 70.0 && (double) gameState.MilitaryStaffLoyalty > 70.0 && (double) gameState.ArmyLoyalty > 70.0 && (double) gameState.WarheadsQuantity > (double) gameState.AmericanArmyLevel && gameState.activeModificators.ContainsKey(27))
    {
      num = 0;
      AchievmentUtils.AddAchievementCondition(gameState, 32 /*0x20*/, 1);
    }
    else
      num = (double) gameState.SpecialServicesLoyalty > 70.0 ? ((double) gameState.MilitaryStaffLoyalty > 70.0 || (double) gameState.ArmyLoyalty > 70.0 ? 3 : 2) : 1;
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", $"ending3var{num}"],
        header = string.Format(LanguageManager.inst["endings_desc", $"ending3var{num}"], (object) PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB)),
        markColor = Color.cyan,
        iconId = 3,
        useOldBackground = num == 0
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
