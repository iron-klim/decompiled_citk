using Backend.Gamedesign.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(56)]
public class Achievment56 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    foreach (Regions region in new HashSet<Regions>()
    {
      Regions.MainAzerbaijan,
      Regions.MainArmenia,
      Regions.MainGeorgia,
      Regions.MainKasakhstan,
      Regions.MainKyrgizia,
      Regions.MainTurkmenia,
      Regions.MainTajikistan,
      Regions.PashtunAfghanistan,
      Regions.GilanMazendaran,
      Regions.Tibet,
      Regions.MainMongolia,
      Regions.Manchuria,
      Regions.Qinghai,
      Regions.InnerMongolia
    })
    {
      if (republicsOfPlayerKeys.Contains(gameState.regionsStorage[region]))
        return false;
    }
    ModificatorState modificatorState;
    return !gameState.achievementsConditions.ContainsKey(33) && gameState.activeModificators.TryGetValue(93, out modificatorState) && modificatorState.level == 3 && gameState.countries[Countries.Britain].economyAlliance == gameState.countries[Countries.USSR].economyAlliance && gameState.countries[Countries.USSR].economyAlliance != Country.EconomyAllianceType.None && !gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c =>
    {
      if (c.Value.status != CharacterInfo.PoliticStatus.Alive)
        return false;
      Countries homeLand = c.Value.homeLand;
      int num;
      switch (homeLand)
      {
        case Countries.Kazakhstan:
        case Countries.Uzbekistan:
        case Countries.Kyrgizia:
        case Countries.Turkmenia:
        case Countries.Armenia:
        case Countries.Azerbaijan:
        case Countries.Georgia:
          num = 0;
          break;
        default:
          num = homeLand != Countries.Tajikistan ? 1 : 0;
          break;
      }
      return num == 0;
    }));
  }
}
