using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(14)]
public class Achievment14 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    foreach ((DoctrineType key, AbstractDoctrine.DoctrineBranchType? nullable1, int? nullable2) in new List<(DoctrineType, AbstractDoctrine.DoctrineBranchType?, int?)>()
    {
      (DoctrineType.TypeOfGovernment, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.TopLeft), new int?(1)),
      (DoctrineType.TypeOfEconomy, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Bottom), new int?(1)),
      (DoctrineType.TradeUnions, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.BottomRight), new int?(0)),
      (DoctrineType.SeparationOfGovernmentBranches, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(1)),
      (DoctrineType.ChambersOfParliament, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.BottomLeft), new int?(0)),
      (DoctrineType.CultOfPersonality, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(0)),
      (DoctrineType.LawEnforcement, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(0)),
      (DoctrineType.JudicialPower, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.TopLeft), new int?(0)),
      (DoctrineType.RelationToReligion, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.BottomLeft), new int?(0))
    })
    {
      DoctrineState doctrineState;
      if (doctrines.TryGetValue(key, out doctrineState))
      {
        if (nullable1.HasValue)
        {
          int branch = (int) doctrineState.branch;
          AbstractDoctrine.DoctrineBranchType? nullable3 = nullable1;
          int valueOrDefault = (int) nullable3.GetValueOrDefault();
          if (!(branch == valueOrDefault & nullable3.HasValue))
            goto label_7;
        }
        if (nullable2.HasValue)
        {
          int number = doctrineState.number;
          int? nullable4 = nullable2;
          int valueOrDefault = nullable4.GetValueOrDefault();
          if (number == valueOrDefault & nullable4.HasValue)
            continue;
        }
        else
          continue;
      }
label_7:
      return false;
    }
    return true;
  }
}
