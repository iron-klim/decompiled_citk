using Backend.Gamedesign.ConspiracySystem.Conspiracies;
using Backend.Gamedesign.ConspiracySystem.Utils;
using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class ConspiracyUtils
{
  public static float GetConspiracyMembersPowerSum(
    ConspiracyInfo conspiracyInfo,
    GameState gameState)
  {
    return conspiracyInfo.members.Sum<Characters>((Func<Characters, float>) (member => gameState.characters[member].Power));
  }

  public static bool IfFindConspiraciesButtonActive(GameState gameState)
  {
    int num1 = gameState.conspiracies.Count<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.wasFoundByKGB));
    bool flag = gameState.conspiracies.Count<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
    {
      Characters? leader = c.leader;
      Characters? politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      return !(leader.GetValueOrDefault() == politicPosition1.GetValueOrDefault() & leader.HasValue == politicPosition1.HasValue) && !c.members.Any<Characters>((Func<Characters, bool>) (member =>
      {
        if (gameState.characters[member].underSurveillance || member == gameState.gameCharacter)
          return true;
        int num3 = (int) member;
        Characters? politicPosition2 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int valueOrDefault = (int) politicPosition2.GetValueOrDefault();
        return num3 == valueOrDefault & politicPosition2.HasValue;
      })) || !c.wasFoundByKGB;
    })) > 0;
    Characters? politicPosition3 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    if (((!politicPosition3.HasValue ? 0 : ((double) gameState.PoliticalPower > 10.0 ? 1 : 0)) & (flag ? 1 : 0)) != 0)
    {
      politicPosition3 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      if ((double) politicPosition3.Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) > 50.0)
      {
        double num4 = (double) num1;
        Dictionary<Characters, CharacterInfo> characters1 = gameState.characters;
        politicPosition3 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int key1 = (int) politicPosition3.Value;
        int num5 = characters1[(Characters) key1].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
        Dictionary<Characters, CharacterInfo> characters2 = gameState.characters;
        politicPosition3 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int key2 = (int) politicPosition3.Value;
        int num6 = characters2[(Characters) key2].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy];
        double num7 = (double) (num5 + num6) / 2.0;
        if (num4 < num7)
          return true;
      }
    }
    return false;
  }

  public static (string header, string desc) GetFindConspiraciesButtonDescription(
    GameState gameState)
  {
    Characters? politicPosition1;
    double num1;
    if (!gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue)
    {
      gameState.activeModificators.ContainsKey(37);
      num1 = 0.0;
    }
    else
    {
      double num2 = (double) gameState.characters[gameState.politicPositions[PoliticPosition.President].Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
      Dictionary<Characters, CharacterInfo> characters = gameState.characters;
      politicPosition1 = gameState.politicPositions[PoliticPosition.President];
      int key = (int) politicPosition1.Value;
      double num3 = (double) characters[(Characters) key].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] / 2.0;
      num1 = num2 + num3;
    }
    float num4 = (float) num1;
    int num5 = gameState.conspiracies.Count<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.wasFoundByKGB));
    bool status = gameState.conspiracies.Count<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
    {
      Characters? leader = c.leader;
      Characters? politicPosition3 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      return !(leader.GetValueOrDefault() == politicPosition3.GetValueOrDefault() & leader.HasValue == politicPosition3.HasValue) && !c.members.Any<Characters>((Func<Characters, bool>) (member =>
      {
        if (gameState.characters[member].underSurveillance || member == gameState.gameCharacter)
          return true;
        int num7 = (int) member;
        Characters? politicPosition4 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int valueOrDefault = (int) politicPosition4.GetValueOrDefault();
        return num7 == valueOrDefault & politicPosition4.HasValue;
      })) || !c.wasFoundByKGB;
    })) > 0;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AndNoText);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = conditionsFormatter1;
    string text1 = $"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} - {LanguageManager.inst["politics_window", "has_position"]}";
    politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int num8 = politicPosition1.HasValue ? 1 : 0;
    conditionsFormatter2.AddCondition(text1, num8 != 0);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter1;
    string text2 = $"{LanguageManager.inst["politics_window", "politician_loyality"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} {LanguageManager.inst["politics_window", "is_more"]} 50";
    politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int num9;
    if (politicPosition1.HasValue)
    {
      politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      num9 = (double) politicPosition1.Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) > 50.0 ? 1 : 0;
    }
    else
      num9 = 0;
    conditionsFormatter3.AddCondition(text2, num9 != 0);
    conditionsFormatter1.AddCondition($"{LanguageManager.inst["politics_window", "noMoreCos"]} {num4}\n<color=#800080ff>({LanguageManager.inst["politics_window", "dependsonKGB"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true)})</color>", ((double) num5 < (double) num4 ? 1 : 0) != 0);
    conditionsFormatter1.AddCondition(LanguageManager.inst["politics_window", "moreThen0Cons"] ?? "", status);
    conditionsFormatter1.AddCondition($"<sprite=4> {LanguageManager.inst["politics_window", "more_pp"]} 50", (double) gameState.PoliticalPower >= 50.0);
    return (LanguageManager.inst["politics_window", "findCons"], conditionsFormatter1.Finalize().Item2);
  }

  public static void FindConspiraciesButtonClick(GameState gameState)
  {
    gameState.PoliticalPower -= 50f;
    IEnumerable<ConspiracyInfo> source = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
    {
      Characters? leader = c.leader;
      Characters? politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      return !(leader.GetValueOrDefault() == politicPosition1.GetValueOrDefault() & leader.HasValue == politicPosition1.HasValue) && !c.members.Any<Characters>((Func<Characters, bool>) (member =>
      {
        if (gameState.characters[member].underSurveillance || member == gameState.gameCharacter)
          return true;
        int num = (int) member;
        Characters? politicPosition2 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int valueOrDefault = (int) politicPosition2.GetValueOrDefault();
        return num == valueOrDefault & politicPosition2.HasValue;
      })) && !c.wasFoundByKGB;
    }));
    (source.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.type == ConspiracyType.PoliticResignation)) ?? source.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.type == ConspiracyType.ExclusionFromPolitics)) ?? source.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.type == ConspiracyType.Murder)) ?? source.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.type == ConspiracyType.PutschAgainstThePlayer)) ?? source.FirstOrDefault<ConspiracyInfo>()).wasFoundByKGB = true;
  }

  public static void AddConspiracyMemebr(ConspiracyInfo conspiracyInfo, Characters character)
  {
    if (conspiracyInfo.members.Contains(character))
      return;
    conspiracyInfo.members.Add(character);
  }

  public static bool RemoveConspiracyMemebr(ConspiracyInfo conspiracyInfo, Characters character)
  {
    if (conspiracyInfo.members.Contains(character))
      conspiracyInfo.members.Remove(character);
    Characters? leader = conspiracyInfo.leader;
    Characters characters = character;
    if (leader.GetValueOrDefault() == characters & leader.HasValue)
    {
      conspiracyInfo.leader = new Characters?();
      ConspiracyUtils.EndConspiracy(GameStateManager.inst.GameState, conspiracyInfo, false);
    }
    return conspiracyInfo.members.Count == 0;
  }

  public static void EndConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    bool wasSuccessful)
  {
    ConspiraciesManager.inst.GetConspiracy(conspiracyInfo.type).EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
  }

  public static bool RecalculateConspiracyInfo(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    bool flag = false;
    AbstractConspiracy conspiracy = ConspiraciesManager.inst.GetConspiracy(conspiracyInfo.type);
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !pol.Value.underSurveillance)
      {
        Characters? leader = conspiracyInfo.leader;
        Characters key1 = pol.Key;
        if (!(leader.GetValueOrDefault() == key1 & leader.HasValue))
        {
          Characters? conspiracyPoliticTarget = conspiracyInfo.conspiracyPoliticTarget;
          Characters key2 = pol.Key;
          if (!(conspiracyPoliticTarget.GetValueOrDefault() == key2 & conspiracyPoliticTarget.HasValue))
            return !conspiracyInfo.fobiddenToEnter.Contains(pol.Key);
        }
      }
      return false;
    })))
      gameState.ChangeMemberToConspiracy(keyValuePair.Key, GameStateManager.inst.GameRules, conspiracyInfo);
    Characters? leader1 = conspiracyInfo.leader;
    Characters gameCharacter1 = gameState.gameCharacter;
    if (!(leader1.GetValueOrDefault() == gameCharacter1 & leader1.HasValue))
    {
      if (conspiracyInfo.conspiracyPoliticTarget.HasValue)
      {
        if (conspiracyInfo.conspiracyPoliticTarget.HasValue)
        {
          Characters? conspiracyPoliticTarget = conspiracyInfo.conspiracyPoliticTarget;
          Characters gameCharacter2 = gameState.gameCharacter;
          if (!(conspiracyPoliticTarget.GetValueOrDefault() == gameCharacter2 & conspiracyPoliticTarget.HasValue))
            goto label_12;
        }
        else
          goto label_12;
      }
      gameState.RemoveExcessiveConspiracy(conspiracyInfo, GameStateManager.inst.GameRules);
    }
label_12:
    bool conditionsToStop = conspiracy.GetConditionsToStop(gameState, conspiracyInfo);
    bool conditionsToSucced = conspiracy.GetConditionsToSucced(gameState, conspiracyInfo);
    if (conditionsToStop)
      ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    else if (conditionsToSucced)
    {
      ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, true);
      if (conspiracyInfo.status == ConspiracyInfo.ConspiracyStatus.NotNeedAnything)
        flag = true;
    }
    return flag;
  }

  public static float RecalculateConspiracyPower(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return (float) ConspiraciesManager.inst.GetConspiracy(conspiracyInfo.type).GetPowerChange(gameState, conspiracyInfo);
  }

  public static void TickConspiracies(GameState gameState)
  {
    bool flag = true;
    List<ConspiracyInfo> conspiracyInfoList = new List<ConspiracyInfo>();
    while (flag)
    {
      flag = false;
      conspiracyInfoList.Clear();
      conspiracyInfoList.AddRange((IEnumerable<ConspiracyInfo>) gameState.conspiracies);
      foreach (ConspiracyInfo conspiracyInfo in conspiracyInfoList)
      {
        if (gameState.conspiracies.Contains(conspiracyInfo))
          flag |= ConspiracyUtils.RecalculateConspiracyInfo(gameState, conspiracyInfo);
      }
    }
    foreach (ConspiracyInfo conspiracyInfo in conspiracyInfoList)
    {
      if (gameState.conspiracies.Contains(conspiracyInfo))
      {
        float power = conspiracyInfo.power;
        conspiracyInfo.power += ConspiracyUtils.RecalculateConspiracyPower(gameState, conspiracyInfo);
        ConspiracyUtils.ChangeLastMonthCheck(conspiracyInfo, power);
      }
    }
    gameState.AddNewConspiracies(GameStateManager.inst.GameRules);
  }

  public static void ChangeLastMonthCheck(ConspiracyInfo cons, float last)
  {
    if ((double) last > (double) cons.power)
      cons.raisedLastStep = false;
    else
      cons.raisedLastStep = true;
  }

  public static void RemoveExcessiveConspiracy(
    this GameState gameState,
    ConspiracyInfo conspiracyInfo,
    GameRules gameRules)
  {
    if (!conspiracyInfo.leader.HasValue)
      throw new ArgumentException("Не может быть заговора без лидера");
    float relationsTo = conspiracyInfo.leader.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules);
    int num = (conspiracyInfo.members.Count - 1) * 5;
    if (conspiracyInfo.conspiracyPoliticTarget.HasValue && (double) relationsTo - (double) num > 30.0)
      ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    else if (conspiracyInfo.type == ConspiracyType.ChangeOfTheLaw)
    {
      if (gameState.doctrines[conspiracyInfo.conspiracyLawTarget.Value.Item1] == conspiracyInfo.conspiracyLawTarget.Value.Item2)
      {
        ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
      }
      else
      {
        (DoctrineType, DoctrineState) tuple = conspiracyInfo.conspiracyLawTarget.Value;
        List<(bool, string)> valueTupleList = new List<(bool, string)>();
        DoctrinesManager.inst.GetDoctrine(tuple.Item1).GetConditions(gameState, gameRules, tuple.Item2.branch, tuple.Item2.number, valueTupleList, true);
        if (!valueTupleList.Any<(bool, string)>((Func<(bool, string), bool>) (c => !c.Item1)))
          return;
        ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
      }
    }
    else if (!conspiracyInfo.conspiracyPoliticTarget.HasValue && (double) relationsTo - (double) num > 25.0)
    {
      ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    }
    else
    {
      if (conspiracyInfo.type != ConspiracyType.Murder || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.LegislationLaw].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.LegislationLaw].number == 2 || gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.JudicialPower].number == 2 || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.LawEnforcement].number == 1)
        return;
      ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    }
  }

  public static void ChangeMemberToConspiracy(
    this GameState gameState,
    Characters character,
    GameRules gameRules,
    ConspiracyInfo conspiracy)
  {
    if (gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
    {
      if (c.type != ConspiracyType.Demotion)
      {
        Characters? nullable = c.leader;
        Characters characters = character;
        if (nullable.GetValueOrDefault() == characters & nullable.HasValue)
        {
          nullable = c.conspiracyPoliticTarget;
          Characters? conspiracyPoliticTarget = conspiracy.conspiracyPoliticTarget;
          return nullable.GetValueOrDefault() == conspiracyPoliticTarget.GetValueOrDefault() & nullable.HasValue == conspiracyPoliticTarget.HasValue;
        }
      }
      return false;
    })).ToList<ConspiracyInfo>().Count > 0)
    {
      Characters? leader = conspiracy.leader;
      Characters characters = character;
      if (!(leader.GetValueOrDefault() == characters & leader.HasValue))
      {
        if (!conspiracy.members.Contains(character))
          return;
        ConspiracyUtils.RemoveConspiracyMemebr(conspiracy, character);
        return;
      }
    }
    Traits traits = gameState.characters[character].traits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat));
    float relationsTo = character.GetRelationsTo(gameState.gameCharacter, gameState, gameRules);
    List<ConspiracyInfo> list = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
    {
      if (c.type == conspiracy.type && c.conspiracyPoliticTarget.HasValue)
      {
        Characters? conspiracyPoliticTarget1 = c.conspiracyPoliticTarget;
        Characters? conspiracyPoliticTarget2 = conspiracy.conspiracyPoliticTarget;
        if (conspiracyPoliticTarget1.GetValueOrDefault() == conspiracyPoliticTarget2.GetValueOrDefault() & conspiracyPoliticTarget1.HasValue == conspiracyPoliticTarget2.HasValue)
          return c != conspiracy;
      }
      return false;
    })).ToList<ConspiracyInfo>();
    if (!conspiracy.members.Contains(character))
    {
      if (!gameState.CheckWishToJoinTheConspiracy(character, gameRules, conspiracy, list))
        return;
      ConspiracyUtils.AddConspiracyMemebr(conspiracy, character);
    }
    else if (conspiracy.type != ConspiracyType.PutschAgainstThePlayer && conspiracy.type != ConspiracyType.ChangeOfTheLaw)
    {
      if ((!gameState.characters[conspiracy.conspiracyPoliticTarget.Value].traits.Contains(traits) || (double) character.GetRelationsTo(conspiracy.conspiracyPoliticTarget.Value, gameState, gameRules) < 30.0) && (double) character.GetRelationsTo(conspiracy.conspiracyPoliticTarget.Value, gameState, gameRules) < 50.0)
        return;
      ConspiracyUtils.RemoveConspiracyMemebr(conspiracy, character);
    }
    else
    {
      if ((double) relationsTo <= 40.0)
        return;
      ConspiracyUtils.RemoveConspiracyMemebr(conspiracy, character);
    }
  }

  public static bool CheckWishToJoinTheConspiracy(
    this GameState gameState,
    Characters character,
    GameRules gameRules,
    ConspiracyInfo conspiracy,
    List<ConspiracyInfo> similarCons)
  {
    if (conspiracy.type == ConspiracyType.PutschAgainstThePlayer && (gameState.characters[character].traits.Contains(Traits.Compromise) || gameState.characters[character].traits.Contains(Traits.Peaceful)) || conspiracy.type == ConspiracyType.Murder && (gameState.characters[character].traits.Contains(Traits.Compromise) || gameState.characters[character].traits.Contains(Traits.Peaceful) || gameState.characters[character].traits.Contains(Traits.GlasnostActivist)) || conspiracy.type == ConspiracyType.ExclusionFromPolitics && (gameState.characters[character].traits.Contains(Traits.InefficientManager) || gameState.characters[character].traits.Contains(Traits.Peaceful)) || conspiracy.type == ConspiracyType.PoliticResignation && (gameState.characters[character].traits.Contains(Traits.Compromise) || gameState.characters[character].traits.Contains(Traits.EffectiveManager)) || similarCons.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.members.Contains(character))))
      return false;
    Traits traits = gameState.characters[character].traits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat));
    float relationsTo = character.GetRelationsTo(gameState.gameCharacter, gameState, gameRules);
    Factions factionFromPolitician = PoliticUtils.GetFactionFromPolitician(gameState, character);
    return conspiracy.type != ConspiracyType.PutschAgainstThePlayer && conspiracy.type != ConspiracyType.ChangeOfTheLaw && (double) gameState.characters[character].Power > 10.0 ? !gameState.characters[conspiracy.conspiracyPoliticTarget.Value].traits.Contains(traits) && (double) character.GetRelationsTo(conspiracy.conspiracyPoliticTarget.Value, gameState, gameRules) < 30.0 || (double) character.GetRelationsTo(conspiracy.conspiracyPoliticTarget.Value, gameState, gameRules) < 15.0 : conspiracy.type == ConspiracyType.ChangeOfTheLaw && (double) gameState.characters[character].Power > 15.0 && (double) relationsTo < 80.0 && DoctrineUtils.GetNextStepTowardsDoctrineState(gameState.doctrines[conspiracy.conspiracyLawTarget.Value.Item1], gameRules.targetDoctrines[conspiracy.conspiracyLawTarget.Value.Item1][factionFromPolitician], DoctrinesManager.inst.GetDoctrine(conspiracy.conspiracyLawTarget.Value.Item1)) == conspiracy.conspiracyLawTarget.Value.Item2 || conspiracy.type >= ConspiracyType.ChangeFactionSocPat && conspiracy.type <= ConspiracyType.ChangeFactionDem && (double) gameState.characters[character].Power > 20.0 && ((double) relationsTo > 50.0 || (double) character.GetRelationsTo(conspiracy.conspiracyPoliticTarget.Value, gameState, gameRules) > 50.0) && traits == (Traits) (conspiracy.type + 21) || PoliticUtils.GetFactionDistance(gameState.characters[character], gameState.characters[conspiracy.leader.Value]) <= 1 && (double) relationsTo < 50.0 && (double) gameState.characters[character].Power > 30.0;
  }

  public static void AddNewConspiracies(this GameState gameState, GameRules gameRules)
  {
    List<KeyValuePair<Characters, CharacterInfo>> list1 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).ToList<KeyValuePair<Characters, CharacterInfo>>();
    List<KeyValuePair<Characters, CharacterInfo>> list2 = list1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] > 0 && (double) pol.Value.Power > 25.0 && (double) pol.Value.Stress < 50.0 && !pol.Value.underSurveillance && !gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons =>
    {
      Characters? leader = cons.leader;
      Characters key = pol.Key;
      return leader.GetValueOrDefault() == key & leader.HasValue;
    })))).ToList<KeyValuePair<Characters, CharacterInfo>>();
    ConspiracyInfo conspiracyInfo = new ConspiracyInfo();
    int num1 = 0;
    List<KeyValuePair<Characters, CharacterInfo>> list3 = list1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => !gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons =>
    {
      Characters? conspiracyPoliticTarget = cons.conspiracyPoliticTarget;
      Characters key = pol.Key;
      return conspiracyPoliticTarget.GetValueOrDefault() == key & conspiracyPoliticTarget.HasValue;
    })))).ToList<KeyValuePair<Characters, CharacterInfo>>();
    Dictionary<Characters, int> dictionary = list1.Select<KeyValuePair<Characters, CharacterInfo>, (Characters, int)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters, int)>) (pol => (pol.Key, PoliticUtils.GetRankOfPoliticianByPower(gameState, pol.Key)))).ToDictionary<(Characters, int), Characters, int>((Func<(Characters, int), Characters>) (p => p.Key), (Func<(Characters, int), int>) (p => p.Rank));
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in list2)
    {
      KeyValuePair<Characters, CharacterInfo> currentPol = keyValuePair;
      int num2 = currentPol.Value.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
      Traits facTrait = currentPol.Value.traits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat));
      float relationsTo = currentPol.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules);
      int num3 = 0;
      List<(Characters?, CharacterInfo, float)> list4 = list3.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && (double) pol.Value.Power >= 25.0)).Select<KeyValuePair<Characters, CharacterInfo>, (Characters?, CharacterInfo, float)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters?, CharacterInfo, float)>) (pol => (new Characters?(pol.Key), pol.Value, currentPol.Key.GetRelationsTo(pol.Key, gameState, GameStateManager.inst.GameRules)))).Where<(Characters?, CharacterInfo, float)>((Func<(Characters?, CharacterInfo, float), bool>) (pol => (double) pol.Rel < 25.0 && (double) currentPol.Value.Power > (double) pol.Rel * 2.0 && !pol.Value.traits.Contains(facTrait))).OrderBy<(Characters?, CharacterInfo, float), float>((Func<(Characters?, CharacterInfo, float), float>) (pol => pol.Rel - pol.Value.Power)).ToList<(Characters?, CharacterInfo, float)>();
      if (dictionary[currentPol.Key] <= 20 && !gameState.characters[currentPol.Key].traits.Contains(Traits.Compromise) && !gameState.characters[currentPol.Key].traits.Contains(Traits.Peaceful))
      {
        if ((double) relationsTo < 50.0)
        {
          ConspiracyInfo againstThePlayer = ConspiracyUtils.GetPutschAgainstThePlayer(gameRules, gameState, relationsTo, currentPol, list1);
          if (againstThePlayer != null)
            ConspiracyUtils.CreateBottedConspiracy(gameState, againstThePlayer, currentPol.Value);
        }
        if (num3 < num2 && (double) relationsTo < 50.0)
        {
          ConspiracyInfo changeOfTheLaw = ConspiracyUtils.GetChangeOfTheLaw(gameRules, gameState, relationsTo, currentPol, list1);
          if (changeOfTheLaw != null)
            ConspiracyUtils.CreateBottedConspiracy(gameState, changeOfTheLaw, currentPol.Value);
        }
        if (num3 < num2 && num1 <= 2 || gameState.difficulty == Difficulty.Year1937)
        {
          ConspiracyInfo murderOrExclusion = ConspiracyUtils.GetMurderOrExclusion(gameRules, gameState, dictionary, currentPol, list1, list4);
          if (murderOrExclusion != null)
          {
            ConspiracyUtils.CreateBottedConspiracy(gameState, murderOrExclusion, currentPol.Value);
            ++num3;
          }
        }
      }
      if (num3 < num2 && !currentPol.Value.traits.Contains(Traits.Compromise) && !currentPol.Value.traits.Contains(Traits.EffectiveManager) && num1 <= 2)
      {
        ConspiracyInfo politicResignation = ConspiracyUtils.GetPoliticResignation(gameRules, gameState, currentPol, list1, list4);
        if (politicResignation != null)
        {
          ConspiracyUtils.CreateBottedConspiracy(gameState, politicResignation, currentPol.Value);
          ++num3;
        }
      }
      if (num3 > 0)
        ++num1;
      if ((double) currentPol.Value.RelationsToPlayer < 51.0 && num3 > 0)
        currentPol.Value.RelationsToPlayer += 5f;
      ConspiracyInfo demotion = ConspiracyUtils.GetDemotion(gameRules, gameState, currentPol, list1);
      if (demotion != null)
        ConspiracyUtils.CreateBottedConspiracy(gameState, demotion, currentPol.Value);
    }
  }

  private static ConspiracyInfo GetChangeOfTheLaw(
    GameRules gameRules,
    GameState gameState,
    float relToPlayer,
    KeyValuePair<Characters, CharacterInfo> currentPol,
    List<KeyValuePair<Characters, CharacterInfo>> alivePoliticians)
  {
    Factions fac = PoliticUtils.GetFactionFromPolitician(gameState, currentPol.Key);
    if ((double) alivePoliticians.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => (double) pol.Value.Power > 15.0 && (double) relToPlayer < 90.0)).Select<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo, bool)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo, bool)>) (pol => (pol.Key, pol.Value, pol.Value.traits.Contains((Traits) (fac + 30)) || fac + 30 < (Factions) 37 && pol.Value.traits.Contains((Traits) (fac + 31 /*0x1F*/)) || fac + 30 > (Factions) 30 && pol.Value.traits.Contains((Traits) (fac + 29))))).Sum<(Characters, CharacterInfo, bool)>((Func<(Characters, CharacterInfo, bool), float>) (pol => !pol.Za ? -pol.Value.Power : pol.Value.Power)) > 0.0)
    {
      List<\u003C\u003Ef__AnonymousType3<DoctrineType, DoctrineState, DoctrineState, List<(bool, string)>>> list = gameState.doctrines.Select(doc =>
      {
        AbstractDoctrine doctrine = DoctrinesManager.inst.GetDoctrine(doc.Key);
        DoctrineState towardsDoctrineState = DoctrineUtils.GetNextStepTowardsDoctrineState(doc.Value, gameRules.targetDoctrines[doc.Key][fac], doctrine);
        List<(bool, string)> conditions = new List<(bool, string)>();
        doctrine.GetConditions(gameState, gameRules, towardsDoctrineState.branch, towardsDoctrineState.number, conditions, true);
        return new
        {
          Key = doc.Key,
          Value = doc.Value,
          Res = towardsDoctrineState,
          Conditions = conditions
        };
      }).Where(x => x.Value != x.Res && !gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons =>
      {
        (DoctrineType, DoctrineState)? conspiracyLawTarget = cons.conspiracyLawTarget;
        DoctrineType key = x.Key;
        DoctrineState res = x.Res;
        bool hasValue = conspiracyLawTarget.HasValue;
        if (!hasValue)
          return false;
        if (!hasValue)
          return true;
        (DoctrineType, DoctrineState) valueOrDefault = conspiracyLawTarget.GetValueOrDefault();
        return valueOrDefault.Item1 == key && valueOrDefault.Item2 == res;
      })) && x.Conditions.All<(bool, string)>((Func<(bool, string), bool>) (c => c.Item1))).ToList();
      if (list.Count > 0)
      {
        var data = list.ElementAt(UnityEngine.Random.Range(0, list.Count));
        ConspiracyInfo tempConspiracy = new ConspiracyInfo()
        {
          type = ConspiracyType.ChangeOfTheLaw,
          leader = new Characters?(currentPol.Key),
          conspiracyLawTarget = new (DoctrineType, DoctrineState)?((data.Key, data.Res))
        };
        List<ConspiracyInfo> similarConspiracies = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
        {
          if (c.type == tempConspiracy.type)
          {
            (DoctrineType, DoctrineState)? conspiracyLawTarget1 = c.conspiracyLawTarget;
            (DoctrineType, DoctrineState)? conspiracyLawTarget2 = tempConspiracy.conspiracyLawTarget;
            bool hasValue = conspiracyLawTarget1.HasValue;
            int num;
            if (hasValue != conspiracyLawTarget2.HasValue)
              num = 0;
            else if (!hasValue)
            {
              num = 1;
            }
            else
            {
              (DoctrineType, DoctrineState) valueOrDefault1 = conspiracyLawTarget1.GetValueOrDefault();
              (DoctrineType, DoctrineState) valueOrDefault2 = conspiracyLawTarget2.GetValueOrDefault();
              num = valueOrDefault1.Item1 != valueOrDefault2.Item1 ? 0 : (valueOrDefault1.Item2 == valueOrDefault2.Item2 ? 1 : 0);
            }
            if (num != 0)
              return c != tempConspiracy;
          }
          return false;
        })).ToList<ConspiracyInfo>();
        if (alivePoliticians.Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && gameState.CheckWishToJoinTheConspiracy(pol.Key, gameRules, tempConspiracy, similarConspiracies))) > 5)
          return tempConspiracy;
      }
    }
    return (ConspiracyInfo) null;
  }

  private static ConspiracyInfo GetDemotion(
    GameRules gameRules,
    GameState gameState,
    KeyValuePair<Characters, CharacterInfo> currentPol,
    List<KeyValuePair<Characters, CharacterInfo>> alivePoliticians)
  {
    (Characters?, CharacterInfo, float) Enemy = alivePoliticians.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key)).Select<KeyValuePair<Characters, CharacterInfo>, (Characters?, CharacterInfo, float)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters?, CharacterInfo, float)>) (pol => (new Characters?(pol.Key), pol.Value, currentPol.Key.GetRelationsTo(pol.Key, gameState, GameStateManager.inst.GameRules)))).Where<(Characters?, CharacterInfo, float)>((Func<(Characters?, CharacterInfo, float), bool>) (pol => (double) pol.Rel < 90.0 && (double) pol.Value.Power >= (double) currentPol.Value.Power - 10.0 && (double) pol.Value.Power <= (double) currentPol.Value.Power + 10.0 && !gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons =>
    {
      Characters? conspiracyPoliticTarget = cons.conspiracyPoliticTarget;
      Characters? key = pol.Key;
      return conspiracyPoliticTarget.GetValueOrDefault() == key.GetValueOrDefault() & conspiracyPoliticTarget.HasValue == key.HasValue;
    })))).OrderBy<(Characters?, CharacterInfo, float), float>((Func<(Characters?, CharacterInfo, float), float>) (pol => pol.Rel)).ToList<(Characters?, CharacterInfo, float)>().FirstOrDefault<(Characters?, CharacterInfo, float)>();
    if (Enemy.Item1.HasValue)
    {
      ConspiracyInfo tempConspiracy = new ConspiracyInfo()
      {
        type = ConspiracyType.Demotion,
        leader = new Characters?(currentPol.Key),
        conspiracyPoliticTarget = new Characters?(Enemy.Item1.Value)
      };
      List<ConspiracyInfo> similarConspiracies = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
      {
        if (c.type == tempConspiracy.type)
        {
          Characters? conspiracyPoliticTarget1 = c.conspiracyPoliticTarget;
          Characters? conspiracyPoliticTarget2 = tempConspiracy.conspiracyPoliticTarget;
          if (conspiracyPoliticTarget1.GetValueOrDefault() == conspiracyPoliticTarget2.GetValueOrDefault() & conspiracyPoliticTarget1.HasValue == conspiracyPoliticTarget2.HasValue)
            return c != tempConspiracy;
        }
        return false;
      })).ToList<ConspiracyInfo>();
      if (alivePoliticians.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && pol.Key != Enemy.Item1.Value)).Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.CheckWishToJoinTheConspiracy(pol.Key, gameRules, tempConspiracy, similarConspiracies))) > 5)
        return tempConspiracy;
    }
    return (ConspiracyInfo) null;
  }

  private static ConspiracyInfo GetPoliticResignation(
    GameRules gameRules,
    GameState gameState,
    KeyValuePair<Characters, CharacterInfo> currentPol,
    List<KeyValuePair<Characters, CharacterInfo>> alivePoliticians,
    List<(Characters? Key, CharacterInfo Value, float Rel)> conspiracyTargets)
  {
    IEnumerable<(Characters?, CharacterInfo, float)> source = conspiracyTargets.Where<(Characters?, CharacterInfo, float)>((Func<(Characters?, CharacterInfo, float), bool>) (pol => gameState.politicPositions[pol.Key.Value].HasValue));
    (Characters?, CharacterInfo, float) myEnemy = source.FirstOrDefault<(Characters?, CharacterInfo, float)>((Func<(Characters?, CharacterInfo, float), bool>) (pol =>
    {
      PoliticPosition? desiredPosition = currentPol.Value.desiredPosition;
      PoliticPosition? politicPosition = gameState.politicPositions[pol.Key.Value];
      return desiredPosition.GetValueOrDefault() == politicPosition.GetValueOrDefault() & desiredPosition.HasValue == politicPosition.HasValue;
    }));
    if (!myEnemy.Item1.HasValue)
      myEnemy = source.FirstOrDefault<(Characters?, CharacterInfo, float)>();
    if (myEnemy.Item1.HasValue)
    {
      ConspiracyInfo tempConspiracy = new ConspiracyInfo()
      {
        type = ConspiracyType.PoliticResignation,
        leader = new Characters?(currentPol.Key),
        conspiracyPoliticTarget = new Characters?(myEnemy.Item1.Value)
      };
      List<ConspiracyInfo> similarConspiracies = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
      {
        if (c.type == tempConspiracy.type)
        {
          Characters? conspiracyPoliticTarget1 = c.conspiracyPoliticTarget;
          Characters? conspiracyPoliticTarget2 = tempConspiracy.conspiracyPoliticTarget;
          if (conspiracyPoliticTarget1.GetValueOrDefault() == conspiracyPoliticTarget2.GetValueOrDefault() & conspiracyPoliticTarget1.HasValue == conspiracyPoliticTarget2.HasValue)
            return c != tempConspiracy;
        }
        return false;
      })).ToList<ConspiracyInfo>();
      if (alivePoliticians.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && pol.Key != myEnemy.Item1.Value)).Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.CheckWishToJoinTheConspiracy(pol.Key, gameRules, tempConspiracy, similarConspiracies))) > 5)
        return tempConspiracy;
    }
    return (ConspiracyInfo) null;
  }

  private static ConspiracyInfo GetMurderOrExclusion(
    GameRules gameRules,
    GameState gameState,
    Dictionary<Characters, int> ranksOfPoliticians,
    KeyValuePair<Characters, CharacterInfo> currentPol,
    List<KeyValuePair<Characters, CharacterInfo>> alivePoliticians,
    List<(Characters? Key, CharacterInfo Value, float Rel)> conspiracyTargets)
  {
    if (gameState.difficulty == Difficulty.Year1937 || !gameState.characters[currentPol.Key].traits.Contains(Traits.GlasnostActivist) && (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.LegislationLaw].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.LegislationLaw].number == 2 || gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.JudicialPower].number == 2 || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.LawEnforcement].number == 1))
    {
      (Characters?, CharacterInfo, float) myEnemy = conspiracyTargets.FirstOrDefault<(Characters?, CharacterInfo, float)>((Func<(Characters?, CharacterInfo, float), bool>) (pol => (double) currentPol.Value.Power >= (double) pol.Value.Power - 5.0));
      if (myEnemy.Item1.HasValue)
      {
        ConspiracyInfo tempConspiracy = new ConspiracyInfo()
        {
          type = ConspiracyType.Murder,
          leader = new Characters?(currentPol.Key),
          conspiracyPoliticTarget = new Characters?(myEnemy.Item1.Value)
        };
        List<ConspiracyInfo> similarConspiracies = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
        {
          if (c.type == tempConspiracy.type)
          {
            Characters? conspiracyPoliticTarget1 = c.conspiracyPoliticTarget;
            Characters? conspiracyPoliticTarget2 = tempConspiracy.conspiracyPoliticTarget;
            if (conspiracyPoliticTarget1.GetValueOrDefault() == conspiracyPoliticTarget2.GetValueOrDefault() & conspiracyPoliticTarget1.HasValue == conspiracyPoliticTarget2.HasValue)
              return c != tempConspiracy;
          }
          return false;
        })).ToList<ConspiracyInfo>();
        if (alivePoliticians.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && pol.Key != myEnemy.Item1.Value)).Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.CheckWishToJoinTheConspiracy(pol.Key, gameRules, tempConspiracy, similarConspiracies))) > 5)
          return tempConspiracy;
      }
    }
    else
    {
      (Characters?, CharacterInfo, float) myEnemy = conspiracyTargets.FirstOrDefault<(Characters?, CharacterInfo, float)>((Func<(Characters?, CharacterInfo, float), bool>) (pol => ranksOfPoliticians[pol.Key.Value] > 10 && (double) currentPol.Value.Power >= (double) pol.Value.Power - 10.0));
      if (myEnemy.Item1.HasValue)
      {
        ConspiracyInfo tempConspiracy = new ConspiracyInfo()
        {
          type = ConspiracyType.ExclusionFromPolitics,
          leader = new Characters?(currentPol.Key),
          conspiracyPoliticTarget = new Characters?(myEnemy.Item1.Value)
        };
        List<ConspiracyInfo> similarConspiracies = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
        {
          if (c.type == tempConspiracy.type)
          {
            Characters? conspiracyPoliticTarget3 = c.conspiracyPoliticTarget;
            Characters? conspiracyPoliticTarget4 = tempConspiracy.conspiracyPoliticTarget;
            if (conspiracyPoliticTarget3.GetValueOrDefault() == conspiracyPoliticTarget4.GetValueOrDefault() & conspiracyPoliticTarget3.HasValue == conspiracyPoliticTarget4.HasValue)
              return c != tempConspiracy;
          }
          return false;
        })).ToList<ConspiracyInfo>();
        if (alivePoliticians.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && pol.Key != myEnemy.Item1.Value)).Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.CheckWishToJoinTheConspiracy(pol.Key, gameRules, tempConspiracy, similarConspiracies))) > 5)
          return tempConspiracy;
      }
    }
    return (ConspiracyInfo) null;
  }

  private static ConspiracyInfo GetPutschAgainstThePlayer(
    GameRules gameRules,
    GameState gameState,
    float relToPlayer,
    KeyValuePair<Characters, CharacterInfo> currentPol,
    List<KeyValuePair<Characters, CharacterInfo>> alivePoliticians)
  {
    ConspiracyInfo tempConspiracy = new ConspiracyInfo()
    {
      type = ConspiracyType.PutschAgainstThePlayer,
      leader = new Characters?(currentPol.Key),
      conspiracyPoliticTarget = new Characters?(gameState.gameCharacter)
    };
    List<ConspiracyInfo> similarConspiracies = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c =>
    {
      if (c.type == tempConspiracy.type)
      {
        Characters? conspiracyPoliticTarget1 = c.conspiracyPoliticTarget;
        Characters? conspiracyPoliticTarget2 = tempConspiracy.conspiracyPoliticTarget;
        if (conspiracyPoliticTarget1.GetValueOrDefault() == conspiracyPoliticTarget2.GetValueOrDefault() & conspiracyPoliticTarget1.HasValue == conspiracyPoliticTarget2.HasValue)
          return c != tempConspiracy;
      }
      return false;
    })).ToList<ConspiracyInfo>();
    return alivePoliticians.Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != currentPol.Key && gameState.CheckWishToJoinTheConspiracy(pol.Key, gameRules, tempConspiracy, similarConspiracies))) > 5 ? tempConspiracy : (ConspiracyInfo) null;
  }

  private static void CreateBottedConspiracy(
    GameState gameState,
    ConspiracyInfo cons,
    CharacterInfo charInfo)
  {
    cons.members.Add(cons.leader.Value);
    cons.power = 0.0f;
    charInfo.Stress += 5f;
    if (cons.type != ConspiracyType.Demotion)
      charInfo.Power -= 5f;
    gameState.conspiracies.Add(cons);
  }

  public static IEnumerable<ConspiracyInfo> GetVisibleConspiracies(this GameState gameState)
  {
    return gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (con => con.GetVisibilityStatus(gameState)));
  }

  public static bool GetVisibilityStatus(this ConspiracyInfo conspiracyInfo, GameState gameState)
  {
    return conspiracyInfo.members.Any<Characters>((Func<Characters, bool>) (member => gameState.characters[member].underSurveillance || member == gameState.gameCharacter)) || conspiracyInfo.wasFoundByKGB;
  }

  public static void StartNewPlayerConspiracy(
    GameState gameState,
    ConspiracyType conspiracyType,
    Characters target)
  {
    ConspiracyInfo conspiracyInfo = new ConspiracyInfo()
    {
      type = conspiracyType,
      conspiracyPoliticTarget = new Characters?(target)
    };
    conspiracyInfo.members.Add(gameState.gameCharacter);
    conspiracyInfo.leader = new Characters?(gameState.gameCharacter);
    conspiracyInfo.power = 0.0f;
    conspiracyInfo.dateStart = gameState.date;
    gameState.conspiracies.Add(conspiracyInfo);
  }

  public static (bool, string) CanCancelConspiracy(GameState gameState, ConspiracyInfo conspiracy)
  {
    Characters? leader = conspiracy.leader;
    Characters gameCharacter = gameState.gameCharacter;
    return (leader.GetValueOrDefault() == gameCharacter & leader.HasValue, string.Empty);
  }

  public static (bool, string) CanJoinConspiracy(GameState gameState, ConspiracyInfo conspiracy)
  {
    List<bool> boolList1 = new List<bool>();
    boolList1.Add(!conspiracy.members.Contains(gameState.gameCharacter));
    boolList1.Add(conspiracy.conspiracyPoliticTarget.HasValue);
    boolList1.Add(conspiracy.conspiracyPoliticTarget.HasValue && conspiracy.conspiracyPoliticTarget.Value != gameState.gameCharacter);
    PoliticPosition? politicPosition1;
    int num1;
    if (conspiracy.conspiracyPoliticTarget.HasValue)
    {
      politicPosition1 = gameState.politicPositions[conspiracy.conspiracyPoliticTarget.Value];
      PoliticPosition politicPosition2 = PoliticPosition.SecondSecretary;
      num1 = !(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue) ? 1 : 0;
    }
    else
      num1 = 0;
    boolList1.Add(num1 != 0);
    int num2;
    if (conspiracy.conspiracyPoliticTarget.HasValue)
    {
      politicPosition1 = gameState.politicPositions[conspiracy.conspiracyPoliticTarget.Value];
      PoliticPosition politicPosition3 = PoliticPosition.ChairmanOfTheKGB;
      num2 = !(politicPosition1.GetValueOrDefault() == politicPosition3 & politicPosition1.HasValue) ? 1 : 0;
    }
    else
      num2 = 0;
    boolList1.Add(num2 != 0);
    int num3;
    if (conspiracy.conspiracyPoliticTarget.HasValue)
    {
      politicPosition1 = gameState.politicPositions[conspiracy.conspiracyPoliticTarget.Value];
      PoliticPosition politicPosition4 = PoliticPosition.GRU;
      num3 = !(politicPosition1.GetValueOrDefault() == politicPosition4 & politicPosition1.HasValue) ? 1 : 0;
    }
    else
      num3 = 0;
    boolList1.Add(num3 != 0);
    List<bool> boolList2 = boolList1;
    return ((!boolList2.Contains(false) ? 1 : 0) != 0, $"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(boolList2[0] ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "not_contain"]}</color>\n<color={(boolList2[1] ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "has_target"]}</color>\n<color={(boolList2[2] ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "not_us"]}</color>\n<color={(boolList2[3] ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "does_not_have_post"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.SecondSecretary, true)}</color>\n<color={(boolList2[4] ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "does_not_have_post"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)}</color>\n<color={(boolList2[5] ? "#006400" : "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "does_not_have_post"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.GRU, true)}</color>");
  }

  public static List<Characters> GetPotentialConspiracyMembers(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    GameRules gameRules)
  {
    List<Characters> conspiracyMembers = new List<Characters>();
    foreach (KeyValuePair<Characters, CharacterInfo> character in gameState.characters)
    {
      if (character.Value.status == CharacterInfo.PoliticStatus.Alive && !conspiracyInfo.members.Contains(character.Key) && gameState.gameCharacter != character.Key && conspiracyInfo.conspiracyPoliticTarget.Value != character.Key && ((double) character.Key.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 90.0 || (double) character.Key.GetRelationsTo(conspiracyInfo.conspiracyPoliticTarget.Value, gameState, gameRules) < 50.0))
        conspiracyMembers.Add(character.Key);
    }
    return conspiracyMembers;
  }

  public static void InviteToConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    Characters character)
  {
    gameState.PoliticalPower -= (float) (int) gameState.characters[character].Power;
    conspiracyInfo.members.Add(character);
  }

  public static (bool status, string desc) InviteToConspiracyButtonStatus(
    GameState gameState,
    ConspiracyInfo conspiracy,
    Characters character)
  {
    (bool, string) tuple = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddPoliticalPowerCondition(gameState, (int) gameState.characters[character].Power, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 51f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).Finalize();
    return (tuple.Item1, tuple.Item2);
  }

  public static bool AskToLeaveConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    Characters character)
  {
    Characters? leader = conspiracyInfo.leader;
    Characters characters = character;
    if (!(leader.GetValueOrDefault() == characters & leader.HasValue))
    {
      conspiracyInfo.fobiddenToEnter.Add(character);
      ConspiracyUtils.RemoveConspiracyMemebr(conspiracyInfo, character);
      gameState.PoliticalPower -= (float) (int) ((double) gameState.characters[character].Power / 10.0);
      return false;
    }
    gameState.PoliticalPower -= (float) (int) ((double) gameState.characters[character].Power / 2.0);
    ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    return true;
  }

  public static (bool, string) AskToLeaveConspiracyButtonStatus(
    GameState gameState,
    ConspiracyInfo conspiracy,
    Characters character)
  {
    if (conspiracy.members.Count > 1)
    {
      List<bool> boolList1 = new List<bool>();
      boolList1.Add(conspiracy.members.Contains(character));
      Characters? leader = conspiracy.leader;
      Characters characters = character;
      boolList1.Add(!(leader.GetValueOrDefault() == characters & leader.HasValue));
      boolList1.Add((double) gameState.PoliticalPower >= (double) (int) ((double) gameState.characters[character].Power / 10.0));
      boolList1.Add((double) gameState.SpecialServicesLoyalty > 70.0);
      boolList1.Add((double) gameState.SpecialServices > 70.0);
      List<bool> boolList2 = boolList1;
      return ((!boolList2.Contains(false) ? 1 : 0) != 0, $"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(boolList2[0] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "contain"]}</color>\n<color={(boolList2[1] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "moreThan0Members"]}</color>\n<color={(boolList2[2] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "pp_more"]} {(int) ((double) gameState.characters[character].Power / 2.0)}</color>\n<color={(boolList2[3] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "kgb_loy"]} 70</color>\n<color={(boolList2[4] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "kgb_pow"]} 70</color>\n{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -{(ValueType) (float) ((double) gameState.characters[character].Power / 2.0)}</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "leave_conspiracy"]}</color>");
    }
    List<bool> boolList = new List<bool>()
    {
      conspiracy.members.Contains(character),
      (double) gameState.PoliticalPower >= (double) (int) ((double) gameState.characters[character].Power / 2.0),
      (double) gameState.SpecialServicesLoyalty > 70.0,
      (double) gameState.SpecialServices > 70.0
    };
    return ((!boolList.Contains(false) ? 1 : 0) != 0, $"{LanguageManager.inst["conspiracy_desc", "availability"]}\n<color={(boolList[0] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "contain"]}</color>\n<color={(boolList[1] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "pp_more"]} {(int) ((double) gameState.characters[character].Power / 2.0)}</color>\n<color={(boolList[2] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "kgb_loy"]}</color> 70\n<color={(boolList[3] ? (object) "#006400" : (object) "#EA6144")}>{LanguageManager.inst["conspiracy_desc", "kgb_pow"]}</color> 70\n{LanguageManager.inst["conspiracy_desc", "res"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -{(ValueType) (float) ((double) gameState.characters[character].Power / 2.0)}</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "leave_conspiracy"]}</color>");
  }

  public static string GetConspiracyName(GameState gameState, ConspiracyInfo conspiracy)
  {
    Characters? leader = conspiracy.leader;
    Characters gameCharacter = gameState.gameCharacter;
    return !(leader.GetValueOrDefault() == gameCharacter & leader.HasValue) ? (conspiracy.conspiracyPoliticTarget.HasValue ? string.Format(LanguageManager.inst["politics_window", "sample_conspiracy_against"], (object) LanguageManager.inst["politics_names", $"pol{(int) conspiracy.conspiracyPoliticTarget.Value}"], (object) LanguageManager.inst["conspiracy_type_names", $"type{(int) conspiracy.type}"]) : string.Format(LanguageManager.inst["politics_window", "sample_conspiracy"], (object) LanguageManager.inst["conspiracy_type_names", $"type{(int) conspiracy.type}"])) : (conspiracy.conspiracyPoliticTarget.HasValue ? string.Format(LanguageManager.inst["politics_window", "our_conspiracy_against"], (object) LanguageManager.inst["politics_names", $"pol{(int) conspiracy.conspiracyPoliticTarget.Value}"], (object) LanguageManager.inst["conspiracy_type_names", $"type{(int) conspiracy.type}"]) : string.Format(LanguageManager.inst["politics_window", "our_conspiracy"], (object) LanguageManager.inst["conspiracy_type_names", $"type{(int) conspiracy.type}"]));
  }

  public static List<(bool avaliability, string desc, ConspiracyType type)> GetPossibleConspiraciesByPlayer(
    GameState gameState,
    Characters character)
  {
    if (GameStateManager.inst.GameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (conspiracy =>
    {
      Characters? leader = conspiracy.leader;
      Characters gameCharacter = GameStateManager.inst.GameState.gameCharacter;
      if (!(leader.GetValueOrDefault() == gameCharacter & leader.HasValue))
        return false;
      Characters? conspiracyPoliticTarget = conspiracy.conspiracyPoliticTarget;
      Characters characters = character;
      return conspiracyPoliticTarget.GetValueOrDefault() == characters & conspiracyPoliticTarget.HasValue;
    })))
      return new List<(bool, string, ConspiracyType)>();
    return character == gameState.gameCharacter ? new List<(bool, string, ConspiracyType)>() : ConspiraciesManager.inst.GetConspiracyTypesAvalibleForPlayer(gameState, character).Select<ConspiracyType, (bool, string, ConspiracyType)>((Func<ConspiracyType, (bool, string, ConspiracyType)>) (type =>
    {
      (bool, string) descriptionForPlayer = ConspiraciesManager.inst.GetConspiracy(type).GetStatusAndDescriptionForPlayer(gameState, character);
      return (descriptionForPlayer.Item1, descriptionForPlayer.Item2, type);
    })).ToList<(bool, string, ConspiracyType)>();
  }
}
