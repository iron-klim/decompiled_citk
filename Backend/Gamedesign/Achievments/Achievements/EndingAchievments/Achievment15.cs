using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(15)]
public class Achievment15 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    foreach ((DoctrineType key, (AbstractDoctrine.DoctrineBranchType, int[])[] valueTupleArray) in new List<(DoctrineType, (AbstractDoctrine.DoctrineBranchType, int[])[])>()
    {
      (DoctrineType.JudicialPower, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopRight, new int[1])
      }),
      (DoctrineType.TypeOfEconomy, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1]
        {
          1
        })
      }),
      (DoctrineType.CultOfPersonality, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomRight, new int[1]
        {
          1
        })
      }),
      (DoctrineType.AppointmentOfHeadOfState, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.TypeOfGovernment, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopLeft, new int[3]
        {
          0,
          1,
          2
        })
      }),
      (DoctrineType.RelationToReligion, new (AbstractDoctrine.DoctrineBranchType, int[])[3]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.Top, new int[3]
        {
          0,
          1,
          2
        })
      }),
      (DoctrineType.FreedomInArt, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopRight, new int[1]
        {
          1
        })
      }),
      (DoctrineType.LawEnforcement, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.ChambersOfParliament, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.COMECON, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          1
        })
      }),
      (DoctrineType.ControlOfMedia, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          2
        })
      }),
      (DoctrineType.PolicyOfRecruitment, new (AbstractDoctrine.DoctrineBranchType, int[])[2]
      {
        (AbstractDoctrine.DoctrineBranchType.TopLeft, new int[3]
        {
          0,
          1,
          2
        }),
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
    ModificatorState modificatorState;
    return gameState.technologies[ScienceTree.Computers][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.SpaceProgram][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.Agriculture][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.Military][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.Nuclear][4].state == TechnologyStatus.TechnologyState.Completed && gameState.acceptedDecisions.Contains(34) && (double) gameState.countries[Countries.France].RelationshipWithPlayer > 80.0 && (double) gameState.CorruptionLevel <= 0.0 && (double) gameState.ForgeryLevel <= 0.0 && gameState.activeModificators.TryGetValue(65, out modificatorState) && modificatorState.level > 2 && modificatorState.level < 5 && !gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c =>
    {
      if (c.Value.status != CharacterInfo.PoliticStatus.Alive || !gameState.politicPositions[c.Key].HasValue && !gameState.politBuro.Contains(c.Key))
        return false;
      return c.Value.traits.Contains(Traits.Partocrat) || c.Value.traits.Contains(Traits.Hedonist);
    }));
  }
}
