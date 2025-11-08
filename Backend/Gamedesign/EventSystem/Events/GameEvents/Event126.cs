using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(126)]
public class Event126 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1986, 11, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };
  private bool uslovie;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.Defcon <= 4 && gameState.politicPositions[PoliticPosition.GRU].HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    string leaderCallName = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.character = gameState.politicPositions[PoliticPosition.GRU];
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) leaderCallName);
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
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    unitOfWorkArray1[0].AddMilitaryStaffLoyalty(5f).AddIntelligentsiaLoyalty(-5f).AddSpecialServices(-5f).AddSpecialServicesLoyalty(5f).AddCountryRelations(gameState, -15f, Countries.USA, change_name: true).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful
    }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    }).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy
    }).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.Conservative,
      Factions.NeoStalinist
    }).AddFactionPowerNumByList(gameState, 2, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.Conservative,
      Factions.NeoStalinist
    });
    unitOfWorkArray1[1].AddMilitaryStaffLoyalty(-3f, true).AddSpecialServicesLoyalty(-3f, true).AddIntelligentsiaLoyalty(3f, true).AddCountryRelations(gameState, 10f, Countries.USA, true, change_name: true).AddSpecialServicesLoyalty(-2f, true).AddUnityLevel(-2f, true).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful
    }, true).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    }, true).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy
    }, true).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.Conservative,
      Factions.NeoStalinist
    }, true).AddFactionPowerNumByList(gameState, 2, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy
    });
    unitOfWorkArray2[1].AddUnityLevel(3f, true).AddRadicalsPower(-2f, true).AddCountryRelations(gameState, -15f, Countries.USA, true, change_name: true).AddIntelligentsiaLoyalty(2f, true).AddSpecialServicesLoyalty(3f, true).AddMilitaryStaffLoyalty(3f, true).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful
    }, true).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    }, true).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy
    }, true).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Conservative,
      Factions.Moderate
    }, true).AddFactionPowerNumByList(gameState, 3, new List<Factions>()
    {
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray1[2].AddMilitaryStaffLoyalty(3f).AddSpecialServicesLoyalty(3f).AddIntelligentsiaLoyalty(3f).AddUnityLevel(2f).AddRadicalsPower(3f).AddSpecialServices(-3f).AddCountryRelations(gameState, 15f, Countries.USA, change_name: true).AddTraitPoliticLoyalityByList(-2f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful
    }).AddTraitPoliticLoyalityByList(2f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    }).AddFactionLoyalNumByList(gameState, -2f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy
    }).AddFactionLoyalNumByList(gameState, 2f, new List<Factions>()
    {
      Factions.Conservative,
      Factions.Moderate
    }).AddFactionPowerNumByList(gameState, 2, new List<Factions>()
    {
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray1[3].AddRadicalsPower(4f).AddSpecialServices(-3f).AddSpecialServicesLoyalty(-3f).AddAmericanPopularHappiness(gameState, 5f).AddTraitPoliticLoyalityByList(-2f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophile,
      Traits.Compromise,
      Traits.Peaceful
    }).AddTraitPoliticLoyalityByList(2f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    });
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 1)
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
    this.uslovie = (double) gameState.SpecialServices > 50.0;
    unitOfWorkArray1[1] = this.uslovie ? unitOfWorkArray1[1] : unitOfWorkArray2[1];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", choice != 1 ? $"events{this.Id}Result{choice}" : $"events{this.Id}Result{choice}var{(this.uslovie ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
