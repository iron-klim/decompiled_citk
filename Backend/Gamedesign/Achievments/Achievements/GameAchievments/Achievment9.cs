using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(9)]
public class Achievment9 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    DoctrineState doctrineState1;
    DoctrineState doctrineState2;
    DoctrineState doctrineState3;
    DoctrineState doctrineState4;
    return gameState.doctrines.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineState1) && doctrineState1.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState1.number == 1 && gameState.doctrines.TryGetValue(DoctrineType.TradeUnions, out doctrineState2) && doctrineState2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState2.number == 1 && gameState.doctrines.TryGetValue(DoctrineType.Taxation, out doctrineState3) && doctrineState3.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState3.number == 0 && gameState.doctrines.TryGetValue(DoctrineType.TypeOfGovernment, out doctrineState4) && doctrineState4.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState4.number == 1;
  }
}
