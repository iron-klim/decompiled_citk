using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(10)]
public class Achievment10 : GameAchievment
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
    DoctrineState doctrineState5;
    return gameState.doctrines.TryGetValue(DoctrineType.Taxation, out doctrineState1) && doctrineState1.branch == AbstractDoctrine.DoctrineBranchType.Central && gameState.doctrines.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineState2) && doctrineState2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrineState2.number == 2 && gameState.doctrines.TryGetValue(DoctrineType.TradeUnions, out doctrineState3) && doctrineState3.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrineState3.number > 0 && gameState.doctrines.TryGetValue(DoctrineType.TradePolicy, out doctrineState4) && doctrineState4.branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines.TryGetValue(DoctrineType.PricingPolicy, out doctrineState5) && doctrineState5.branch == AbstractDoctrine.DoctrineBranchType.Bottom && (double) gameState.FreedomLevel > 80.0;
  }
}
