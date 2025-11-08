using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(5)]
public class Achievment5 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    DoctrineState doctrineState;
    return gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.achievementsConditions.ContainsKey(5) && gameState.doctrines.TryGetValue(DoctrineType.TypeOfGovernment, out doctrineState) && doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState.number == 2;
  }
}
