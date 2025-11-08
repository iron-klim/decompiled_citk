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

[Event(144 /*0x90*/)]
public class Event144 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1985, 4, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private bool uslovie;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs].HasValue && !gameState.activeModificators.ContainsKey(97) && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) && !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.Latvia].activeInGame)
    {
      Countries? puppetOf = gameState.countries[Countries.Latvia].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && gameState.countries[Countries.Latvia].puppetType > Country.PuppetType.EqualState && gameState.countries[Countries.Latvia].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
        return gameState.countries[Countries.Latvia].militaryAlliance != 0;
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    Countries cou = Countries.Latvia;
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    int num1 = 0;
    if (gameState1.countries[cou].economyAlliance != Country.EconomyAllianceType.EU)
      num1 += 2;
    int num2 = num1 + (int) gameState1.countries[cou].ForeignPolicyVector / 20;
    if (gameState1.countries[Countries.Estonia].activeInGame)
    {
      Countries? puppetOf = gameState1.countries[Countries.Latvia].puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
        ++num2;
    }
    if (gameState1.countries[Countries.Litva].activeInGame)
    {
      Countries? puppetOf = gameState1.countries[Countries.Litva].puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
        ++num2;
    }
    if (!gameState1.countries[Countries.USA].activeInGame || gameState1.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO)
      ++num2;
    this.uslovie = num2 > 3;
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddEconomyAllianceCondition(gameState1, cou, false, Country.EconomyAllianceType.EU);
    conditionsFormatterArray[1].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddEconomyAllianceCondition(gameState1, cou, false, Country.EconomyAllianceType.EU);
    conditionsFormatterArray[0].CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
    conditionsFormatterArray[1].CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false).GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
    conditionsFormatterArray[3].AddReserveCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => this.ClearDiplomacyButtonsForCountry(gameState2, cou)));
    unitOfWorkArray1[0].AddCombatability(-25f).AddPoliticalPower(-100f);
    if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray1[0].AddCountryMilitaryAllianceRels(gameState1, -15f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray1[0].AddChangePuppetType(gameState1, cou, Countries.USSR, Country.PuppetType.UnderInfluence, change_name2: true);
    unitOfWorkArray1[0].AddDiplomacyVector(gameState1, cou, 50f).AddCountryRelations(gameState1, 50f, cou);
    if (gameState1.countries[cou].economyAlliance == Country.EconomyAllianceType.EU)
      unitOfWorkArray1[0].AddCountryEconomyAlliance(false, gameState1, cou);
    unitOfWorkArray1[0].AddFactionLoyalNumByList(gameState1, 25f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(10f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.Monarchist,
      Traits.Chauvinist
    }).AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Dissident,
      Traits.Intelligent
    });
    unitOfWorkArray1[1].AddCombatability(-15f).AddPoliticalPower(-75f);
    if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray1[1].AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray1[1].AddFactionLoyalNumByList(gameState1, 15f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.Monarchist,
      Traits.Chauvinist
    }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Dissident,
      Traits.Intelligent
    }).AddRegionsCountryToCountry(gameState1, Regions.RussianLatvia, Countries.Russia, change_name: true);
    unitOfWorkArray1[1].AddDiplomacyVector(gameState1, cou, -50f).AddCountryRelations(gameState1, -50f, cou);
    unitOfWorkArray1[2].AddDiplomacyVector(gameState1, cou, 25f).AddCountryRelations(gameState1, -35f, cou).AddUnityLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f).AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    });
    if (gameState1.countries[Countries.Estonia].puppetType > Country.PuppetType.EqualState)
      unitOfWorkArray1[3].AddCountryRelations(gameState1, -35f, cou);
    unitOfWorkArray2[3].AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddCountryRelations(gameState1, -10f, Countries.Russia, change_name: true).AddDiplomacyVector(gameState1, cou, -5f).AddUnityLevel(-5f);
    unitOfWorkArray1[3].AddReserveAction(-50).AddHousingLevel(-10f).AddEmploymentLevel(-10f).AddUnityLevel(5f).AddDiplomacyVector(gameState1, cou, -15f).AddCountryRelations(gameState1, 10f, Countries.Russia, change_name: true).AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    });
    unitOfWorkArray1[4].AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddCountryRelations(gameState1, -10f, Countries.Russia, change_name: true).AddDiplomacyVector(gameState1, cou, -5f).AddUnityLevel(-5f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 4 && index != 3)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index == 3)
      {
        eventDrawInfo.optionsNamesAlt[index] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n</color>";
        ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
        local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "events77Adds0"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray1[index].FinalizeInColor();
        ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
        local2 = $"{local2}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray2[index].FinalizeInColor();
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
      }
    }
    unitOfWorkArray1[2] = this.uslovie ? unitOfWorkArray1[2] : unitOfWorkArray2[2];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", choice != 2 ? $"events{this.Id}Result{choice}" : $"events{this.Id}Result{choice}var{(this.uslovie ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) positionStringName, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }

  private void ClearDiplomacyButtonsForCountry(GameState gameState, Countries country)
  {
    List<int> intList = new List<int>();
    foreach (int key in gameState.activeDiplomacyButtons.Keys)
    {
      if (gameState.activeDiplomacyButtons[key].ContainsKey(country))
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      gameState.activeDiplomacyButtons[key].Remove(country);
      if (gameState.activeDiplomacyButtons[key].Count == 0)
        gameState.activeDiplomacyButtons.Remove(key);
    }
  }
}
