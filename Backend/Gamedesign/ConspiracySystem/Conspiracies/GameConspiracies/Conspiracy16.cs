using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.ChangeFactionDem)]
public class Conspiracy16 : AbstractConspiracy
{
  public override bool AvalibleForPlayer => true;

  public override bool AvalibleWhenSpecialReqs => true;

  public override bool GetConditionsToSucced(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return !this.GetConditionsToStop(gameState, conspiracyInfo) && (double) conspiracyInfo.power >= 100.0;
  }

  public override bool GetConditionsToShow(GameState gameState, Characters target)
  {
    Factions factions = (Factions) (gameState.characters[target].traits.FirstOrDefault<Traits>((Func<Traits, bool>) (t => t >= Traits.ProSocialPatriot && t <= Traits.ProNationalDemocrat)) - 30);
    int leadingFaction = (int) HighCouncilUtils.GetLeadingFaction(gameState);
    return factions != Factions.NationalLiberal && (factions == Factions.SocialPatriot || factions == Factions.Reformist || factions == Factions.LiberalDemocracy);
  }

  public override (bool, string) GetStatusAndDescriptionForPlayer(
    GameState gameState,
    Characters target)
  {
    gameState.date.AddYears(5);
    (bool, string) tuple = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddPolitburoMemberCondition(gameState, target, false).AddCharacterLoyalCondition(gameState, target, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).Finalize();
    string str1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddPoliticalPower(-50f).AddIncomeSource(gameState, -5f).AddText($"{LanguageManager.inst["conspiracy_desc", "forEveryMember"]} <color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]}: +1</color>", "#006400").Finalize();
    string str2 = $"{$"{tuple.Item2}{LanguageManager.inst["conspiracy_desc", "twice"]}\n{str1}"}{LanguageManager.inst["conspiracy_desc", "reqs"]}\n<color=blue>{LanguageManager.inst["conspiracy_desc", "powerCons"]} 100</color>";
    string str3 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddCharacterTrait(target, Traits.ProNationalDemocrat, true).Finalize();
    string str4 = $"{str2}\n{LanguageManager.inst["conspiracy_desc", "res"]}\n{str3}";
    return (tuple.Item1, str4);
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
      CharacterInfo character = gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value];
      character.traits.Remove(character.traits.FirstOrDefault<Traits>((Func<Traits, bool>) (t => t >= Traits.ProSocialPatriot && t <= Traits.ProNationalDemocrat)));
      character.traits.Add(Traits.ProNationalDemocrat);
    }
    else
      base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || PoliticUtils.CalculateBotToPlayerRelations(conspiracyInfo.conspiracyPoliticTarget.Value, gameState, GameStateManager.inst.GameRules) < 70 || !gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].traits.Contains(Traits.ProSocialPatriot) && !gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].traits.Contains(Traits.ProReformist) && !gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].traits.Contains(Traits.ProLiberalDemocrat) || gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].traits.Contains(Traits.ProNationalDemocrat);
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    if (leader.GetValueOrDefault() == gameCharacter & leader.HasValue)
      gameState.PoliticalPower -= 50f;
    if ((double) conspiracyInfo.power > 100.0)
      conspiracyInfo.power = 100f;
    return conspiracyInfo.members.Count;
  }
}
