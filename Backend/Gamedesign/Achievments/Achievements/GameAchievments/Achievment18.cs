using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(18)]
public class Achievment18 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    foreach ((DoctrineType key, AbstractDoctrine.DoctrineBranchType? nullable1, int? nullable2) in new List<(DoctrineType, AbstractDoctrine.DoctrineBranchType?, int?)>()
    {
      (DoctrineType.DiplomacyLine, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Bottom), new int?(1)),
      (DoctrineType.RelationToReligion, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.BottomRight), new int?(2)),
      (DoctrineType.TradeUnions, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.BottomRight), new int?(2)),
      (DoctrineType.TradePolicy, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(0)),
      (DoctrineType.Taxation, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.BottomLeft), new int?(2)),
      (DoctrineType.LabourFreedoms, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Bottom), new int?()),
      (DoctrineType.TypeOfGovernment, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.TopLeft), new int?(2)),
      (DoctrineType.LegislationLaw, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.Top), new int?(2)),
      (DoctrineType.JudicialPower, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.TopLeft), new int?(0)),
      (DoctrineType.PolicyOfRecruitment, new AbstractDoctrine.DoctrineBranchType?(AbstractDoctrine.DoctrineBranchType.TopRight), new int?(2))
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
    ModificatorState modificatorState1;
    ModificatorState modificatorState2;
    return gameState.activeModificators.TryGetValue(53, out modificatorState1) && modificatorState1.level < 3 && gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO && gameState.activeModificators.ContainsKey(49) && gameState.activeModificators.TryGetValue(68, out modificatorState2) && modificatorState2.level == 1;
  }
}
