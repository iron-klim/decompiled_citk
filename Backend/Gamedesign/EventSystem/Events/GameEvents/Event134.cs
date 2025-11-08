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

[Event(134)]
public class Event134 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1992, 4, 4),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.USA].activeInGame || !gameState.countries[Countries.Bulgaria].activeInGame || gameState.countries[Countries.Bulgaria].militaryAlliance != Country.MilitaryAllianceType.WarsawPact || gameState.countries[Countries.Bulgaria].puppetType != Country.PuppetType.PuppetOtherState || gameState.Reserve <= 300)
      return false;
    return gameState.doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.COMECON].number <= 0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState1, Country.EconomyAllianceType.COMECON, hypertext: true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState1, Country.EconomyAllianceType.COMECON));
    }
    conditionsFormatterArray1[0].GetDoctrineType(gameState1, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.Reformist,
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less).CheckDoctrine(gameState1, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 1, true);
    conditionsFormatterArray2[0].AddReserveCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[1].CheckDoctrine(gameState1, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0, false).CheckDoctrine(gameState1, DoctrineType.TradePolicy, AbstractDoctrine.DoctrineBranchType.Top, 0, false).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    unitOfWorkArray[0].AddCountryInCountry(gameState1, Countries.Bulgaria, Countries.USSR, true).AddIntelligentsiaLoyalty(15f).AddRadicalsPower(-10f).AddLiberalizationLevel(10f).AddUnityLevel(5f).AddReserveAction(-75).AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.NeoTrotskyist,
      Factions.LiberalDemocracy
    });
    if (gameState1.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      unitOfWorkArray[0].AddCountryMilitaryAllianceRels(gameState1, -15f, Country.MilitaryAllianceType.NATO);
    Country b = gameState1.countries[Countries.Bulgaria];
    unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      b.economyAlliance = Country.EconomyAllianceType.None;
      b.trade = false;
      b.militaryAlliance = Country.MilitaryAllianceType.None;
      b.hasBase = Country.BasesType.None;
      this.ClearDiplomacyButtonsForCountry(gameState2, Countries.Bulgaria);
    }));
    unitOfWorkArray[1].AddLiberalizationLevel(5f).AddPoliticalPower(-50f).AddIntelligentsiaLoyalty(5f).AddLiberalizationLevel(5f).AddCountryEconomyAllianceRels(gameState1, 15f, Country.EconomyAllianceType.COMECON).AddCountryLiberalizationAlliance(gameState1, -20f, econtype: Country.EconomyAllianceType.COMECON).AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal
    });
    unitOfWorkArray[1].AddChangeDoctrine(gameState1, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 1);
    unitOfWorkArray[2].AddCountryRelations(gameState1, -5f, Countries.Bulgaria);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      switch (index)
      {
        case 0:
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
          if (!conditionsFormatterArray1[index].Finalize().Item1 || !conditionsFormatterArray2[index].Finalize().Item1)
          {
            eventDrawInfo.optionsEnabled[index] = false;
            break;
          }
          break;
        case 1:
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
          if (!conditionsFormatterArray2[index].Finalize().Item1)
          {
            eventDrawInfo.optionsEnabled[index] = false;
            break;
          }
          break;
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON, hypertext: true));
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
