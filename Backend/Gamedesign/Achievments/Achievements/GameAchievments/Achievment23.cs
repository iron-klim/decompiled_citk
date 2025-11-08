#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(23)]
public class Achievment23 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    CharacterInfo character = gameState.characters[Characters.Yeltsin];
    if (character.status == CharacterInfo.PoliticStatus.Alive)
    {
      PoliticPosition? politicPosition1 = gameState.politicPositions[Characters.Yeltsin];
      PoliticPosition politicPosition2 = PoliticPosition.MinisterOfDefense;
      if (politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue)
        return character.traits.Contains(Traits.ProSocialPatriot) || character.traits.Contains(Traits.ProNeostalinist) || character.traits.Contains(Traits.ProConservative);
    }
    return false;
  }
}
