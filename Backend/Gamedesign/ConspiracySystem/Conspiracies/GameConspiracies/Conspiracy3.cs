using Backend.Managers;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.Demotion)]
public class Conspiracy3 : AbstractConspiracy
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
    return (true, $"{$"{string.Format($"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -5, {LanguageManager.inst["conspiracy_desc", "else_pp"]} -10</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "summ"]} +15</color>, <color=red>{LanguageManager.inst["conspiracy_desc", "else"]} -5</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "chance"]}</color>\n{LanguageManager.inst["conspiracy_desc", "decline"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "decline_in_power"]}</color>")}\n{$"{LanguageManager.inst["conspiracy_desc", "reqs"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]} 100</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "lose_pp"]} -10%</color>\n{LanguageManager.inst["conspiracy_desc", "lost"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "relations_decline"]} -40</color>"}");
  }

  public override void EndConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    bool wasSuccessful)
  {
    base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
    if (!wasSuccessful)
      return;
    gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power *= 0.9f;
    ++gameState.characters[conspiracyInfo.leader.Value].Stress;
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].status != CharacterInfo.PoliticStatus.Alive || (double) conspiracyInfo.power < 0.0;
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    int num1 = 0;
    Characters? leader1 = conspiracyInfo.leader;
    Characters gameCharacter1 = gameState.gameCharacter;
    int powerChange;
    if (leader1.GetValueOrDefault() == gameCharacter1 & leader1.HasValue)
    {
      if ((double) gameState.PoliticalPower > 4.0)
        gameState.PoliticalPower -= 5f;
      else
        num1 -= 10;
      powerChange = (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Sum<Characters>((Func<Characters, float>) (mem => gameState.characters[mem].Power)) <= (double) gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power * 2.0 ? num1 - 5 : num1 + 15;
    }
    else
    {
      Characters? leader2 = conspiracyInfo.leader;
      Characters gameCharacter2 = gameState.gameCharacter;
      float num2 = leader2.GetValueOrDefault() == gameCharacter2 & leader2.HasValue || !conspiracyInfo.members.Contains(gameState.gameCharacter) ? 0.0f : 80f;
      powerChange = (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Sum<Characters>((Func<Characters, float>) (mem => gameState.characters[mem].Power)) + (double) num2 <= (double) gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power * 2.0 ? num1 - 5 : num1 + (3 * gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] + 1);
    }
    return powerChange;
  }
}
