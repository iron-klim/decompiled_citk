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

[Event(116)]
public class Event116 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1987, 7, 21),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    ModificatorState modificatorState;
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.USA].activeInGame || !gameState.activeModificators.TryGetValue(61, out modificatorState) || modificatorState.level <= 1)
      return false;
    return gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.DiplomacyLine].number <= 0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    gameState.activeModificators[61].level = 2;
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      textFormatterArray[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    int level = gameState.activeModificators[61].level;
    textFormatterArray[0].AddLevelModifies(gameState, 61, 1, true, "#FF0000");
    textFormatterArray[3].AddLevelModifies(gameState, 61, -1, true);
    unitOfWorkArray[0].AddCountryZoneRelations(3f).AddCountryRelations(gameState, 20f, Countries.USA, change_name: true).AddReserveAction(30).AddFreedomLevel(20f).AddRadicalsPower(-15f).AddIntelligentsiaLoyalty(15f).AddSpiritualContentment(20f).AddTwoFactionLoyalNum(gameState, 5f, Factions.Reformist, Factions.LiberalDemocracy).AddFourFactionLoyalNum(gameState, -5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal);
    unitOfWorkArray[1].AddIntelligentsiaLoyalty(-5f).AddUnityLevel(-5f).AddReserveAction(5).AddFactionLoyalNum(gameState, Factions.Moderate, 5f).AddTwoFactionLoyalNum(gameState, -5f, Factions.Reformist, Factions.LiberalDemocracy);
    if (gameState.doctrines[DoctrineType.FreedomInArt].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.FreedomInArt, false);
    unitOfWorkArray[2].AddFourFactionLoyalNum(gameState, 5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal).AddThreeFactionLoyalNum(gameState, -5f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy).AddFactionPowerNum(gameState, Factions.Conservative, 10);
    conditionsFormatterArray[0].HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionsFormatterArray[3].AddReserveCondition(gameState, 35, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[3].AddReserveAction(-35).AddIntelligentsiaLoyalty(10f).AddUnityLevel(10f).AddLiberalizationLevel(-10f).AddRadicalsPower(-10f).AddSpiritualContentment(15f).AddCompetitivenessLevel(5f);
    conditionsFormatterArray[4].HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[4].AddPoliticalPower(-50f).AddIntelligentsiaLoyalty(-30f).AddFreedomLevel(-25f).AddUnityLevel(-5f).AddLiberalizationLevel(-10f).AddRadicalsPower(15f).AddSpiritualContentment(-10f).AddThreeFactionLoyalNum(gameState, -10f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy).AddThreeFactionLoyalNum(gameState, 10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative).AddThreeFactionPowerNum(gameState, 7, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 1)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index == 1 || index == 2)
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{textFormatterArray[index].Finalize()}<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
    }
    unitOfWorkArray[0].AddLevelModifies(gameState, 61, 1);
    unitOfWorkArray[3].AddLevelModifies(gameState, 61, -1);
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
