using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(7)]
public class Ending7 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending7"],
        header = LanguageManager.inst["endings_desc", gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? "ending7var0" : "ending7var1"],
        markColor = Color.cyan,
        iconId = 7,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
