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

[Event(19)]
public class Event19 : AbstractEvent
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

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Key != gameState.playerCountry && CountryUtils.ShouldLibVectorBeDisplayed(gameState, cou.Key) && (double) cou.Value.LiberalizationVector > 90.0 && cou.Value.activeInGame && cou.Value.puppetType > Country.PuppetType.EqualState)) && gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    KeyValuePair<Countries, Country> keyValuePair = gameState.countries.First<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Key != gameState.playerCountry && CountryUtils.ShouldLibVectorBeDisplayed(gameState, cou.Key) && (double) cou.Value.LiberalizationVector > 90.0 && cou.Value.activeInGame && cou.Value.puppetType > Country.PuppetType.EqualState));
    eventDrawInfo.character = gameState.politicPositions[PoliticPosition.ForeignSecretary];
    gameState.characters[gameState.politicPositions[PoliticPosition.ForeignSecretary].Value].monthsOfIllness += 6;
    eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", "events19Title"], (object) CountryUtils.GetCountryName(gameState, keyValuePair.Key));
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events19Desc"], (object) CountryUtils.GetCountryName(gameState, keyValuePair.Key));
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
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events19Answer{index}"];
    }
    textFormatterArray[0].AddText(string.Format(LanguageManager.inst["events", "events19Adds0"], (object) CountryUtils.GetCountryName(gameState, keyValuePair.Key)), "#800080");
    textFormatterArray[0].AddCountryLiberalization(gameState, -70f, keyValuePair.Key);
    textFormatterArray[0].AddCountryLiberalization(gameState, 5f, Countries.USSR, true);
    textFormatterArray[0].AddPoliticalPower(-100f);
    textFormatterArray[0].AddCountryRelations(gameState, -20f, keyValuePair.Key);
    textFormatterArray[0].AddSubjectDipVector(gameState, Countries.USSR, -5f, change_name: true);
    textFormatterArray[0].AddSubjectRels(gameState, Countries.USSR, -5f, change_name: true);
    if (gameState.countries[keyValuePair.Key].puppetType == Country.PuppetType.PuppetOtherState)
    {
      textFormatterArray[0].AddChangePuppetType(gameState, keyValuePair.Key, gameState.playerCountry, Country.PuppetType.PuppetOtherState, false);
      textFormatterArray[0].AddChangePuppetType(gameState, keyValuePair.Key, gameState.playerCountry, Country.PuppetType.UnderInfluence);
    }
    conditionsFormatterArray[1].AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].AddSoldiersLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].AddSovietMilitaryBaseCondition(gameState, keyValuePair.Key, true);
    conditionsFormatterArray[1].CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    textFormatterArray[1].AddCountryLiberalization(gameState, -60f, keyValuePair.Key);
    textFormatterArray[1].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    textFormatterArray[1].AddMilitaryStaffLoyalty(-10f);
    textFormatterArray[1].AddArmyLoyalty(-20f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      textFormatterArray[1].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    conditionsFormatterArray[2].CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true);
    conditionsFormatterArray[2].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[2].AddCountryLiberalization(gameState, -60f, keyValuePair.Key);
    textFormatterArray[2].AddSpecialServices(-20f);
    textFormatterArray[2].AddSpecialServicesLoyalty(-10f);
    conditionsFormatterArray[3].AddCountryPartyCondition(gameState, false, keyValuePair.Key);
    conditionsFormatterArray[3].CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true);
    conditionsFormatterArray[3].CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 0, true);
    conditionsFormatterArray[3].CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0, true);
    conditionsFormatterArray[3].AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].AddRelationsWithCountryCondition(gameState, keyValuePair.Key, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[3].AddCountryIdeology(gameState, keyValuePair.Key, Country.GovernmentType.MarketAuthoritarian);
    textFormatterArray[3].AddCountryLiberalization(gameState, -100f, keyValuePair.Key);
    textFormatterArray[3].AddText(string.Format(LanguageManager.inst["events", "events19Adds2"], (object) CountryUtils.GetCountryName(gameState, keyValuePair.Key)), "#006400");
    textFormatterArray[3].AddCountryBase(gameState, keyValuePair.Key, Countries.USSR, false);
    textFormatterArray[3].AddReserveAction(-50f);
    textFormatterArray[3].AddSpecialServices(-50f);
    textFormatterArray[3].AddSpecialServicesLoyalty(-50f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      textFormatterArray[3].AddCountryMilitaryAllianceRels(gameState, -35f, Country.MilitaryAllianceType.NATO);
    conditionsFormatterArray[4].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].AddReserveCondition(gameState, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[4].AddCountryLiberalization(gameState, -40f, keyValuePair.Key);
    textFormatterArray[4].AddCountryRelations(gameState, 40f, keyValuePair.Key);
    textFormatterArray[4].AddReserveAction(-30f);
    textFormatterArray[4].AddSpecialServices(-30f);
    textFormatterArray[4].AddSpecialServicesLoyalty(-30f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      textFormatterArray[4].AddCountryMilitaryAllianceRels(gameState, -15f, Country.MilitaryAllianceType.NATO);
    eventDrawInfo.optionsEnabled[0] = true;
    // ISSUE: explicit reference operation
    ^ref eventDrawInfo.optionsNamesAlt[0] += LanguageManager.inst["events", "AnswerResult"];
    // ISSUE: explicit reference operation
    ^ref eventDrawInfo.optionsNamesAlt[0] += "\n";
    // ISSUE: explicit reference operation
    ^ref eventDrawInfo.optionsNamesAlt[0] += textFormatterArray[0].Finalize();
    for (int index = 1; index < eventDrawInfo.optionsCount; ++index)
    {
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
    KeyValuePair<Countries, Country> selected_country = gameState.countries.First<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Key != gameState.playerCountry && CountryUtils.ShouldLibVectorBeDisplayed(gameState, cou.Key) && (double) cou.Value.LiberalizationVector > 90.0 && cou.Value.activeInGame && cou.Value.puppetType > Country.PuppetType.EqualState));
    int num = 0;
    Country country1 = gameState.countries[gameState.playerCountry];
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
      Country.GovernmentType.SocialDemocracy,
      Country.GovernmentType.ConstructingCommunism
    };
    List<Country.GovernmentType> governmentTypeList4 = new List<Country.GovernmentType>()
    {
      Country.GovernmentType.LiberalCorporativism,
      Country.GovernmentType.LiberalProgressive,
      Country.GovernmentType.ClassicalLiberalism,
      Country.GovernmentType.Centrism
    };
    switch (choice)
    {
      case 0:
        if (gameState.countries[selected_country.Key].puppetType == Country.PuppetType.PuppetOtherState)
          gameState.countries[selected_country.Key].puppetType = Country.PuppetType.UnderInfluence;
        gameState.countries[selected_country.Key].RelationshipWithPlayer -= 20f;
        gameState.PoliticalPower -= 100f;
        gameState.countries[selected_country.Key].LiberalizationVector -= 70f;
        List<Countries> soviet = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && soviet.Contains(c.Key))))
        {
          keyValuePair.Value.RelationshipWithPlayer -= 5f;
          keyValuePair.Value.ForeignPolicyVector -= 5f;
        }
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => CountryUtils.ShouldLibVectorBeDisplayed(gameState, str.Key) && str.Key != selected_country.Key && (double) str.Value.LiberalizationVector < 70.0)))
          keyValuePair.Value.LiberalizationVector += 5f;
        Country.GovernmentType? governmentType1 = gameState.countries[selected_country.Key].governmentType;
        Country.GovernmentType governmentType2 = Country.GovernmentType.SocialismNationalSpecific;
        if (!(governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue))
        {
          governmentType1 = gameState.countries[selected_country.Key].governmentType;
          Country.GovernmentType governmentType3 = Country.GovernmentType.LeftNationalism;
          if (!(governmentType1.GetValueOrDefault() == governmentType3 & governmentType1.HasValue))
          {
            governmentType1 = gameState.countries[selected_country.Key].governmentType;
            Country.GovernmentType governmentType4 = Country.GovernmentType.MarketAuthoritarian;
            if (!(governmentType1.GetValueOrDefault() == governmentType4 & governmentType1.HasValue))
            {
              governmentType1 = gameState.countries[selected_country.Key].governmentType;
              Country.GovernmentType governmentType5 = Country.GovernmentType.ReactonaryAuthoritarian;
              if (!(governmentType1.GetValueOrDefault() == governmentType5 & governmentType1.HasValue))
              {
                governmentType1 = gameState.countries[selected_country.Key].governmentType;
                Country.GovernmentType governmentType6 = Country.GovernmentType.ConstructingCommunism;
                if (!(governmentType1.GetValueOrDefault() == governmentType6 & governmentType1.HasValue))
                {
                  governmentType1 = gameState.countries[selected_country.Key].governmentType;
                  Country.GovernmentType governmentType7 = Country.GovernmentType.ConservativeSocialism;
                  if (!(governmentType1.GetValueOrDefault() == governmentType7 & governmentType1.HasValue))
                  {
                    governmentTypeList3.Remove(Country.GovernmentType.ConstructingCommunism);
                    num = 3;
                    if ((double) gameState.countries[selected_country.Key].RelationshipWithPlayer > 75.0)
                    {
                      if (governmentTypeList1.Contains(gameState.countries[Countries.USSR].governmentType.Value))
                      {
                        governmentTypeList1.Remove(gameState.countries[Countries.USSR].governmentType.Value);
                        gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(governmentTypeList1[UnityEngine.Random.Range(0, governmentTypeList1.Count)]);
                      }
                      else if (governmentTypeList2.Contains(gameState.countries[Countries.USSR].governmentType.Value))
                      {
                        governmentTypeList2.Remove(gameState.countries[Countries.USSR].governmentType.Value);
                        gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(governmentTypeList2[UnityEngine.Random.Range(0, governmentTypeList2.Count)]);
                      }
                      else if (governmentTypeList3.Contains(gameState.countries[Countries.USSR].governmentType.Value))
                      {
                        governmentTypeList3.Remove(gameState.countries[Countries.USSR].governmentType.Value);
                        gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(governmentTypeList3[UnityEngine.Random.Range(0, governmentTypeList3.Count)]);
                      }
                      else
                      {
                        governmentTypeList4.Remove(gameState.countries[Countries.USSR].governmentType.Value);
                        gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(governmentTypeList4[UnityEngine.Random.Range(0, governmentTypeList4.Count)]);
                      }
                    }
                    else if (governmentTypeList1.Contains(country1.governmentType.Value) || governmentTypeList3.Contains(country1.governmentType.Value))
                      gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(governmentTypeList4[UnityEngine.Random.Range(0, governmentTypeList4.Count)]);
                    else if (governmentTypeList2.Contains(country1.governmentType.Value) || governmentTypeList4.Contains(country1.governmentType.Value))
                      gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(governmentTypeList3[UnityEngine.Random.Range(0, governmentTypeList3.Count)]);
                    gameState.countries[selected_country.Key].rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[selected_country.Key].governmentType.Value);
                    break;
                  }
                }
                gameState.countries[selected_country.Key].rulingPartyName = Country.PartyName.SocialistParty;
                gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(Country.GovernmentType.SocialistReformism);
                num = 2;
                break;
              }
            }
            gameState.countries[selected_country.Key].rulingPartyName = Country.PartyName.PopulistConservativeParty;
            gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(Country.GovernmentType.PopulistConservative);
            num = 1;
            break;
          }
        }
        gameState.countries[selected_country.Key].rulingPartyName = Country.PartyName.LeftPragmatismParty;
        gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(Country.GovernmentType.LeftPragmatism);
        num = 0;
        break;
      case 1:
        gameState.MilitaryStaffLoyalty -= 10f;
        gameState.ArmyLoyalty -= 20f;
        gameState.countries[selected_country.Key].LiberalizationVector -= 60f;
        if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
        {
          using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)).GetEnumerator())
          {
            while (enumerator.MoveNext())
              enumerator.Current.Value.RelationshipWithPlayer -= 5f;
            break;
          }
        }
        break;
      case 2:
        gameState.SpecialServicesLoyalty -= 10f;
        gameState.SpecialServices -= 20f;
        gameState.countries[selected_country.Key].LiberalizationVector -= 60f;
        break;
      case 3:
        if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            keyValuePair.Value.RelationshipWithPlayer -= 35f;
        }
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => CountryUtils.ShouldLibVectorBeDisplayed(gameState, str.Key))))
          keyValuePair.Value.LiberalizationVector -= 25f;
        gameState.Reserve -= 50;
        gameState.SpecialServicesLoyalty -= 50f;
        gameState.SpecialServices -= 50f;
        gameState.countries[selected_country.Key].LiberalizationVector -= 100f;
        gameState.countries[selected_country.Key].rulingPartyName = Country.PartyName.None;
        gameState.countries[selected_country.Key].hasBase = Country.BasesType.None;
        gameState.countries[selected_country.Key].governmentType = new Country.GovernmentType?(Country.GovernmentType.MarketAuthoritarian);
        break;
      case 4:
        if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            keyValuePair.Value.RelationshipWithPlayer -= 15f;
        }
        gameState.Reserve -= 30;
        gameState.SpecialServicesLoyalty -= 20f;
        gameState.SpecialServices -= 20f;
        gameState.countries[selected_country.Key].RelationshipWithPlayer += 40f;
        gameState.countries[selected_country.Key].LiberalizationVector -= 40f;
        break;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return choice == 0 ? string.Format(LanguageManager.inst["events", $"events19Result0var{num}"], (object) CountryUtils.GetPartyName(gameState, selected_country.Key, gameState.countries[selected_country.Key].rulingPartyName).Item2) : string.Format(LanguageManager.inst["events", $"events19Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.WarsawPact, hypertext: true));
  }
}
