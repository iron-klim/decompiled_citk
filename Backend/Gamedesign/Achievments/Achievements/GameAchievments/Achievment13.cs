using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(13)]
public class Achievment13 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    Dictionary<DoctrineType, DoctrineState> d = gameState.doctrines;
    return ((IEnumerable<(DoctrineType, AbstractDoctrine.DoctrineBranchType, int?)>) new (DoctrineType, AbstractDoctrine.DoctrineBranchType, int?)[7]
    {
      (DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.Central, new int?()),
      (DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Central, new int?()),
      (DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, new int?(0)),
      (DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.BottomRight, new int?(2)),
      (DoctrineType.TradeUnions, AbstractDoctrine.DoctrineBranchType.BottomLeft, new int?(2)),
      (DoctrineType.AppointmentOfHeadOfState, AbstractDoctrine.DoctrineBranchType.BottomLeft, new int?(0)),
      (DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, new int?(0))
    }).All<(DoctrineType, AbstractDoctrine.DoctrineBranchType, int?)>((Func<(DoctrineType, AbstractDoctrine.DoctrineBranchType, int?), bool>) (req =>
    {
      DoctrineState doctrineState;
      if (!d.TryGetValue(req.type, out doctrineState) || doctrineState.branch != req.branch)
        return false;
      if (!req.number.HasValue)
        return true;
      int number1 = doctrineState.number;
      int? number2 = req.number;
      int valueOrDefault = number2.GetValueOrDefault();
      return number1 == valueOrDefault & number2.HasValue;
    }));
  }
}
