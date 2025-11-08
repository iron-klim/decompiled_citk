using Backend.Gamedesign.DoctrinesSystem.Doctrines;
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

[Event(194)]
public class Event194 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState) || !gameState.endedWars.ContainsKey(Wars.AfganWar) || !gameState.countries[Countries.Afghanistan].activeInGame)
      return false;
    Countries? puppetOf = gameState.countries[Countries.Afghanistan].puppetOf;
    Countries countries = Countries.USA;
    return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    string empty = string.Empty;
    if (!gameState.eventsDone.ContainsKey(153))
      gameState.eventsDone.Add(153, new EventCompletionState(0, 0, DateTime.MaxValue, gameState.date));
    int choice = gameState.eventsDone[153].choice;
    string str = LanguageManager.inst["events", $"events191AfganLeaderName{choice}"];
    if (this.IfThisEventWasEverDone(gameState))
      eventDrawInfo.eventDesc = LanguageManager.inst["events", "events5Adds0"] + "\n";
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc += string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    this.result_number[0] = gameState.countries[Countries.Pakistan].activeInGame ? 1 : 2;
    this.result_number[3] = this.IfThisEventWasEverDone(gameState) ? 1 : 2;
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      if (!gameState.currentWars.ContainsKey(Wars.AfganCivilWar))
      {
        UnitOfWork unitOfWork = unitOfWorkArray1[index];
        WarInfo warInfo1 = new WarInfo();
        warInfo1.region = WarRegions.Afganistan;
        warInfo1.SecondSideBalance = 70;
        warInfo1.secondSideSupporters.Add(Countries.USA);
        warInfo1.secondSideSupporters.Add(Countries.France);
        warInfo1.secondSideSupporters.Add(Countries.Britain);
        warInfo1.firstSideMapCountry = Countries.Afghanistan;
        warInfo1.secondSideMapCountry = Countries.Afghanistan;
        warInfo1.sectors = new WarInfo.WarSectorInfo[9]
        {
          new WarInfo.WarSectorInfo()
          {
            Control = 50f,
            FirstSideMorale = 60f,
            SecondSideMorale = 60f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 50f,
            FirstSideMorale = 60f,
            SecondSideMorale = 60f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 100f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 100f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 100f,
            FirstSideMorale = 20f,
            SecondSideMorale = 80f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          },
          new WarInfo.WarSectorInfo()
          {
            Control = 0.0f,
            FirstSideMorale = 80f,
            SecondSideMorale = 20f
          }
        };
        WarInfo warInfo2 = warInfo1;
        unitOfWork.StartWar(Wars.AfganCivilWar, true, warInfo2);
      }
      switch (index)
      {
        case 0:
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) && gameState.countries[Countries.USSR].militaryAlliance > Country.MilitaryAllianceType.PartnershipNATO)
            conditionsFormatter.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true);
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
          conditionsFormatter.AddGeneralsLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddArmyQuantityLevelCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-25f).AddUnityLevel(-10f).AddSpecialServices(-25f).AddRadicalsPower(10f).AddReserveAction(-150).AddArmyQuantityLevel(-25f);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO);
          if (gameState.countries[Countries.Turkestan].activeInGame)
          {
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.UzbekAfghanistan, Countries.Turkestan, add_text: false);
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.TajikAfghanistan, Countries.Turkestan, add_text: false);
          }
          if (gameState.countries[Countries.Tajikistan].activeInGame)
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.TajikAfghanistan, Countries.Tajikistan, add_text: false);
          if (gameState.countries[Countries.Uzbekistan].activeInGame)
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.UzbekAfghanistan, Countries.Uzbekistan, add_text: false);
          unitOfWorkArray1[index].AddCountryOnMap(gameState, Countries.Afghanistan, false);
          unitOfWorkArray1[index].AddCountryOnMap(gameState, Countries.Pushtunistan, true);
          unitOfWorkArray1[index].AddCountryIdeology(gameState, Countries.Pushtunistan, gameState.countries[Countries.USSR].governmentType.Value, true);
          unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Pushtunistan, Countries.USSR, Country.PuppetType.PuppetOtherState, change_name2: true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.Durani, Countries.Pushtunistan, add_text: false);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.PashtunAfghanistan, Countries.Pushtunistan, add_text: false);
          if (gameState.countries[Countries.Pakistan].activeInGame)
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.PakistaniAfghanistan, Countries.Pakistan, add_text: false);
          else
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.PakistaniAfghanistan, Countries.Pushtunistan, add_text: false);
          Countries? puppetOf1 = gameState.countries[Countries.Pakistan].puppetOf;
          Countries countries1 = Countries.USSR;
          if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue)
          {
            unitOfWorkArray1[index].AddCountryRelations(gameState, 25f, Countries.Pakistan);
            unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Pakistan, 25f);
          }
          else
          {
            unitOfWorkArray1[index].AddCountryRelations(gameState, -50f, Countries.Pakistan);
            unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Pakistan, -50f);
          }
          unitOfWorkArray1[index].StartWar(Wars.AfganCivilWar, false);
          break;
        case 1:
          conditionsFormatter.AddDefconCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
          if (gameState.countries[Countries.France].activeInGame && gameState.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.NATO)
            conditionsFormatter.AddRelationsWithCountryCondition(gameState, Countries.France, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState.countries[Countries.Britain].activeInGame && gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
            conditionsFormatter.AddRelationsWithCountryCondition(gameState, Countries.Britain, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter.AddMilitaryAllianceCondition(gameState, Countries.USSR, true, Country.MilitaryAllianceType.PartnershipNATO);
          conditionsFormatter.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddArmyQuantityLevelCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (!gameState.currentWars.ContainsKey(Wars.AfganCivilWar))
            unitOfWorkArray1[index].AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"], "#006400");
          unitOfWorkArray1[index].AddCombatability(-15f).AddUnityLevel(-5f).AddSpecialServices(-15f).AddRadicalsPower(5f).AddReserveAction(-75).AddArmyQuantityLevel(-15f);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, 5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].StartWar(Wars.AfganCivilWar, false);
          break;
        case 2:
          conditionsFormatter.IsCountryWarSupporter(gameState, Wars.AfganCivilWar, Countries.USSR, false);
          conditionsFormatter.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddArmyQuantityLevelCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-25f).AddUnityLevel(-10f).AddSpecialServices(-25f).AddRadicalsPower(10f).AddReserveAction(-100).AddArmyQuantityLevel(-25f);
          unitOfWorkArray1[index].AddWarSide(gameState, Countries.USSR, Wars.AfganCivilWar, 2, true);
          if (republicsOfPlayerKeys.Contains(Countries.Turkestan))
            conditionsFormatter.AddCountryIsInOurCountryCondition(gameState, Countries.Turkestan, true);
          else if (republicsOfPlayerKeys.Contains(Countries.Tajikistan))
            conditionsFormatter.AddCountryIsInOurCountryCondition(gameState, Countries.Tajikistan, true);
          else if (republicsOfPlayerKeys.Contains(Countries.Uzbekistan))
            conditionsFormatter.AddCountryIsInOurCountryCondition(gameState, Countries.Uzbekistan, true);
          else if (republicsOfPlayerKeys.Contains(Countries.Turkmenia))
          {
            conditionsFormatter.AddCountryIsInOurCountryCondition(gameState, Countries.Turkmenia, true);
          }
          else
          {
            Countries? puppetOf2 = gameState.countries[Countries.Pakistan].puppetOf;
            Countries countries2 = Countries.USSR;
            if (puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue)
            {
              conditionsFormatter.AddCheckUnderOurInfl(gameState, Countries.Pakistan);
            }
            else
            {
              Countries? puppetOf3 = gameState.countries[Countries.Iran].puppetOf;
              Countries countries3 = Countries.USSR;
              if (puppetOf3.GetValueOrDefault() == countries3 & puppetOf3.HasValue)
                conditionsFormatter.AddCheckUnderOurInfl(gameState, Countries.Iran);
              else if (gameState.regionsStorage[Countries.USSR].Contains<Regions>(Regions.EastTajikistan))
                conditionsFormatter.AddCountryHasRegionCondition(gameState, Countries.USSR, Regions.EastTajikistan, true);
              else if (gameState.regionsStorage[Countries.USSR].Contains<Regions>(Regions.MainTajikistan))
                conditionsFormatter.AddCountryHasRegionCondition(gameState, Countries.USSR, Regions.MainTajikistan, true);
              else if (gameState.regionsStorage[Countries.USSR].Contains<Regions>(Regions.MainTurkmenia))
                conditionsFormatter.AddCountryHasRegionCondition(gameState, Countries.USSR, Regions.MainTurkmenia, true);
              else if (gameState.regionsStorage[Countries.USSR].Contains<Regions>(Regions.MainUzbekistan))
                conditionsFormatter.AddCountryHasRegionCondition(gameState, Countries.USSR, Regions.MainUzbekistan, true);
            }
          }
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
            break;
          }
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter, secondCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter, secondCondition);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray1[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    Debug.Log((object) gameState.currentWars.ContainsKey(Wars.AfganCivilWar));
    Country country1 = gameState.countries[Countries.Afghanistan];
    if (!gameState.eventsDone.ContainsKey(194))
    {
      country1.puppetOf = new Countries?();
      country1.puppetType = Country.PuppetType.None;
      country1.governmentType = new Country.GovernmentType?(Country.GovernmentType.ReactonaryAuthoritarian);
      country1.rulingPartyName = Country.PartyName.ReactonaryAuthoritarianParty;
      country1.hasBase = Country.BasesType.None;
      country1.economyAlliance = Country.EconomyAllianceType.None;
      country1.trade = false;
      country1.militaryAlliance = Country.MilitaryAllianceType.None;
      CountryUtils.ClearDiplomacyButtonsForCountry(gameState, Countries.Afghanistan);
      gameState.currentWars.Remove(Wars.AfganWar);
      this.MarkEventAsDone(gameState, choice);
    }
    else
      gameState.eventsDone[194].choice = choice;
    if (gameState.currentWars.ContainsKey(Wars.AfganCivilWar))
    {
      if (!gameState.countries[Countries.USA].activeInGame)
        gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Remove(Countries.USA);
      if (!gameState.countries[Countries.France].activeInGame)
        gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Remove(Countries.France);
      if (!gameState.countries[Countries.Britain].activeInGame)
        gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Remove(Countries.Britain);
    }
    if (choice == 2 && gameState.currentWars.ContainsKey(Wars.AfganCivilWar))
    {
      gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Remove(Countries.USA);
      gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Remove(Countries.France);
      gameState.currentWars[Wars.AfganCivilWar].secondSideSupporters.Remove(Countries.Britain);
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }
}
