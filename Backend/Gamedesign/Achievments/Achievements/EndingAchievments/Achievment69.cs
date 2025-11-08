#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.EndingAchievments;

[Achievment(69)]
public class Achievment69 : EndingAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    if (gameState.gameCharacter == Characters.Mavrodi)
    {
      Country.GovernmentType? governmentType1 = gameState.countries[gameState.playerCountry].governmentType;
      Country.GovernmentType governmentType2 = Country.GovernmentType.ClassicalLiberalism;
      if (governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue)
        return gameState.date.Year >= 2000;
    }
    return false;
  }
}
