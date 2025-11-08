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

[Event(103)]
public class Event103 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 188,
    startDate = new DateTime(1986, 2, 1),
    endDate = new DateTime(1986, 3, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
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
    UnitOfWork[] unitOfWorkArray3 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      if (index != 4)
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray[0].AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ForeignSecretary].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddEconomyAllianceCount(gameState1, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE, Country.EconomyAllianceType.COMECON).AddReserveCondition(gameState1, 20, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[0].AddReserveAction(-20).AddCountryLiberalization(gameState1, 30f, Countries.USSR, true).AddCountryEconomyAllianceRels(gameState1, -30f, Country.EconomyAllianceType.COMECON).AddIncomeSource(gameState1, 5f, false, IncomeSource.Oil).AddPoliticalPower(-50f);
    if (gameState1.countries[Countries.USA].activeInGame)
      unitOfWorkArray1[0].AddCountryRelations(gameState1, -20f, Countries.USA, change_name: true);
    if (gameState1.countries[Countries.China].activeInGame)
      unitOfWorkArray1[0].AddCountryRelations(gameState1, -20f, Countries.China, change_name: true);
    conditionsFormatterArray[1].AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPlannedEconomyCondition(gameState1, true).HasFourFactionDominate(gameState1, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPowerfulPoliticCondition(gameState1, 50, 20, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[1].AddText(string.Format(LanguageManager.inst["events", "events103Adds0"], (object) LanguageManager.inst["events", "events104Title"]), "#006400").AddPoliticalPower(-50f).AddThreeFactionLoyalNum(gameState1, -15f, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative).AddFourFactionLoyalNum(gameState1, 1f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByFourFaction(gameState1, 1, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
    List<Countries> countries = new List<Countries>()
    {
      Countries.Iraq,
      Countries.Syria,
      Countries.Oman,
      Countries.Libia,
      Countries.NorthYemen,
      Countries.SaudiArabia,
      Countries.Egypt,
      Countries.Jordan,
      Countries.Qatar,
      Countries.Kuwait
    };
    conditionsFormatterArray[2].AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[2].AddPoliticalPower(-50f).AddIncomeSource(gameState1, -5f, false, IncomeSource.Oil).AddReserveAction(75).AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events103Adds1"] + ": -30", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Countries key in countries)
      {
        if (gameState2.countries[key].activeInGame)
        {
          gameState2.countries[key].RelationshipWithPlayer -= 30f;
          gameState2.countries[key].ForeignPolicyVector -= 30f;
        }
      }
    }));
    conditionsFormatterArray[3].AddPlannedEconomyCondition(gameState1, true).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasTwoFactionDominate(gameState1, Factions.SocialPatriot, Factions.NeoStalinist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[3].AddPoliticalPower(-50f).AddRadicalsPower(10f).AddLiberalizationLevel(5f).AddUnityLevel(-10f).AddReserveAction(30).AddFourFactionLoyalNum(gameState1, -15f, Factions.Conservative, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy);
    if (gameState1.doctrines[DoctrineType.TradeUnions].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
      unitOfWorkArray1[3].AddChangeDoctrine(gameState1, DoctrineType.TradeUnions, AbstractDoctrine.DoctrineBranchType.Central, 0);
    if (gameState1.doctrines[DoctrineType.LabourFreedoms].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState1.doctrines[DoctrineType.LabourFreedoms].number != 2)
      unitOfWorkArray1[3].ChangeDoctrineToOnePoint(gameState1, DoctrineType.LabourFreedoms, false);
    if (gameState1.doctrines[DoctrineType.TradePolicy].number != 2)
      unitOfWorkArray1[3].ChangeDoctrineToOnePoint(gameState1, DoctrineType.TradePolicy, true);
    unitOfWorkArray1[4].AddThreeFactionLoyalNum(gameState1, -7f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy).AddTwoFactionLoyalNum(gameState1, 5f, Factions.NeoStalinist, Factions.SocialPatriot);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 4)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
