using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(158)]
public class Event158 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1991, 5, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || gameState.countries[Countries.Mongolia].puppetType <= Country.PuppetType.EqualState || !GameStateManager.inst.GameRules.authoritarian_left.Contains(gameState.countries[Countries.Mongolia].governmentType.Value))
      return false;
    return DoctrineUtils.IsOneParty(gameState) || !DoctrineUtils.IsPlannedEconomy(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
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
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray[0].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddSovietMilitaryBaseCondition(gameState, Countries.Mongolia, true);
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    });
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.NationalLiberal
    });
    unitOfWorkArray[0].AddDiplomacyVector(gameState, Countries.Mongolia, -15f);
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    });
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.NationalLiberal
    });
    unitOfWorkArray[1].AddDiplomacyVector(gameState, Countries.Mongolia, -30f).AddSpecialServices(-30f).AddCountryLiberalization(gameState, -10f, Countries.USSR);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index != 2)
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
      else
      {
        eventDrawInfo.optionsNamesAlt[index] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n</color>";
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}{LanguageManager.inst["events", "events158Adds0"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray[index].FinalizeInColor();
      }
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    int num1 = 0;
    if (choice == 2)
    {
      int num2 = 0;
      int num3 = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == gameState.countries[Countries.USSR].economyAlliance)) <= 15 ? (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == gameState.countries[Countries.USSR].economyAlliance)) <= 10 ? (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == gameState.countries[Countries.USSR].economyAlliance)) <= 5 ? num2 - 5 : num2 + 1) : num2 + 2) : num2 + 3;
      int num4 = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == gameState.countries[Countries.USSR].militaryAlliance)) <= 10 ? (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == gameState.countries[Countries.USSR].militaryAlliance)) <= 7 ? (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == gameState.countries[Countries.USSR].militaryAlliance)) <= 4 ? num3 - 5 : num3 + 1) : num3 + 2) : num3 + 3;
      int num5 = (double) StatisticUtils.GetIPI(gameState) <= (double) gameState.AmericanEconomyLevel / 10.0 ? num4 - 2 : num4 + 2;
      int message = gameState.countries[Countries.Mongolia].hasBase != Country.BasesType.Soviet ? num5 - 2 : num5 + 2;
      Debug.Log((object) message);
      num1 = message <= 7 ? (message <= 3 ? 2 : 1) : 0;
      GameRules gameRules = GameStateManager.inst.GameRules;
      List<Country.GovernmentType> list1 = gameRules.authoritarian_left.ToList<Country.GovernmentType>();
      List<Country.GovernmentType> list2 = gameRules.authoritarian_right.ToList<Country.GovernmentType>();
      List<Country.GovernmentType> list3 = gameRules.liberal_left.ToList<Country.GovernmentType>();
      List<Country.GovernmentType> list4 = gameRules.liberal_right.ToList<Country.GovernmentType>();
      Country country1 = gameState.countries[Countries.Mongolia];
      Country country2 = gameState.countries[gameState.playerCountry];
      list3.Remove(Country.GovernmentType.ConstructingCommunism);
      switch (num1)
      {
        case 0:
          country1.governmentType = new Country.GovernmentType?(gameState.countries[Countries.USSR].governmentType.Value);
          country1.ForeignPolicyVector = 90f;
          country1.RelationshipWithPlayer = 90f;
          break;
        case 1:
          country1.ForeignPolicyVector = 75f;
          country1.RelationshipWithPlayer = 75f;
          Countries? puppetOf = country1.puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
            country1.puppetType = Country.PuppetType.UnderInfluence;
          country1.hasBase = Country.BasesType.None;
          country1.militaryAlliance = Country.MilitaryAllianceType.OfficialNeutrality;
          if (list1.Contains(country2.governmentType.Value))
          {
            list1.Remove(country2.governmentType.Value);
            country1.governmentType = new Country.GovernmentType?(list1[UnityEngine.Random.Range(0, list1.Count)]);
          }
          else if (list2.Contains(country2.governmentType.Value))
          {
            list2.Remove(country2.governmentType.Value);
            country1.governmentType = new Country.GovernmentType?(list2[UnityEngine.Random.Range(0, list2.Count)]);
          }
          else if (list3.Contains(country2.governmentType.Value))
          {
            list3.Remove(country2.governmentType.Value);
            country1.governmentType = new Country.GovernmentType?(list3[UnityEngine.Random.Range(0, list3.Count)]);
          }
          else if (list4.Contains(country2.governmentType.Value))
          {
            list4.Remove(country2.governmentType.Value);
            country1.governmentType = new Country.GovernmentType?(list4[UnityEngine.Random.Range(0, list4.Count)]);
          }
          country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country1.governmentType.Value);
          break;
        case 2:
          country1.ForeignPolicyVector = 50f;
          country1.RelationshipWithPlayer = 50f;
          country1.hasBase = Country.BasesType.None;
          country1.puppetType = Country.PuppetType.None;
          country1.puppetOf = new Countries?();
          country1.economyAlliance = Country.EconomyAllianceType.None;
          country1.militaryAlliance = Country.MilitaryAllianceType.OfficialNeutrality;
          if (list1.Contains(country2.governmentType.Value) || list3.Contains(country2.governmentType.Value))
            country1.governmentType = new Country.GovernmentType?(list4[UnityEngine.Random.Range(0, list4.Count)]);
          else if (list2.Contains(country2.governmentType.Value) || list4.Contains(country2.governmentType.Value))
            country1.governmentType = new Country.GovernmentType?(list3[UnityEngine.Random.Range(0, list3.Count)]);
          country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country1.governmentType.Value);
          break;
      }
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) string.Format(LanguageManager.inst["events", $"events{this.Id}Elections{num1}"], (object) CountryUtils.GetPartyName(gameState, Countries.Mongolia, gameState.countries[Countries.Mongolia].rulingPartyName).Item1));
  }
}
