using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(12)]
public class Achievment12 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (HighCouncilUtils.GetLeadingFaction(gameState) != Factions.Conservative || !gameState.activeModificators.ContainsKey(82))
      return false;
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    foreach ((DoctrineType key, (AbstractDoctrine.DoctrineBranchType, int[])[] valueTupleArray) in new List<(DoctrineType, (AbstractDoctrine.DoctrineBranchType, int[])[])>()
    {
      (DoctrineType.DiplomacyLine, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.InternationalDepartment, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.MigrationPolicy, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Bottom, new int[2]
        {
          0,
          1
        })
      }),
      (DoctrineType.InternationalTreaties, new (AbstractDoctrine.DoctrineBranchType, int[])[3]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.Bottom, new int[2]
        {
          0,
          1
        })
      }),
      (DoctrineType.COMECON, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.TypeOfEconomy, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.PricingPolicy, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          1
        })
      }),
      (DoctrineType.TradeUnions, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1])
      }),
      (DoctrineType.TradePolicy, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          1
        })
      }),
      (DoctrineType.Taxation, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomRight, new int[1]
        {
          1
        })
      }),
      (DoctrineType.LabourFreedoms, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.TypeOfGovernment, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopLeft, new int[1])
      }),
      (DoctrineType.AppointmentOfHeadOfState, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.LegislationLaw, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          1
        })
      }),
      (DoctrineType.StateStructure, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.ChambersOfParliament, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.ArmyDoctrine, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          1
        })
      }),
      (DoctrineType.CultOfPersonality, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1]
        {
          1
        })
      }),
      (DoctrineType.LawEnforcement, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.JudicialPower, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Bottom, new int[1])
      }),
      (DoctrineType.ControlOfMedia, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1])
      }),
      (DoctrineType.FreedomInArt, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Bottom, new int[1]
        {
          1
        })
      }),
      (DoctrineType.RelationToReligion, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1])
      }),
      (DoctrineType.PolicyOfRecruitment, new (AbstractDoctrine.DoctrineBranchType, int[])[2]
      {
        (AbstractDoctrine.DoctrineBranchType.TopLeft, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.TopRight, new int[3]
        {
          0,
          1,
          2
        })
      })
    })
    {
      DoctrineState doctrineState;
      if (!doctrines.TryGetValue(key, out doctrineState))
        return false;
      bool flag = false;
      foreach ((AbstractDoctrine.DoctrineBranchType doctrineBranchType, int[] source) in valueTupleArray)
      {
        if (doctrineState.branch == doctrineBranchType && (source == null || ((IEnumerable<int>) source).Contains<int>(doctrineState.number)))
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        return false;
    }
    return true;
  }
}
