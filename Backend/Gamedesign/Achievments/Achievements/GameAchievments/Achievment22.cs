using Backend.Gamedesign.DoctrinesSystem.Doctrines;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(22)]
public class Achievment22 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    DoctrineState doctrineState;
    return gameState.activeModificators.ContainsKey(46) && gameState.characters[gameState.gameCharacter].traits.Contains(Traits.ProLiberalDemocrat) && gameState.doctrines.TryGetValue(DoctrineType.TypeOfGovernment, out doctrineState) && doctrineState.branch == AbstractDoctrine.DoctrineBranchType.TopLeft && doctrineState.number == 2 && gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].number == 1 && gameState.acceptedDecisions.Contains(22);
  }
}
