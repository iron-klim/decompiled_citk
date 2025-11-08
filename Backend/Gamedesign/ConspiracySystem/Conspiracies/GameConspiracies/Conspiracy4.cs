using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.Murder)]
public class Conspiracy4 : AbstractConspiracy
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
    bool flag1 = gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number >= 2;
    bool flag2 = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].number >= 1;
    string str = $"{$"{$"{$"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(flag1 ? "#006400" : "#EA6144")}>{DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true)}</color>\n<color={(flag2 ? "#006400" : "#EA6144")}>{DoctrineUtils.GetNeedDoctrineString(DoctrineType.SeparationOfGovernmentBranches, AbstractDoctrine.DoctrineBranchType.Top, 1, true)}</color>"}\n{$"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -5\n<color=blue>{LanguageManager.inst["conspiracy_desc", "summ5"]} +10</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "chance"]}</color>\n{LanguageManager.inst["conspiracy_desc", "decline"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "decline_in_power"]}</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "reqs"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]} 100</color>"}"}\n{$"{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "leave"]}</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "lose_pp"]} = 0</color>\n{LanguageManager.inst["conspiracy_desc", "lost"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "relations_decline"]} -40</color>"}";
    return (flag1, str);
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
      gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power = 0.0f;
      PoliticUtils.RemovePolitician(gameState, conspiracyInfo.conspiracyPoliticTarget.Value);
      if (conspiracyInfo.conspiracyPoliticTarget.Value != Characters.Yeltsin)
        return;
      AchievmentUtils.AddAchievementCondition(gameState, 30, 1);
    }
    else if (wasSuccessful)
    {
      if (conspiracyInfo.status == ConspiracyInfo.ConspiracyStatus.NotNeedAnything)
      {
        conspiracyInfo.status = ConspiracyInfo.ConspiracyStatus.NeedEvent;
        gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].knownTraitors.Add(conspiracyInfo.leader.Value);
        EventManager.inst.ProccessEventImmediately(gameState, 14, false, false);
      }
      else
      {
        if (conspiracyInfo.status != ConspiracyInfo.ConspiracyStatus.EventDone)
          return;
        gameState.characters[conspiracyInfo.leader.Value].Stress += 25f;
        base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
      }
    }
    else
      base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].status != CharacterInfo.PoliticStatus.Alive || (double) conspiracyInfo.power < 0.0;
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
    {
      gameState.PoliticalPower -= 5f;
      return (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Sum<Characters>((Func<Characters, float>) (mem => gameState.characters[mem].Power)) > (double) gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].Power * 12.0 ? 10 : 0;
    }
    float num = conspiracyInfo.members.Contains(gameState.gameCharacter) ? (float) (80 /*0x50*/ + (gameState.characters[gameState.gameCharacter].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] - 3) * 10) : 0.0f;
    return (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Select(pol => new
    {
      SumIntr = PoliticUtils.GetPowerByIntrigue(gameState, gameState.characters[pol], 5f)
    }).Sum(mem => mem.SumIntr) + (double) num > (double) PoliticUtils.GetPowerByIntrigue(gameState, gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value], 5f) * 12.0 ? 2 * gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] + 1 : -5;
  }
}
