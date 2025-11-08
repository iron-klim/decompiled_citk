using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(8)]
public class Achievment8 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    DoctrineState doctrineState1;
    DoctrineState doctrineState2;
    DoctrineState doctrineState3;
    DoctrineState doctrineState4;
    DoctrineState doctrineState5;
    DoctrineState doctrineState6;
    DoctrineState doctrineState7;
    return gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1 && gameState.doctrines.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineState1) && doctrineState1.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrineState1.number == 1 && gameState.doctrines.TryGetValue(DoctrineType.TypeOfGovernment, out doctrineState2) && doctrineState2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState2.number == 0 && gameState.doctrines.TryGetValue(DoctrineType.TradeUnions, out doctrineState3) && doctrineState3.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState3.number == 1 && gameState.doctrines.TryGetValue(DoctrineType.TradePolicy, out doctrineState4) && doctrineState4.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrineState4.number == 2 && gameState.doctrines.TryGetValue(DoctrineType.RelationToReligion, out doctrineState5) && doctrineState5.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState5.number == 1 && gameState.doctrines.TryGetValue(DoctrineType.AppointmentOfHeadOfState, out doctrineState6) && doctrineState6.branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines.TryGetValue(DoctrineType.ChambersOfParliament, out doctrineState7) && doctrineState7.branch == AbstractDoctrine.DoctrineBranchType.Top;
  }
}
