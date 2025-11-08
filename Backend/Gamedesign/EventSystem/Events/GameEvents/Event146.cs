using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(146)]
public class Event146 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 124,
    startDate = new DateTime(1992, 4, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.Ukraine].activeInGame || gameState.countries[Countries.Ukraine].puppetType >= Country.PuppetType.PuppetOtherState || gameState.regionsStorage[Regions.Crimea] != Countries.Ukraine)
      return false;
    return (double) gameState.LiberalizationLevel > 35.0 || (double) gameState.RadicalsPower > 35.0 || (double) gameState.countries[Countries.Ukraine].ForeignPolicyVector < 50.0 || gameState.countries[Countries.Ukraine].leaderType != 0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetCountryName(gameState, Countries.Ukraine, true), (object) CountryUtils.GetCountryName(gameState, Countries.Russia, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) CountryUtils.GetCountryName(gameState, Countries.Ukraine, true), (object) CountryUtils.GetCountryName(gameState, Countries.Russia, true));
    }
    conditionsFormatterArray[0].AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[0].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
    unitOfWorkArray[0].AddReserveAction(-25).AddCountryRelations(gameState, -25f, Countries.Ukraine, change_name: true).AddCountryRelations(gameState, 25f, Countries.Russia, change_name: true).AddDiplomacyVector(gameState, Countries.Russia, 25f, change_name: true).AddDiplomacyVector(gameState, Countries.Ukraine, -25f, change_name: true).AddUnityLevel(10f).AddSubjectPoliticLoyality(gameState, 10f, Countries.Russia).AddSubjectPoliticPower(gameState, 5f, Countries.Russia).AddSubjectPoliticLoyality(gameState, -15f, Countries.Ukraine).AddSubjectPoliticPower(gameState, -10f, Countries.Ukraine).AddRegionsCountryToCountry(gameState, Regions.Crimea, Countries.Russia, change_name: true, change_name2: true);
    conditionsFormatterArray[1].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 1, true).AddReserveCondition(gameState, 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[1].AddReserveAction(-15).AddCountryRelations(gameState, -50f, Countries.Ukraine, change_name: true).AddCountryRelations(gameState, 25f, Countries.Russia, change_name: true).AddDiplomacyVector(gameState, Countries.Russia, 25f, change_name: true).AddDiplomacyVector(gameState, Countries.Ukraine, -50f, change_name: true).AddUnityLevel(-5f).AddRadicalsPower(5f).AddSubjectPoliticLoyality(gameState, 10f, Countries.Russia).AddSubjectPoliticPower(gameState, 5f, Countries.Russia).AddSubjectPoliticLoyality(gameState, -25f, Countries.Ukraine).AddSubjectPoliticPower(gameState, -15f, Countries.Ukraine).AddRegionsCountryToCountry(gameState, Regions.Crimea, Countries.Russia, change_name: true, change_name2: true).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.NeoTrotskyist,
      Factions.Reformist
    });
    unitOfWorkArray[2].AddCountryRelations(gameState, 10f, Countries.Ukraine, change_name: true).AddCountryRelations(gameState, 10f, Countries.Russia, change_name: true).AddSubjectPoliticLoyality(gameState, 5f, Countries.Ukraine).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    });
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetCountryName(gameState, Countries.Ukraine, true), (object) CountryUtils.GetCountryName(gameState, Countries.Russia, true), (object) UnityEngine.Random.Range(55, 88), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 4));
  }
}
