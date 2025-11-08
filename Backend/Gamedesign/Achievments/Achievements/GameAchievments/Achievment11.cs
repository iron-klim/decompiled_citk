using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(11)]
public class Achievment11 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    Dictionary<DoctrineType, DoctrineState> d = gameState.doctrines;
    DoctrineState doctrineState1;
    DoctrineState doctrineState2;
    DoctrineState doctrineState3;
    DoctrineState doctrineState4;
    DoctrineState doctrineState5;
    DoctrineState doctrineState6;
    ModificatorState modificatorState;
    return new List<Func<bool>>()
    {
      (Func<bool>) (() => d[DoctrineType.LegislationLaw].number == 2),
      (Func<bool>) (() => d[DoctrineType.ControlOfMedia].number == 2),
      (Func<bool>) (() => d[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Central),
      (Func<bool>) (() => d[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight),
      (Func<bool>) (() => d[DoctrineType.SeparationOfGovernmentBranches].number > 0),
      (Func<bool>) (() => d.TryGetValue(DoctrineType.CultOfPersonality, out doctrineState1) && doctrineState1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrineState1.number == 0),
      (Func<bool>) (() => d.TryGetValue(DoctrineType.FreedomInArt, out doctrineState2) && doctrineState2.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState2.number == 0),
      (Func<bool>) (() => d.TryGetValue(DoctrineType.JudicialPower, out doctrineState3) && doctrineState3.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState3.number == 0),
      (Func<bool>) (() => d.TryGetValue(DoctrineType.ChambersOfParliament, out doctrineState4) && doctrineState4.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState4.number == 2),
      (Func<bool>) (() => d.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineState5) && doctrineState5.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState5.number == 1),
      (Func<bool>) (() => d.TryGetValue(DoctrineType.RelationToReligion, out doctrineState6) && doctrineState6.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState6.number == 0),
      (Func<bool>) (() => gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 2)
    }.All<Func<bool>>((Func<Func<bool>, bool>) (condition => condition()));
  }
}
