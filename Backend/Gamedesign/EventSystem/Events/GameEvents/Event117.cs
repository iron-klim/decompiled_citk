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

[Event(117)]
public class Event117 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 178,
    startDate = new DateTime(1989, 10, 1),
    endDate = new DateTime(1991, 9, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState))
      return false;
    return gameState.doctrines[DoctrineType.FreedomInArt].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.FreedomInArt].number != 1;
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
    conditionsFormatterArray[0].CheckDoctrine(gameState, DoctrineType.FreedomInArt, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    conditionsFormatterArray[0].HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    unitOfWorkArray[0].AddRadicalsPower(15f).AddThreeFactionLoyalNum(gameState, 10f, Factions.NeoStalinist, Factions.Conservative, Factions.SocialPatriot).AddThreeFactionPowerNum(gameState, 5, Factions.NeoStalinist, Factions.Conservative, Factions.SocialPatriot).AddIntelligentsiaLoyalty(-5f).AddCountryRelations(gameState, -15f, Countries.Russia, change_name: true).AddThreeFactionLoyalNum(gameState, -10f, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist).AddLiberalizationLevel(-10f).AddFreedomLevel(-10f).AddSpiritualContentment(-15f);
    conditionsFormatterArray[1].GetDoctrineType(gameState, DoctrineType.JudicialPower, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
    conditionsFormatterArray[1].AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[1].AddRadicalsPower(15f).AddIntelligentsiaLoyalty(-10f).AddCountryRelations(gameState, -30f, Countries.Russia, change_name: true).AddThreeFactionLoyalNum(gameState, 15f, Factions.NeoStalinist, Factions.Conservative, Factions.SocialPatriot).AddThreeFactionPowerNum(gameState, 10, Factions.NeoStalinist, Factions.Conservative, Factions.SocialPatriot).AddThreeFactionLoyalNum(gameState, -15f, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist).AddLiberalizationLevel(-15f).AddFreedomLevel(-10f).AddSpecialServices(-10f).AddSpecialServicesLoyalty(-10f).AddSpiritualContentment(-15f);
    unitOfWorkArray[2].AddRadicalsPower(5f).AddFreedomLevel(5f).AddLiberalizationLevel(5f);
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President));
  }
}
