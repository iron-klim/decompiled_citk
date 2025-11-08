using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(15)]
public class Event15 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 202,
    startDate = new DateTime(1985, 3, 11),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CanBeAddedOnlyManually => true;

  public override bool CheckConditions(GameState gameState)
  {
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.PutschAgainstThePlayer));
    if (conspiracyInfo == null || !conspiracyInfo.leader.HasValue || gameState.characters[conspiracyInfo.leader.Value].status != CharacterInfo.PoliticStatus.Alive)
      return false;
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    return !(leader.GetValueOrDefault() == gameCharacter & leader.HasValue);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    string leaderCallName = MinisterUtils.GetLeaderCallName(gameState, true);
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.PutschAgainstThePlayer));
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events15Title{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) == 0 ? 0 : 1)}"];
    string politicFullName = PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true);
    string str = string.Format(LanguageManager.inst["events", $"events15Adds{(int) PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value)}"], (object) leaderCallName, (object) politicFullName, (object) politicFullName, (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1);
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) == 0 ? "events15Desc0" : "events15Desc1"], (object) leaderCallName, (object) politicFullName, (object) str, (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1);
    eventDrawInfo.optionsCount = 6;
    eventDrawInfo.character = conspiracyInfo.leader;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      textFormatterArray[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      if (index < 5)
      {
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
        if (index == 3 || index == 4)
        {
          textFormatterArray[index].AddText(LanguageManager.inst["events", "events20Adds0"]);
          textFormatterArray[index].AddText(LanguageManager.inst["conspiracy_desc", "success"]);
        }
        textFormatterArray[index].AddText(LanguageManager.inst["events", "events15Adds12"]);
        textFormatterArray[index].AddText(LanguageManager.inst["events", "events15Adds10"], "#006400");
      }
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events15Answer{index}"];
      if (index < 5)
      {
        textFormatterArray[index].AddDeleteCharacter(gameState, conspiracyInfo.leader.Value, false);
        textFormatterArray[index].AddText($"{LanguageManager.inst["events", "events50Adds0"]}: {gameState.characters[conspiracyInfo.leader.Value].Age(gameState.date)}");
        textFormatterArray[index].AddText($"{"<sprite=15>" + LanguageManager.inst["conditions", "diplomacy"]}: {gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy]}");
        textFormatterArray[index].AddText($"{"<sprite=16>" + LanguageManager.inst["conditions", "intrigue"]}: {gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue]}");
        textFormatterArray[index].AddText($"{"<sprite=17>" + LanguageManager.inst["conditions", "thrift"]}: {gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Thrift]}");
        foreach (Traits trait in gameState.characters[conspiracyInfo.leader.Value].traits)
          textFormatterArray[index].AddText(string.Format($"<sprite={(int) (18 + trait)}>{LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}"));
        textFormatterArray[index].AddText(LanguageManager.inst["buttons_names", "buttons_infl"], "blue");
        textFormatterArray[index].AddText(LanguageManager.inst["events", "events15Adds9"], "#FF0000");
        textFormatterArray[index].AddText(LanguageManager.inst["events", "events15Adds10"], "#FF0000");
        textFormatterArray[index].AddPoliticalPower(-100f);
      }
    }
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = conditionsFormatterArray[0];
    GameState gameState1 = gameState;
    Characters? politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    int character0_1 = (int) politicPosition.Value;
    politicPosition = gameState.politicPositions[PoliticPosition.President];
    int character1_1 = (int) politicPosition.Value;
    ConspiracyInfo conspiracy1 = conspiracyInfo;
    conditionsFormatter1.AddCharacterConspiracyCondition(gameState1, (Characters) character0_1, (Characters) character1_1, conspiracy1, false);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = conditionsFormatterArray[0];
    GameState gameState2 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    int character1 = (int) politicPosition.Value;
    conditionsFormatter2.AddCharacterLoyalCondition(gameState2, (Characters) character1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[0].AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatterArray[0];
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    int character2 = (int) politicPosition.Value;
    textFormatter1.AddPoliticPower(5, (Characters) character2);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatterArray[0];
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    int character3 = (int) politicPosition.Value;
    textFormatter2.AddPoliticLoyality(-25, (Characters) character3);
    textFormatterArray[0].AddMilitaryStaffLoyalty(-30f);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatterArray[1];
    GameState gameState3 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int character0_2 = (int) politicPosition.Value;
    politicPosition = gameState.politicPositions[PoliticPosition.President];
    int character1_2 = (int) politicPosition.Value;
    ConspiracyInfo conspiracy2 = conspiracyInfo;
    conditionsFormatter3.AddCharacterConspiracyCondition(gameState3, (Characters) character0_2, (Characters) character1_2, conspiracy2, false);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatterArray[1];
    GameState gameState4 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int character4 = (int) politicPosition.Value;
    conditionsFormatter4.AddCharacterLoyalCondition(gameState4, (Characters) character4, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatterArray[1];
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    int character5 = (int) politicPosition.Value;
    textFormatter3.AddPoliticPower(5, (Characters) character5);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatterArray[1];
    politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int character6 = (int) politicPosition.Value;
    textFormatter4.AddPoliticLoyality(-25, (Characters) character6);
    textFormatterArray[1].AddSpecialServicesLoyalty(-30f);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter5 = conditionsFormatterArray[2];
    GameState gameState5 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
    int character0_3 = (int) politicPosition.Value;
    politicPosition = gameState.politicPositions[PoliticPosition.President];
    int character1_3 = (int) politicPosition.Value;
    ConspiracyInfo conspiracy3 = conspiracyInfo;
    conditionsFormatter5.AddCharacterConspiracyCondition(gameState5, (Characters) character0_3, (Characters) character1_3, conspiracy3, false);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter6 = conditionsFormatterArray[2];
    GameState gameState6 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
    int character7 = (int) politicPosition.Value;
    conditionsFormatter6.AddCharacterLoyalCondition(gameState6, (Characters) character7, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].AddOrderLevelCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatterArray[2];
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
    int character8 = (int) politicPosition.Value;
    textFormatter5.AddPoliticPower(5, (Characters) character8);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter6 = textFormatterArray[2];
    politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
    int character9 = (int) politicPosition.Value;
    textFormatter6.AddPoliticLoyality(-25, (Characters) character9);
    textFormatterArray[2].AddOrderLevel(-30f);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter7 = conditionsFormatterArray[3];
    GameState gameState7 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
    int character0_4 = (int) politicPosition.Value;
    politicPosition = gameState.politicPositions[PoliticPosition.President];
    int character1_4 = (int) politicPosition.Value;
    ConspiracyInfo conspiracy4 = conspiracyInfo;
    conditionsFormatter7.AddCharacterConspiracyCondition(gameState7, (Characters) character0_4, (Characters) character1_4, conspiracy4, false);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter8 = conditionsFormatterArray[3];
    GameState gameState8 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
    int character10 = (int) politicPosition.Value;
    conditionsFormatter8.AddCharacterLoyalCondition(gameState8, (Characters) character10, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].AddDefconCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
    conditionsFormatterArray[3].CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter7 = textFormatterArray[3];
    politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
    int character11 = (int) politicPosition.Value;
    textFormatter7.AddPoliticPower(5, (Characters) character11);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter8 = textFormatterArray[3];
    politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
    int character12 = (int) politicPosition.Value;
    textFormatter8.AddPoliticLoyality(-25, (Characters) character12);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter9 = conditionsFormatterArray[4];
    GameState gameState9 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    int character0_5 = (int) politicPosition.Value;
    politicPosition = gameState.politicPositions[PoliticPosition.President];
    int character1_5 = (int) politicPosition.Value;
    ConspiracyInfo conspiracy5 = conspiracyInfo;
    conditionsFormatter9.AddCharacterConspiracyCondition(gameState9, (Characters) character0_5, (Characters) character1_5, conspiracy5, false);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter10 = conditionsFormatterArray[4];
    GameState gameState10 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    int character13 = (int) politicPosition.Value;
    conditionsFormatter10.AddCharacterLoyalCondition(gameState10, (Characters) character13, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].AddUnityLevelCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[4].AddUnityLevel(-30f);
    textFormatterArray[4].AddSubjectRels(gameState, Countries.USSR, -25f, change_name: true);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter9 = textFormatterArray[4];
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    int character14 = (int) politicPosition.Value;
    textFormatter9.AddPoliticPower(5, (Characters) character14);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter10 = textFormatterArray[4];
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    int character15 = (int) politicPosition.Value;
    textFormatter10.AddPoliticLoyality(-25, (Characters) character15);
    textFormatterArray[5].AddText(string.Format(LanguageManager.inst["events", "events15Adds8"], (object) politicFullName));
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index < 5 && conditionsFormatterArray[index].Finalize().Item1)
        eventDrawInfo.optionsEnabled[index] = true;
      if (index < 5)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += "\n";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += textFormatterArray[index].Finalize();
    }
    eventDrawInfo.optionsEnabled[5] = true;
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President);
    string politicFullName = PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true);
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.PutschAgainstThePlayer));
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => conspiracyInfo.members.Contains(pol.Key))))
    {
      keyValuePair.Value.RelationsToPlayer -= 25f;
      keyValuePair.Value.Power -= 10f;
      gameState.politicPositions[keyValuePair.Key] = new PoliticPosition?();
    }
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => !conspiracyInfo.members.Contains(pol.Key))))
      keyValuePair.Value.RelationsToPlayer += 5f;
    Characters? leader = conspiracyInfo.leader;
    conspiracyInfo.status = ConspiracyInfo.ConspiracyStatus.EventDone;
    ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    gameState.PoliticalPower -= 100f;
    gameState.characters[conspiracyInfo.leader.Value].status = CharacterInfo.PoliticStatus.NotPresented;
    gameState.characters[conspiracyInfo.leader.Value].RelationsToPlayer -= 30f;
    gameState.characters[conspiracyInfo.leader.Value].Power -= 50f;
    string str1 = PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) == 0 ? "OneParty" : "Democratic";
    int num = 0;
    switch (choice)
    {
      case 0:
        gameState.characters[gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value].RelationsToPlayer -= 25f;
        gameState.characters[gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value].Power += 5f;
        gameState.MilitaryStaffLoyalty -= 30f;
        break;
      case 1:
        gameState.characters[gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value].RelationsToPlayer -= 25f;
        gameState.characters[gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value].Power += 5f;
        gameState.SpecialServicesLoyalty -= 30f;
        break;
      case 2:
        gameState.characters[gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value].RelationsToPlayer -= 25f;
        gameState.characters[gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value].Power += 5f;
        gameState.OrderLevel -= 30f;
        break;
      case 3:
        gameState.characters[gameState.politicPositions[PoliticPosition.ForeignSecretary].Value].RelationsToPlayer -= 25f;
        gameState.characters[gameState.politicPositions[PoliticPosition.ForeignSecretary].Value].Power += 5f;
        if ((double) gameState.WarheadsQuantity < 20.0 && (double) gameState.Combatability < 30.0 || gameState.USLoan + gameState.FraLoan + gameState.IMFLoan > 300)
        {
          num = 0;
          break;
        }
        num = 1;
        EndingsManager.inst.ExecuteEnding(9, gameState);
        break;
      case 4:
        gameState.characters[gameState.politicPositions[PoliticPosition.SecondSecretary].Value].RelationsToPlayer -= 25f;
        gameState.characters[gameState.politicPositions[PoliticPosition.SecondSecretary].Value].Power += 5f;
        gameState.UnityLevel -= 30f;
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
        {
          Countries? puppetOf = str.Value.puppetOf;
          Countries countries = Countries.USSR;
          return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && str.Value.puppetType < Country.PuppetType.PuppetOtherState;
        })))
          keyValuePair.Value.RelationshipWithPlayer -= 25f;
        if (PoliticUtils.CalculateAntimaidan(gameState))
        {
          num = 0;
          break;
        }
        num = 1;
        EndingsManager.inst.ExecuteEnding(9, gameState);
        break;
      case 5:
        EndingsManager.inst.ExecuteEnding(7, gameState);
        break;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    if (choice < 5 && num == 0)
      EventManager.inst.ProccessEventImmediately(gameState, 35, true);
    return string.Format(LanguageManager.inst["events", choice >= 3 || choice <= 4 ? $"events15Result{choice}{str1}var{num}" : $"events15Result{choice}{str1}"], (object) positionStringName, (object) politicFullName, (object) LanguageManager.inst["events", $"events15Adds{(int) PoliticUtils.GetFactionFromPolitician(gameState, leader.Value)}"]);
  }
}
