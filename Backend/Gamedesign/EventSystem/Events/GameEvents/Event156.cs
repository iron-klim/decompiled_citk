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

[Event(156)]
public class Event156 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1989, 11, 7),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int num;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Romania];
    if (!this.IfThisEventWasEverDone(gameState) && country.activeInGame && (double) country.LiberalizationVector > 15.0 && country.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && !country.puppetOf.HasValue)
    {
      Country.GovernmentType? governmentType1 = country.governmentType;
      Country.GovernmentType governmentType2 = Country.GovernmentType.SocialismNationalSpecific;
      if (governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue)
        return gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO));
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    HashSet<Countries> countriesSet1 = new HashSet<Countries>()
    {
      Countries.Bulgaria,
      Countries.Moldavia,
      Countries.Ukraine,
      Countries.Hungary,
      Countries.Serbia,
      Countries.Yugoslavia
    };
    HashSet<Countries> countriesSet2 = new HashSet<Countries>();
    foreach (Countries key in countriesSet1)
    {
      Country country = gameState.countries[key];
      if (!country.activeInGame || country.hasBase != Country.BasesType.Soviet && country.puppetType > Country.PuppetType.UnderInfluence)
        countriesSet2.Add(key);
    }
    foreach (Countries countries in countriesSet2)
      countriesSet1.Remove(countries);
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType1 = gameState.countries[Countries.USSR].governmentType.Value;
    if (gameState.countries[Countries.Romania].hasBase != Country.BasesType.Soviet)
      unitOfWorkArray[0].AddCountryBase(gameState, Countries.Romania, Countries.USSR, true, true);
    if (gameState.countries[Countries.Albania].activeInGame)
    {
      Country.GovernmentType? governmentType2 = gameState.countries[Countries.Albania].governmentType;
      Country.GovernmentType governmentType3 = Country.GovernmentType.SocialismNationalSpecific;
      if (governmentType2.GetValueOrDefault() == governmentType3 & governmentType2.HasValue)
      {
        unitOfWorkArray[0].AddCountryRelations(gameState, 20f, Countries.Albania, change_name: true);
        unitOfWorkArray[0].AddDiplomacyVector(gameState, Countries.Albania, 5f, change_name: true);
      }
    }
    if (gameState.countries[Countries.China].activeInGame)
    {
      unitOfWorkArray[0].AddCountryRelations(gameState, 5f, Countries.China, change_name: true);
      unitOfWorkArray[0].AddDiplomacyVector(gameState, Countries.China, 5f, change_name: true);
    }
    unitOfWorkArray[0].AddCountryGovTypeRelationsByList(5f, new List<Country.GovernmentType>()
    {
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftNationalism
    });
    unitOfWorkArray[0].AddCountryGovTypeDipVectorByList(5f, new List<Country.GovernmentType>()
    {
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftNationalism
    });
    if (gameRules.authoritarian_left.Contains(governmentType1))
    {
      this.num = 0;
      unitOfWorkArray[1].AddCountryIdeology(gameState, Countries.Romania, Country.GovernmentType.ConservativeSocialism);
    }
    else if (gameRules.liberal_left.Contains(governmentType1))
    {
      this.num = 1;
      unitOfWorkArray[1].AddCountryIdeology(gameState, Countries.Romania, Country.GovernmentType.SocialistReformism);
    }
    else if (gameRules.liberal_right.Contains(governmentType1))
    {
      this.num = 2;
      unitOfWorkArray[1].AddCountryIdeology(gameState, Countries.Romania, Country.GovernmentType.LiberalProgressive, true);
    }
    else
    {
      this.num = 3;
      unitOfWorkArray[1].AddCountryIdeology(gameState, Countries.Romania, Country.GovernmentType.LiberalConservative, true);
    }
    if (!gameState.countries[Countries.Romania].puppetOf.HasValue)
    {
      unitOfWorkArray[0].AddChangePuppetType(gameState, Countries.Romania, Countries.USSR, Country.PuppetType.UnderInfluence, change_name2: true);
      unitOfWorkArray[1].AddChangePuppetType(gameState, Countries.Romania, Countries.USSR, Country.PuppetType.UnderInfluence, change_name2: true);
    }
    unitOfWorkArray[2].AddSpecialServicesLoyalty(-25f).AddMilitaryStaffLoyalty(-25f).AddCountryLiberalization(gameState, 40f, Countries.USSR).AddRadicalsPower(10f).AddLiberalizationLevel(5f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)))
      unitOfWorkArray[2].AddCountryMilitaryAllianceRels(gameState, -15f, Country.MilitaryAllianceType.WarsawPact);
    unitOfWorkArray[2].AddCountryIdeology(gameState, Countries.Romania, Country.GovernmentType.Centrism, true);
    unitOfWorkArray[3].AddSpecialServicesLoyalty(-30f).AddMilitaryStaffLoyalty(-25f).AddSpecialServices(-5f).AddRadicalsPower(25f).AddCountryLiberalization(gameState, 55f, Countries.USSR);
    unitOfWorkArray[3].AddCountryMilitaryAllianceRels(gameState, 15f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[3].AddCountryMilitaryAllianceRels(gameState, -15f, Country.MilitaryAllianceType.WarsawPact);
    unitOfWorkArray[3].AddCountryIdeology(gameState, Countries.Romania, Country.GovernmentType.Centrism, true);
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NeoTrotskyist
    });
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NeoTrotskyist
    });
    unitOfWorkArray[2].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    unitOfWorkArray[3].AddFactionLoyalNumByList(gameState, -15f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    conditionsFormatterArray1[3].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index < 2)
      {
        unitOfWorkArray[index].AddPoliticalPower(-70f).AddCombatability(-5f).AddCountryRelations(gameState, 15f, Countries.Romania).AddArmyQuantityLevel(-5f).AddMilitaryStaffLoyalty(-25f);
        unitOfWorkArray[index].AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO).AddCountryLiberalization(gameState, -5f, Countries.USSR, true);
        conditionsFormatterArray1[index].GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
        conditionsFormatterArray1[index].GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
        conditionsFormatterArray1[index].AddGeneralsLoyalCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        foreach (Countries countries in countriesSet1)
        {
          if (gameState.countries[countries].puppetType < Country.PuppetType.PuppetOtherState)
            conditionsFormatterArray2[index].AddCountryIsInOurCountryCondition(gameState, countries, true);
          else
            conditionsFormatterArray2[index].AddSovietMilitaryBaseCondition(gameState, countries, true);
        }
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        if (!conditionsFormatterArray1[index].Finalize().Item1 || !conditionsFormatterArray2[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      else if (index != 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        if (!conditionsFormatterArray1[index].Finalize().Item1)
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) LanguageManager.inst["events", $"events{this.Id}Adds{this.num}"]);
  }
}
