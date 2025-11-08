using Backend.Gamedesign.Utils;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.RelationshipImprovement)]
public class Conspiracy0 : AbstractConspiracy
{
  public override bool AvalibleForPlayer => true;

  public override bool AvalibleWhenSpecialReqs => false;

  public override bool GetConditionsToSucced(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return !this.GetConditionsToStop(gameState, conspiracyInfo) && (double) conspiracyInfo.power >= 100.0;
  }

  public override (bool, string) GetStatusAndDescriptionForPlayer(
    GameState gameState,
    Characters target)
  {
    bool flag = (double) target.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) < 100.0;
    string str = $"{$"{$"{string.Format($"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(flag ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "loyalty"]} 100</color>")}\n{$"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -5, {LanguageManager.inst["conspiracy_desc", "else_pp"]} -10</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "automatically"]} +10</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "reqs"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]} 100</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "add_loyalty"]} +15</color>"}";
    return (flag, str);
  }

  public override void EndConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    bool wasSuccessful)
  {
    base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
    if (!wasSuccessful)
      return;
    gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].RelationsToPlayer += 15f;
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].status != CharacterInfo.PoliticStatus.Alive || (double) conspiracyInfo.conspiracyPoliticTarget.Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) >= 100.0;
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    int powerChange = 10;
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
    {
      if ((double) gameState.PoliticalPower > 4.0)
        gameState.PoliticalPower -= 5f;
      else
        powerChange -= 10;
    }
    return powerChange;
  }
}
