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

[Event(127 /*0x7F*/)]
public class Event127 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1993, 6, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.activeModificators.ContainsKey(45);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.character = gameState.politicPositions[PoliticPosition.GRU];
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
      unitOfWorkArray[index].AddActiveModifies(gameState, 45, false);
    }
    conditionsFormatterArray[0].AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 1, false).AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddSpecialServices(-25f).AddCountryRelations(gameState, -25f, Countries.USA, change_name: true).AddRadicalsPower(-10f).AddFreedomLevel(-10f).AddUnityLevel(5f).AddReserveAction(-25).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophobe,
      Traits.Compromise,
      Traits.Peaceful
    }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    });
    conditionsFormatterArray[1].AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 1, false);
    unitOfWorkArray[1].AddSpecialServices(-25f).AddReserveAction(-25).AddIntelligentsiaLoyalty(-10f).AddTraitPoliticLoyalityByList(-7f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophobe,
      Traits.Compromise,
      Traits.Peaceful
    }).AddTraitPoliticLoyalityByList(7f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
    });
    unitOfWorkArray[2].AddCountryRelations(gameState, -15f, Countries.USA, change_name: true).AddAmericanPopularHappiness(gameState, 5f).AddRadicalsPower(5f).AddFreedomLevel(10f).AddIntelligentsiaLoyalty(-5f).AddTraitPoliticLoyalityByList(7f, new List<Traits>()
    {
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Atlantophobe,
      Traits.Compromise,
      Traits.Peaceful
    }).AddTraitPoliticLoyalityByList(-7f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Uncompromising,
      Traits.ConspiracyTheorist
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
