using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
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

[Event(17)]
public class Event17 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 200,
    startDate = new DateTime(1985, 4, 1),
    endDate = DateTime.MaxValue,
    isCrisis = true,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };
  private Countries selected_country;
  private int alliance;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue && gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Key != gameState.playerCountry && cou.Value.activeInGame && cou.Value.puppetType > Country.PuppetType.EqualState && CountryUtils.ShouldRelationsBeDisplayed(gameState, cou.Key) && (cou.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON) && (double) cou.Value.RelationshipWithPlayer < 10.0));
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.selected_country = gameState.countries.FirstOrDefault<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Key != gameState.playerCountry && cou.Value.activeInGame && cou.Value.puppetType > Country.PuppetType.EqualState && CountryUtils.ShouldRelationsBeDisplayed(gameState, cou.Key) && (cou.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON) && (double) cou.Value.RelationshipWithPlayer < 10.0)).Key;
    Country country = gameState.countries[this.selected_country];
    string countryName1 = CountryUtils.GetCountryName(gameState, this.selected_country);
    string countryName2 = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    string economicAllianceName = CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON, hypertext: true);
    string militaryAllianceName = CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.WarsawPact, hypertext: true);
    if (country.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
    {
      if (gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.COMECON].number == 1)
      {
        this.alliance = 1;
        eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", "events17Title0var1"], (object) countryName1, (object) economicAllianceName, (object) militaryAllianceName);
        eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events17Desc0var1"], (object) countryName2, (object) economicAllianceName, (object) militaryAllianceName);
      }
      else
      {
        this.alliance = 2;
        eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", "events17Title0var0"], (object) countryName1, (object) militaryAllianceName, (object) militaryAllianceName);
        eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events17Desc0var0"], (object) countryName2, (object) economicAllianceName, (object) militaryAllianceName);
      }
    }
    else
    {
      this.alliance = 3;
      eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", "events17Title1"], (object) countryName1, (object) economicAllianceName, (object) militaryAllianceName);
      eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events17Desc1"], (object) countryName2, (object) economicAllianceName, (object) militaryAllianceName);
    }
    eventDrawInfo.character = gameState.politicPositions[PoliticPosition.ForeignSecretary];
    gameState.characters[gameState.politicPositions[PoliticPosition.ForeignSecretary].Value].monthsOfIllness += 6;
    eventDrawInfo.optionsCount = 5;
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
      if (index > 0)
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events17Answer{index}"], (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON, hypertext: true));
    }
    if (this.alliance == 1)
    {
      conditionsFormatterArray[0] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsNames[0] = string.Format(LanguageManager.inst["events", "events17Answer5"], (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON, hypertext: true));
      conditionsFormatterArray[0].GetDoctrineType(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 1, true);
      textFormatterArray[0].AddCountryRelations(gameState, 50f, this.selected_country);
      textFormatterArray[0].AddChangeDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0);
      textFormatterArray[0].AddPoliticalPower(-50f);
    }
    else if (this.alliance == 2)
    {
      textFormatterArray[0].AddCountryMilitaryAlliance(false, gameState, this.selected_country, Country.MilitaryAllianceType.WarsawPact);
      textFormatterArray[0].AddPoliticalPower(-100f);
    }
    else if (this.alliance == 3)
    {
      textFormatterArray[0].AddCountryEconomyAlliance(false, gameState, this.selected_country, Country.EconomyAllianceType.COMECON);
      if (gameState.countries[this.selected_country].hasBase == Country.BasesType.Soviet)
      {
        textFormatterArray[0].AddCountryBase(gameState, this.selected_country, Countries.USSR, false);
        textFormatterArray[0].AddPoliticalPower(-125f);
        textFormatterArray[0].AddReserveAction(-25f);
      }
      else
        textFormatterArray[0].AddPoliticalPower(-100f);
    }
    if (gameState.countries[this.selected_country].puppetType == Country.PuppetType.PuppetOtherState)
    {
      textFormatterArray[0].AddChangePuppetType(gameState, this.selected_country, gameState.playerCountry, Country.PuppetType.PuppetOtherState, false);
      textFormatterArray[0].AddChangePuppetType(gameState, this.selected_country, gameState.playerCountry, Country.PuppetType.UnderInfluence);
    }
    conditionsFormatterArray[1].AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[1].AddCountryRelations(gameState, 50f, this.selected_country);
    textFormatterArray[1].AddReserveAction(-50f);
    conditionsFormatterArray[2].AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].AddSoldiersLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[2].AddCountryRelations(gameState, 50f, this.selected_country);
    conditionsFormatterArray[2].AddSovietMilitaryBaseCondition(gameState, this.selected_country, true);
    if (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      textFormatterArray[2].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    textFormatterArray[2].AddMilitaryStaffLoyalty(-10f);
    textFormatterArray[2].AddArmyLoyalty(-20f);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter.AddCountryPuppetCondition(gameState, this.selected_country, Countries.USSR, Country.PuppetType.PuppetOtherState);
    conditionsFormatter.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    conditionsFormatter.CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    int allianceTradeValue = CountryUtils.GetAllianceTradeValue(gameState, this.selected_country);
    conditionsFormatterArray[3].AddProductionPotentialCondition(gameState, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].AddPoliticalPowerCondition(gameState, 70, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[3].AddCountryRelations(gameState, 50f, this.selected_country);
    if (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      textFormatterArray[3].AddCountryMilitaryAllianceRels(gameState, -2f, Country.MilitaryAllianceType.NATO);
    textFormatterArray[3].AddPoliticalPower(-70f);
    textFormatterArray[3].AddLightIndustryEffectiveness((float) -allianceTradeValue);
    textFormatterArray[3].AddHeavyIndustryEffectiveness((float) -allianceTradeValue);
    textFormatterArray[3].AddAgroEffectiveness((float) -allianceTradeValue);
    conditionsFormatterArray[4].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[4].AddCountryRelations(gameState, 50f, this.selected_country);
    if (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      textFormatterArray[4].AddCountryMilitaryAllianceRels(gameState, -2f, Country.MilitaryAllianceType.NATO);
    textFormatterArray[4].AddSpecialServices(-20f);
    textFormatterArray[4].AddSpecialServicesLoyalty(-10f);
    eventDrawInfo.optionsEnabled[0] = true;
    if (this.alliance == 1)
    {
      if (conditionsFormatterArray[0].Finalize().Item1)
        eventDrawInfo.optionsEnabled[0] = true;
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsConditions[0] += conditionsFormatterArray[0].Finalize().Item2;
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[0] += LanguageManager.inst["events", "AnswerResult"];
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[0] += "\n";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[0] += textFormatterArray[0].Finalize();
    }
    else
    {
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[0] += LanguageManager.inst["events", "AnswerResult"];
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[0] += "\n";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[0] += textFormatterArray[0].Finalize();
    }
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS)
    {
      textFormatterArray[2].AddCountryRelations(gameState, -35f, Countries.USA);
      textFormatterArray[3].AddCountryRelations(gameState, -15f, Countries.USA);
      textFormatterArray[4].AddCountryRelations(gameState, -20f, Countries.USA);
    }
    for (int index = 1; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 3)
      {
        if (conditionsFormatter.Finalize().Item1 && conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[3] = true;
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[3] += conditionsFormatter.Finalize().Item2;
      }
      if (index > 0 && conditionsFormatterArray[index].Finalize().Item1)
        eventDrawInfo.optionsEnabled[index] = true;
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += "\n";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += textFormatterArray[index].Finalize();
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    string str1 = (string) null;
    if (gameState.countries[this.selected_country].hasBase == Country.BasesType.Soviet && this.alliance == 3)
      str1 = LanguageManager.inst["events", "events17Based"];
    List<Country.GovernmentType> governmentTypeList1 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LeftNationalism,
      Country.GovernmentType.ConservativeSocialism,
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftPragmatism
    };
    List<Country.GovernmentType> governmentTypeList2 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LiberalConservative,
      Country.GovernmentType.PopulistConservative,
      Country.GovernmentType.RightPopulism,
      Country.GovernmentType.ReactonaryAuthoritarian,
      Country.GovernmentType.MarketAuthoritarian
    };
    List<Country.GovernmentType> governmentTypeList3 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.DemocraticSocialism,
      Country.GovernmentType.SocialistReformism,
      Country.GovernmentType.SocialDemocracy
    };
    List<Country.GovernmentType> governmentTypeList4 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LiberalCorporativism,
      Country.GovernmentType.LiberalProgressive,
      Country.GovernmentType.ClassicalLiberalism,
      Country.GovernmentType.Centrism
    };
    Country country1 = gameState.countries[gameState.playerCountry];
    Country country2 = gameState.countries[this.selected_country];
    switch (choice)
    {
      case 0:
        if (gameState.countries[this.selected_country].puppetType == Country.PuppetType.PuppetOtherState)
          gameState.countries[this.selected_country].puppetType = Country.PuppetType.UnderInfluence;
        switch (this.alliance)
        {
          case 1:
            gameState.countries[this.selected_country].RelationshipWithPlayer += 50f;
            DoctrineUtils.ChangeDoctrine(gameState, DoctrineType.COMECON, 0, AbstractDoctrine.DoctrineBranchType.Top);
            gameState.PoliticalPower -= 70f;
            break;
          case 2:
            gameState.PoliticalPower -= 100f;
            gameState.countries[this.selected_country].militaryAlliance = Country.MilitaryAllianceType.None;
            break;
          case 3:
            gameState.PoliticalPower -= 100f;
            gameState.countries[this.selected_country].economyAlliance = Country.EconomyAllianceType.None;
            gameState.countries[this.selected_country].puppetType = Country.PuppetType.None;
            gameState.countries[this.selected_country].puppetType = Country.PuppetType.None;
            gameState.countries[this.selected_country].puppetOf = new Countries?();
            gameState.countries[this.selected_country].ForeignPolicyVector = 50f;
            gameState.countries[this.selected_country].LiberalizationVector = 0.0f;
            gameState.countries[this.selected_country].RelationshipWithPlayer = 50f;
            if (governmentTypeList1.Contains(country1.governmentType.Value) || governmentTypeList3.Contains(country1.governmentType.Value))
              country2.governmentType = new Country.GovernmentType?(governmentTypeList4[UnityEngine.Random.Range(0, governmentTypeList4.Count)]);
            else if (governmentTypeList2.Contains(country1.governmentType.Value) || governmentTypeList4.Contains(country1.governmentType.Value))
              country2.governmentType = new Country.GovernmentType?(governmentTypeList3[UnityEngine.Random.Range(0, governmentTypeList3.Count)]);
            country2.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country2.governmentType.Value);
            if (gameState.countries[this.selected_country].hasBase == Country.BasesType.Soviet)
            {
              gameState.Reserve -= 25;
              gameState.PoliticalPower -= 25f;
              gameState.countries[this.selected_country].hasBase = Country.BasesType.None;
            }
            if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
            {
              gameState.countries[this.selected_country].treasonTimer = gameState.Defcon * 4;
              break;
            }
            if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU)) && gameState.countries[Countries.USSR].economyAlliance != Country.EconomyAllianceType.EU)
            {
              gameState.countries[this.selected_country].treasonTimer = 12;
              break;
            }
            break;
        }
        break;
      case 1:
        gameState.Reserve -= 50;
        gameState.countries[this.selected_country].RelationshipWithPlayer += 50f;
        break;
      case 2:
        gameState.countries[this.selected_country].RelationshipWithPlayer += 50f;
        if (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            keyValuePair.Value.RelationshipWithPlayer -= 5f;
        }
        gameState.MilitaryStaffLoyalty -= 10f;
        gameState.ArmyLoyalty -= 20f;
        break;
      case 3:
        gameState.countries[this.selected_country].RelationshipWithPlayer += 50f;
        if (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            keyValuePair.Value.RelationshipWithPlayer -= 2f;
        }
        gameState.LightIndustryEffectiveness -= 20f;
        gameState.HeavyIndustryEffectiveness -= 20f;
        gameState.AgroEffectiveness -= 20f;
        gameState.PoliticalPower -= 70f;
        break;
      case 4:
        gameState.countries[this.selected_country].RelationshipWithPlayer += 50f;
        if (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            keyValuePair.Value.RelationshipWithPlayer -= 2f;
        }
        gameState.SpecialServicesLoyalty -= 10f;
        gameState.SpecialServices -= 20f;
        break;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return choice == 0 ? string.Format(LanguageManager.inst["events", $"events17Result0var{this.alliance}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetCountryName(gameState, this.selected_country), (object) str1, (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON, hypertext: true)) : string.Format(LanguageManager.inst["events", $"events17Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetCountryName(gameState, this.selected_country), (object) str1, (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON, hypertext: true));
  }
}
