using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.PoliticResignation)]
public class Conspiracy1 : AbstractConspiracy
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
    bool hasValue = gameState.politicPositions[target].HasValue;
    string str = $"{$"{$"{string.Format($"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(hasValue ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "has_pos"]}</color>")}\n{$"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -5, {LanguageManager.inst["conspiracy_desc", "else_pp"]} -10</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "summ2"]} +10</color>, <color=red>{LanguageManager.inst["conspiracy_desc", "else"]} -5</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "chance"]}</color>\n{LanguageManager.inst["conspiracy_desc", "decline"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "decline_in_power"]}</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "reqs"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]} 100</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "lose_post"]}</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "lose_pp"]} -10%</color>\n{LanguageManager.inst["conspiracy_desc", "lost"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "relations_decline"]} -40</color>"}";
    return (hasValue, str);
  }

  public override void EndConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    bool wasSuccessful)
  {
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
    {
      base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
      if (!wasSuccessful)
        return;
      gameState.politicPositions[conspiracyInfo.conspiracyPoliticTarget.Value] = new PoliticPosition?();
      gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power *= 0.9f;
    }
    else if (wasSuccessful)
    {
      if (conspiracyInfo.status == ConspiracyInfo.ConspiracyStatus.NotNeedAnything)
      {
        conspiracyInfo.status = ConspiracyInfo.ConspiracyStatus.NeedEvent;
        EventManager.inst.ProccessEventImmediately(gameState, 29, false, false);
      }
      else
      {
        if (conspiracyInfo.status != ConspiracyInfo.ConspiracyStatus.EventDone)
          return;
        gameState.characters[conspiracyInfo.leader.Value].Stress += 10f;
        base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
      }
    }
    else
      base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].status != CharacterInfo.PoliticStatus.Alive || !gameState.politicPositions[conspiracyInfo.conspiracyPoliticTarget.Value].HasValue || (double) conspiracyInfo.power < 0.0;
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    int num1 = 0;
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    int powerChange;
    if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
    {
      if ((double) gameState.PoliticalPower > 4.0)
        gameState.PoliticalPower -= 5f;
      else
        num1 -= 10;
      powerChange = (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Sum<Characters>((Func<Characters, float>) (mem => gameState.characters[mem].Power)) <= (double) gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power * 6.0 ? num1 - 5 : num1 + 10;
    }
    else
    {
      float num2 = conspiracyInfo.members.Contains(gameState.gameCharacter) ? 80f + PoliticUtils.GetPowerByIntrigue(gameState, gameState.characters[gameState.gameCharacter], 10f) : 0.0f;
      powerChange = (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Select(pol => new
      {
        SumIntr = PoliticUtils.GetPowerByIntrigue(gameState, gameState.characters[pol], 5f)
      }).Sum(mem => mem.SumIntr) + (double) num2 <= (double) PoliticUtils.GetPowerByIntrigue(gameState, gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value], 5f) * 3.0 ? num1 - 5 : num1 + (2 * gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] + 1);
    }
    return powerChange;
  }
}
