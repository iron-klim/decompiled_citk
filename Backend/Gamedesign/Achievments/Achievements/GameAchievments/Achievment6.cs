using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(6)]
public class Achievment6 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    DoctrineState doctrineState;
    return Enumerable.Range(46, 4).All<int>((Func<int, bool>) (id => !gameState.activeModificators.ContainsKey(id))) && gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines.TryGetValue(DoctrineType.ChambersOfParliament, out doctrineState) && doctrineState.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrineState.number == 2;
  }
}
