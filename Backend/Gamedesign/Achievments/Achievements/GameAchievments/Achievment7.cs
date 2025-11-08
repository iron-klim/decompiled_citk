using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(7)]
public class Achievment7 : GameAchievment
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
    DoctrineState doctrineState6;
    DoctrineState doctrineState7;
    if (!gameState.doctrines.TryGetValue(DoctrineType.CultOfPersonality, out doctrineState1) || doctrineState1.branch != AbstractDoctrine.DoctrineBranchType.BottomRight || doctrineState1.number != 2 || !gameState.doctrines.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineState2) || doctrineState2.branch != AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState2.number != 2 || !gameState.doctrines.TryGetValue(DoctrineType.LabourFreedoms, out doctrineState3) || doctrineState3.branch != AbstractDoctrine.DoctrineBranchType.Bottom || doctrineState3.number != 2 || !gameState.doctrines.TryGetValue(DoctrineType.TradeUnions, out doctrineState4) || doctrineState4.branch != AbstractDoctrine.DoctrineBranchType.BottomRight || doctrineState4.number != 2 || !gameState.doctrines.TryGetValue(DoctrineType.RelationToReligion, out doctrineState5) || doctrineState5.branch != AbstractDoctrine.DoctrineBranchType.Top || doctrineState5.number != 2 || !gameState.doctrines.TryGetValue(DoctrineType.ControlOfMedia, out doctrineState6) || doctrineState6.branch != AbstractDoctrine.DoctrineBranchType.Top || doctrineState6.number != 2 || !gameState.doctrines.TryGetValue(DoctrineType.FreedomInArt, out doctrineState7) || doctrineState7.branch != AbstractDoctrine.DoctrineBranchType.Top)
      return false;
    Country.GovernmentType? governmentType1 = gameState.countries[Countries.USSR].governmentType;
    Country.GovernmentType governmentType2 = Country.GovernmentType.ReactonaryAuthoritarian;
    return governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue;
  }
}
