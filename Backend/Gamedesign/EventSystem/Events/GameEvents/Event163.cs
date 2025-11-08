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

[Event(163)]
public class Event163 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int[] num = new int[6];

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (PoliticUtils.CheckAllMinisters(gameState))
    {
      Countries? puppetOf = gameState.countries[Countries.Ukraine].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.Ukraine].activeInGame && gameState.countries[Countries.Ukraine].puppetType >= Country.PuppetType.PuppetOtherState && gameState.regionsStorage[Regions.Crimea] == Countries.Ukraine)
        return gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (!c.Value.activeInGame)
            return false;
          return c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS;
        }));
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    this.num[1] = (double) gameState.SpecialServices >= 70.0 || (double) gameState.Combatability >= 70.0 ? 0 : 1;
    this.num[2] = (double) gameState.SpecialServices >= 70.0 || (double) gameState.Combatability >= 70.0 ? 0 : 1;
    this.num[3] = (double) gameState.SpecialServices >= 40.0 || (double) gameState.Combatability >= 40.0 ? 0 : 1;
    this.num[4] = (double) gameState.SpecialServices <= 90.0 || (double) gameState.Combatability <= 90.0 || (double) gameState.WarheadsQuantity <= 75.0 ? 1 : 0;
    unitOfWorkArray1[0].AddSpecialServicesLoyalty(-10f).AddMilitaryStaffLoyalty(-20f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(10f).AddCombatability(-5f).AddUnityLevel(-10f).AddSubjectRels(gameState, Countries.USSR, -5f).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Chauvinist,
      Traits.ConspiracyTheorist
    });
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray1[0].AddAmericanArmyLevel(gameState, 5f);
    unitOfWorkArray1[1].AddSpecialServicesLoyalty(5f).AddMilitaryStaffLoyalty(5f).AddIntelligentsiaLoyalty(-10f).AddUnityLevel(-5f).AddCombatability(5f).AddCountryRelations(gameState, -25f, Countries.Ukraine).AddDiplomacyVector(gameState, Countries.Ukraine, -5f).AddFactionLoyalNumByList(gameState, 3f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Chauvinist,
      Traits.ConspiracyTheorist
    });
    unitOfWorkArray2[1].AddSpecialServicesLoyalty(-5f).AddMilitaryStaffLoyalty(-5f).AddIntelligentsiaLoyalty(-10f).AddUnityLevel(-5f).AddCombatability(-5f).AddCountryRelations(gameState, -25f, Countries.Ukraine).AddDiplomacyVector(gameState, Countries.Ukraine, -5f).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Chauvinist,
      Traits.ConspiracyTheorist
    });
    unitOfWorkArray1[2].AddRegionsCountryToCountry(gameState, Regions.Crimea, Countries.Russia, change_name: true).AddSpecialServicesLoyalty(5f, true).AddMilitaryStaffLoyalty(5f, true).AddIntelligentsiaLoyalty(-15f, true).AddLiberalizationLevel(-5f, true).AddRadicalsPower(-5f, true).AddUnityLevel(5f, true).AddCountryRelations(gameState, -50f, Countries.Ukraine, true).AddDiplomacyVector(gameState, Countries.Ukraine, -25f, needParagraph: true).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }, true).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Chauvinist,
      Traits.ConspiracyTheorist
    }, true);
    unitOfWorkArray2[2].AddSpecialServicesLoyalty(-5f, true).AddMilitaryStaffLoyalty(-5f, true).AddIntelligentsiaLoyalty(-10f, true).AddUnityLevel(-5f, true).AddCombatability(-5f, true).AddUnityLevel(-10f, true).AddCountryRelations(gameState, -35f, Countries.Ukraine, true).AddDiplomacyVector(gameState, Countries.Ukraine, -15f, needParagraph: true);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
    {
      unitOfWorkArray1[1].AddCountryMilitaryAllianceRels(gameState, -15f, Country.MilitaryAllianceType.NATO);
      unitOfWorkArray1[2].AddCountryMilitaryAllianceRels(gameState, -20f, Country.MilitaryAllianceType.NATO);
      unitOfWorkArray1[4].AddCountryMilitaryAllianceRels(gameState, -25f, Country.MilitaryAllianceType.NATO);
      unitOfWorkArray2[1].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
      unitOfWorkArray2[2].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
      unitOfWorkArray2[4].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    }
    conditionsFormatterArray[3].AddCheckUnderInfl(gameState, Countries.Ukraine, Countries.USA, false);
    unitOfWorkArray1[3].AddSpecialServices(5f).AddMilitaryStaffLoyalty(5f).AddIntelligentsiaLoyalty(5f).AddCountryBase(gameState, Countries.Ukraine, Countries.USSR, true, true).AddCountryRelations(gameState, 5f, Countries.Ukraine).AddDiplomacyVector(gameState, Countries.Ukraine, 5f).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Chauvinist,
      Traits.ConspiracyTheorist
    }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Dissident,
      Traits.Idealist
    });
    unitOfWorkArray2[3].AddSpecialServices(-10f).AddMilitaryStaffLoyalty(-10f).AddIntelligentsiaLoyalty(-10f).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.Chauvinist,
      Traits.ConspiracyTheorist
    }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful,
      Traits.Dissident,
      Traits.Idealist
    });
    unitOfWorkArray1[4].AddRegionsCountryToCountry(gameState, Regions.Crimea, Countries.Russia, change_name: true).AddSpecialServicesLoyalty(15f, true).AddMilitaryStaffLoyalty(15f, true).AddIntelligentsiaLoyalty(-25f, true).AddLiberalizationLevel(-15f, true).AddRadicalsPower(-15f, true).AddUnityLevel(10f, true).AddCountryRelations(gameState, -100f, Countries.Ukraine, true).AddDiplomacyVector(gameState, Countries.Ukraine, -100f, needParagraph: true).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }, true);
    unitOfWorkArray2[4].AddSpecialServicesLoyalty(-5f, true).AddMilitaryStaffLoyalty(-5f, true).AddIntelligentsiaLoyalty(-10f, true).AddUnityLevel(-5f, true).AddCombatability(-5f, true).AddUnityLevel(-10f, true).AddCountryRelations(gameState, -50f, Countries.Ukraine, true).AddDiplomacyVector(gameState, Countries.Ukraine, -50f, needParagraph: true).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }, true);
    int[] numArray = new int[5]
    {
      0,
      70,
      70,
      60,
      80 /*0x50*/
    };
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 0)
      {
        conditionsFormatterArray[index].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, (float) numArray[index], Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, (float) numArray[index], Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState, (float) numArray[index], Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, (float) numArray[index], Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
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
      if (this.num[index] == 1)
        unitOfWorkArray1[index] = unitOfWorkArray2[index];
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", choice == 0 ? $"events{this.Id}Result{choice}" : $"events{this.Id}Result{choice}var{this.num[choice]}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, includeCountryName: true));
  }
}
