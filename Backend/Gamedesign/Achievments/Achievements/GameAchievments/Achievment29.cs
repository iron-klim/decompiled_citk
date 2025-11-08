#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(29)]
public class Achievment29 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (gameState.achievementsConditions.ContainsKey(29) && gameState.characters[gameState.gameCharacter].Age(gameState.date) < 80 /*0x50*/)
      gameState.achievementsConditions.Remove(29);
    int num;
    return gameState.characters[gameState.gameCharacter].Age(gameState.date) >= 80 /*0x50*/ && gameState.achievementsConditions.TryGetValue(29, out num) && num >= 80 /*0x50*/;
  }
}
