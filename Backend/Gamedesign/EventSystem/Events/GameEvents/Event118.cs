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

[Event(118)]
public class Event118 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1987, 12, 1),
    endDate = new DateTime(1991, 10, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && (double) gameState.RadicalsPower + (double) gameState.LiberalizationLevel > 25.0;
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
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    List<Traits> trait = new List<Traits>()
    {
      Traits.Dissident,
      Traits.Peaceful,
      Traits.GlasnostActivist,
      Traits.Intelligent
    };
    conditionsFormatterArray[3].AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddThreeFactionLoyalNum(gameState, 10f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[0].AddThreeFactionLoyalNum(gameState, -10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    unitOfWorkArray[0].AddThreeFactionPowerNum(gameState, 10, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[0].AddCountryRelations(gameState, 15f, Countries.USA, change_name: true);
    unitOfWorkArray[0].AddTraitPoliticLoyalityByList(5f, trait);
    unitOfWorkArray[0].AddCountryZoneRelations(3f).AddHealthCare(10f).AddFreedomLevel(5f).AddLiberalizationLevel(5f);
    unitOfWorkArray[1].AddThreeFactionLoyalNum(gameState, 15f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[1].AddThreeFactionLoyalNum(gameState, -15f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    unitOfWorkArray[1].AddThreeFactionPowerNum(gameState, 15, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[1].AddCountryRelations(gameState, 25f, Countries.USA, change_name: true);
    unitOfWorkArray[1].AddTraitPoliticLoyalityByList(10f, trait);
    unitOfWorkArray[1].AddCountryZoneRelations(5f).AddHealthCare(10f).AddFreedomLevel(10f).AddLiberalizationLevel(10f).AddUnityLevel(-5f);
    unitOfWorkArray[2].AddRadicalsPower(5f).AddLiberalizationLevel(5f).AddThreeFactionLoyalNum(gameState, -10f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[3].AddSpecialServices(-25f).AddSpecialServicesLoyalty(-25f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[3].AddCountryRelations(gameState, -20f, Countries.USA, change_name: true);
    unitOfWorkArray[3].AddCountryZoneRelations(-10f);
    unitOfWorkArray[3].AddTraitPoliticLoyalityByList(-15f, trait);
    unitOfWorkArray[3].AddFreedomLevel(-10f).AddRadicalsPower(-15f).AddLiberalizationLevel(-10f).AddHealthCare(-10f).AddUnityLevel(5f).AddOrderLevel(-10f);
    unitOfWorkArray[3].AddThreeFactionLoyalNum(gameState, -10f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[3].AddThreeFactionLoyalNum(gameState, 10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    unitOfWorkArray[3].AddThreeFactionPowerNum(gameState, 10, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    if (gameState.activeModificators.ContainsKey(57) && gameState.activeModificators[57].level > 1)
      unitOfWorkArray[3].AddLevelModifies(gameState, 57, -1);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 3)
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
