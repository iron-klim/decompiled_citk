using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class AchievmentUtils
{
  public static readonly HashSet<Difficulty> achievementsDifficulties = new HashSet<Difficulty>()
  {
    Difficulty.Realism,
    Difficulty.AntiSovietDream,
    Difficulty.Avalanche,
    Difficulty.Year1937,
    Difficulty.AntiRevisionism
  };

  public static bool CanUnlockAchievments(GameState gameState)
  {
    bool lastHeroMode = gameState.lastHeroMode;
    Difficulty difficulty = gameState.difficulty;
    bool flag1 = AchievmentUtils.achievementsDifficulties.Contains(difficulty);
    bool gameAfterTheEnding = gameState.continuedGameAfterTheEnding;
    bool flag2 = gameState.characters.ContainsKey(Characters.CustomCharacter) && !gameState.characters[Characters.CustomCharacter].customCharacterInfo.wasEnoughPoints;
    return !ModsManager.inst.IsCodeModLoaded & lastHeroMode & flag1 && !gameAfterTheEnding && !flag2;
  }

  public static void AddAchievementCondition(GameState gameState, int Id, int number, bool equal = false)
  {
    if (!gameState.achievementsConditions.ContainsKey(Id))
      gameState.achievementsConditions.Add(Id, 0);
    if (equal)
      gameState.achievementsConditions[Id] = number;
    else
      gameState.achievementsConditions[Id] += number;
  }
}
