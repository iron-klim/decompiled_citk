using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(3)]
public class Achievment3 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (gameState.gameCharacter == Characters.Romanov)
    {
      Country.GovernmentType? governmentType1 = gameState.countries[Countries.USSR].governmentType;
      Country.GovernmentType governmentType2 = Country.GovernmentType.RightPopulism;
      DoctrineState doctrineState1;
      DoctrineState doctrineState2;
      if (governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue && gameState.doctrines.TryGetValue(DoctrineType.TypeOfGovernment, out doctrineState1) && doctrineState1.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState1.number == 2 && gameState.doctrines.TryGetValue(DoctrineType.InternationalDepartment, out doctrineState2) && doctrineState2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
        return doctrineState2.number == 1;
    }
    return false;
  }
}
