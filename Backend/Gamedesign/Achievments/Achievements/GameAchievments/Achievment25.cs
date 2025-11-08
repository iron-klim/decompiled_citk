using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(25)]
public class Achievment25 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    foreach ((DoctrineType key, AbstractDoctrine.DoctrineBranchType? nullable1, int? nullable2) in new List<(DoctrineType, AbstractDoctrine.DoctrineBranchType?, int?)>()
    {
      (DoctrineType.LabourFreedoms, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(2)),
      (DoctrineType.FreedomInArt, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.TopLeft), new int?(1)),
      (DoctrineType.PricingPolicy, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Central), new int?(0)),
      (DoctrineType.LawEnforcement, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Central), new int?(0)),
      (DoctrineType.ControlOfMedia, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(2))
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
    ModificatorState modificatorState;
    return gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2 && gameState.activeModificators.ContainsKey(73);
  }
}
