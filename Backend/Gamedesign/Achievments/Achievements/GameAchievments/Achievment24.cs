using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(24)]
public class Achievment24 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    ModificatorState modificatorState;
    return gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 3 && DoctrineUtils.IsTransisitionalEconomy(gameState) && CountryUtils.GetRegionsOfCountry(gameState, Countries.USSR).Contains(Regions.Tibet);
  }
}
