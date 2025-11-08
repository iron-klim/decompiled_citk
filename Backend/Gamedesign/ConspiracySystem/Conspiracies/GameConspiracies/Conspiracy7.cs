using Backend.Managers;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.MakeStress)]
public class Conspiracy7 : AbstractConspiracy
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
    bool flag = gameState.characters[target].monthsOfIllness <= 0;
    string str = $"{$"{$"{string.Format($"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(flag ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "noIlness"]}</color>")}\n{$"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -5, {LanguageManager.inst["conspiracy_desc", "else_pp"]} -10</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "summ2"]} +5</color>, <color=red>{LanguageManager.inst["conspiracy_desc", "else"]} -5</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "chance"]}</color>\n{LanguageManager.inst["conspiracy_desc", "decline"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "decline_in_power"]}</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "reqs"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]} 100</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "getIllness"]}</color>\n<color=red>{LanguageManager.inst["conspiracy_desc", "relations_decline"]} -25</color>\n{LanguageManager.inst["conspiracy_desc", "lost"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "relations_decline"]} -40</color>"}";
    return (flag, str);
  }

  public override void EndConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    bool wasSuccessful)
  {
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    if (!(leader.GetValueOrDefault() == gameCharacter & leader.HasValue))
      return;
    base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
    CharacterInfo character = gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value];
    if (wasSuccessful)
    {
      character.monthsOfIllness += 12;
      character.Stress += 12f;
      character.RelationsToPlayer -= 25f;
    }
    else
      character.RelationsToPlayer -= 40f;
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].status != CharacterInfo.PoliticStatus.Alive || !gameState.politicPositions[conspiracyInfo.conspiracyPoliticTarget.Value].HasValue || (double) conspiracyInfo.power < 0.0;
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    int powerChange = 0;
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
    {
      if ((double) gameState.PoliticalPower > 4.0)
        gameState.PoliticalPower -= 5f;
      else
        powerChange -= 10;
      if ((double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Sum<Characters>((Func<Characters, float>) (mem => gameState.characters[mem].Power)) > (double) gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power * 6.0)
        powerChange += 5;
      else
        powerChange -= 5;
    }
    return powerChange;
  }
}
