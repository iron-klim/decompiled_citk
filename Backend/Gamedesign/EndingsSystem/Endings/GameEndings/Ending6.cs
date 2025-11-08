using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(6)]
public class Ending6 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    int num = gameState.characters[gameState.politicPositions[PoliticPosition.President].Value].Age(gameState.date) < 60 ? 1 : 0;
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? "ending6var0" : "ending6var1"],
        header = string.Format(LanguageManager.inst["endings_desc", gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.BottomRight ? $"ending6var0_{num}" : "ending6var1"], (object) HighCouncilUtils.GetCurrentHighCounciName(gameState)),
        markColor = Color.cyan,
        iconId = 6,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}
