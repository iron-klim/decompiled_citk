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

[Event(119)]
public class Event119 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1987, 10, 15),
    endDate = new DateTime(1987, 12, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (!cou.Value.activeInGame)
        return false;
      Countries? puppetOf = cou.Value.puppetOf;
      Countries countries = Countries.France;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).Count<KeyValuePair<Countries, Country>>() > 1;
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
    conditionsFormatterArray[0].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.GRU].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.GRU].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddCountryIdeology(gameState, Countries.BurkinaFaso, Country.GovernmentType.MarketAuthoritarian).AddPuppetDiplomacyVector(gameState, -5f, Countries.France);
    unitOfWorkArray[0].AddPoliticPower(5, gameState.politicPositions[PoliticPosition.GRU].Value).AddPoliticLoyalty(-5, gameState.politicPositions[PoliticPosition.GRU].Value).AddSpecialServices(-10f);
    unitOfWorkArray[0].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
    {
      Traits.Atlantophobe
    });
    unitOfWorkArray[1].AddSpecialServices(-10f).AddReserveAction(-15).AddCombatability(-10f);
    float num1 = 100f - gameState.countries[Countries.BurkinaFaso].ForeignPolicyVector;
    float num2 = 100f - gameState.countries[Countries.BurkinaFaso].RelationshipWithPlayer;
    unitOfWorkArray[1].AddCountryRelations(gameState, num2, Countries.BurkinaFaso);
    unitOfWorkArray[1].AddDiplomacyVector(gameState, Countries.BurkinaFaso, num1);
    unitOfWorkArray[2].AddCountryIdeology(gameState, Countries.BurkinaFaso, Country.GovernmentType.MarketAuthoritarian).AddPuppetDiplomacyVector(gameState, -5f, Countries.France);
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
    if (choice == 2)
    {
      gameState.countries[Countries.BurkinaFaso].isCoupAvailable = true;
      gameState.countries[Countries.BurkinaFaso].puppetOf = new Countries?(Countries.France);
      gameState.countries[Countries.BurkinaFaso].ForeignPolicyVector = gameState.countries[Countries.France].ForeignPolicyVector;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
