using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.TechnologiesSystem.Technologies;
using Backend.Gamedesign.TechnologiesSystem.Utils;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils.ConditionsFormatter;

public static class ConditionsExtensions
{
  public static bool EvaluateСomparison(
    float value1,
    float value2,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    switch (conditionOperator)
    {
      case Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal:
        return (double) value1 == (double) value2;
      case Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.NotEqual:
        return (double) value1 != (double) value2;
      case Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less:
        return (double) value1 < (double) value2;
      case Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater:
        return (double) value1 > (double) value2;
      case Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE:
        return (double) value1 <= (double) value2;
      case Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE:
        return (double) value1 >= (double) value2;
      default:
        throw new NotImplementedException();
    }
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEducationCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "Education"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.Education, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEducationAccessCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "EducationAccess"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.EducationAccess, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddHealthCareCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "HealthCare"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.HealthCare, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddHealthCareAccessCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "HealthCareAccess"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.HealthCareAccess, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddReserveCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "Reserve"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.Reserve, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPoliticalPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "PoliticalPower"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.PoliticalPower, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddInflationCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["economic_window", "inflation"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}%";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) Mathf.RoundToInt((float) (((double) gameState.PriceIndex - 1.0) * 100.0)), value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddTimeCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    DecisionState decision)
  {
    string decisionEndDate = ModifsUtils.GetDecisionEndDate(decision);
    DateTime? cooldown = decision.cooldown;
    DateTime date = gameState.date;
    bool status = cooldown.HasValue && cooldown.GetValueOrDefault() <= date;
    return conditionsFormatter.AddCondition(decisionEndDate, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEventTimeCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num_event)
  {
    string eventEndDate = ModifsUtils.GetEventEndDate(num_event);
    bool status = gameState.eventsDone[num_event].expirationDate <= gameState.date;
    return conditionsFormatter.AddCondition(eventEndDate, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter CheckEvent(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num_event,
    bool yes,
    string event_name = null)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"IsEventDone{(yes ? 0 : 1)}"], (object) LanguageManager.inst["events", (!string.IsNullOrEmpty(event_name) ? event_name : $"events{num_event}Title") ?? ""]);
    return conditionsFormatter.AddCondition(text, gameState.eventsDone.ContainsKey(num_event) == yes);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddFirstNeedGoodsCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "FirstNeedsGoods"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.FirstNeedsGoods, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddLuxuryGoodsLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "LuxuryGoodsLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.LuxuryGoodsLevel, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddSpiritualContentmentCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.SpiritualContentment, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddTimeButtonCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int Id,
    Countries country)
  {
    string buttonEndDate = CountryUtils.GetButtonEndDate(gameState, country, Id);
    DateTime? endingDate = gameState.acceptedDiplomacyButtons[Id][country].endingDate;
    DateTime date = gameState.date;
    bool status = endingDate.HasValue && endingDate.GetValueOrDefault() <= date;
    return conditionsFormatter.AddCondition(buttonEndDate, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasFactionPoliticCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions fac,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int num = PoliticUtils.CountPoliticiansFromFaction(gameState, fac);
    string text = $"{LanguageManager.inst["conditions", $"PoliticHasFaction{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"]} {HighCouncilUtils.GetCurrentFactionName(gameState, fac)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}\n({LanguageManager.inst["conditions", "PoliticHasFaction2"]}: {num})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasNazMenCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int num = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != gameState.gameCharacter && pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.homeLand != Countries.Russia)).Count<KeyValuePair<Characters, CharacterInfo>>();
    string text = $"{LanguageManager.inst["conditions", "PoliticsNazmen"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AverageLoyaltyByFactionCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions faction,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    float loyaltyOfPoliticians = PoliticUtils.GetAverageLoyaltyOfPoliticians(gameState, faction, GameStateManager.inst.GameRules);
    string text = $"{LanguageManager.inst["conditions", $"FactionAverageLoyalty{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"]} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}\n({LanguageManager.inst["conditions", "PoliticLoyalty1"]}: {(int) loyaltyOfPoliticians})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) loyaltyOfPoliticians, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasFactionsDominate(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions value,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? (DoctrineUtils.IsOneParty(gameState) ? "OneFactionLeadYesOneParty" : "OneFactionLeadYesManyParty") : (DoctrineUtils.IsOneParty(gameState) ? "OneFactionLeadNoOneParty" : "OneFactionLeadNoManyParty")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, value));
    bool status = yes ? HighCouncilUtils.GetLeadingFaction(gameState) == value : HighCouncilUtils.GetLeadingFaction(gameState) != value;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasFactionsDominatePerCent(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions faction,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FactionsUpOneParty" : "FactionsUpManyParty"]} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}{"%"}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) HighCouncilUtils.GetOpenPercent(gameState, faction), (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasFactionsDominateByList(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    HashSet<Factions> factions,
    int num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string str1 = "";
    int num1 = 0;
    foreach (Factions faction in factions)
    {
      str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)}{","}";
      num1 += DoctrineUtils.IsOneParty(gameState) ? gameState.parliamentState[faction] : gameState.partyStates[faction].displayNumbersWhenMultiParty;
    }
    string str2 = str1.Remove(str1.Length - 1);
    string text = $"{LanguageManager.inst["conditions", $"FactionsLeadByList{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"]}{str2} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {num}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num1, (float) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasTwoFactionDominate(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions value1,
    Factions value2,
    int num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = string.Format(LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "TwoFactionLead" : "TwoPartyLead"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, value1), (object) HighCouncilUtils.GetCurrentFactionName(gameState, value2), (object) LanguageManager.inst["text_formatting", conditionOperator.ToString()], (object) num);
    bool сomparison = ConditionsExtensions.EvaluateСomparison(DoctrineUtils.IsOneParty(gameState) ? (float) (gameState.parliamentState[value1] + gameState.parliamentState[value2]) : (float) (gameState.partyStates[value1].displayNumbersWhenMultiParty + gameState.partyStates[value2].displayNumbersWhenMultiParty), (float) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasThreeFactionDominate(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions value1,
    Factions value2,
    Factions value3,
    int num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = string.Format(LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "ThreeFactionLead" : "ThreePartyLead"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, value1), (object) HighCouncilUtils.GetCurrentFactionName(gameState, value2), (object) HighCouncilUtils.GetCurrentFactionName(gameState, value3), (object) LanguageManager.inst["text_formatting", conditionOperator.ToString()], (object) num);
    bool сomparison = ConditionsExtensions.EvaluateСomparison(DoctrineUtils.IsOneParty(gameState) ? (float) (gameState.parliamentState[value1] + gameState.parliamentState[value2] + gameState.parliamentState[value3]) : (float) (gameState.partyStates[value1].displayNumbersWhenMultiParty + gameState.partyStates[value2].displayNumbersWhenMultiParty + gameState.partyStates[value3].displayNumbersWhenMultiParty), (float) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasFourFactionDominate(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions value1,
    Factions value2,
    Factions value3,
    Factions value4,
    int num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = string.Format(LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState) ? "FourFactionLead" : "FourPartyLead"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, value1), (object) HighCouncilUtils.GetCurrentFactionName(gameState, value2), (object) HighCouncilUtils.GetCurrentFactionName(gameState, value3), (object) HighCouncilUtils.GetCurrentFactionName(gameState, value4), (object) LanguageManager.inst["text_formatting", conditionOperator.ToString()], (object) num);
    bool сomparison = ConditionsExtensions.EvaluateСomparison(DoctrineUtils.IsOneParty(gameState) ? (float) (gameState.parliamentState[value1] + gameState.parliamentState[value2] + gameState.parliamentState[value3] + gameState.parliamentState[value4]) : (float) (gameState.partyStates[value1].displayNumbersWhenMultiParty + gameState.partyStates[value2].displayNumbersWhenMultiParty + gameState.partyStates[value3].displayNumbersWhenMultiParty + gameState.partyStates[value4].displayNumbersWhenMultiParty), (float) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddKGBLoyalCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.SpecialServicesLoyalty, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddWarheadsQuantityCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "WarheadsQuantity"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.WarheadsQuantity, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter ISCPSUHasPower(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes = true)
  {
    string text = LanguageManager.inst["conditions", $"ISCPSUHasPower{(yes ? 0 : 1)}"];
    bool status = yes ? !gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType == 3)) : gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType == 3));
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddLeaderTypeCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    Country.LeaderType leader,
    bool yes)
  {
    string text = $"{LanguageManager.inst["leader_type_name", "Icon_name"]} {LanguageManager.inst["leader_type_name", "state"]} {CountryUtils.GetCountryName(gameState, country)} {(yes ? "–" : LanguageManager.inst["leader_type_name", "no"])} «{LanguageManager.inst["leader_type_name", $"{leader}"]}»";
    bool status = yes ? gameState.countries[country].leaderType == leader : gameState.countries[country].leaderType != leader;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddGeneralsLoyalCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.MilitaryStaffLoyalty, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDefconCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "DEFCON"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.Defcon, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddExportCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "Export"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.Export, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDiplomacyVectorCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries cou,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator,
    bool change_name = false)
  {
    string text = $"{LanguageManager.inst["conditions", "DiplomacyVector"]} {CountryUtils.GetCountryName(gameState, cou, change_name)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.countries[cou].ForeignPolicyVector, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddStabilityCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries cou,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator,
    bool change_name = false)
  {
    string text = $"{LanguageManager.inst["conditions", "StabilityVector"]} {CountryUtils.GetCountryName(gameState, cou, change_name)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.countries[cou].Stability, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPoliticLoyaltyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", "PoliticLoyalty"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}" + $"\n({LanguageManager.inst["conditions", "PoliticLoyalty1"]}: {(int) PoliticUtils.GetAveragePolLoyalty(gameState)})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) PoliticUtils.GetAveragePolLoyalty(gameState), (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMinisterLoyaltyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", "MinisterLoyalty"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}" + $"\n({LanguageManager.inst["conditions", "MinisterLoyalty1"]}: {(int) PoliticUtils.GetAverageMinistersPolLoyalty(gameState)})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) PoliticUtils.GetAverageMinistersPolLoyalty(gameState), (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPowerfulPoliticCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    int how,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    double num = PoliticUtils.GetPowerfulPoliticians(gameState, how).Average<Characters>((Func<Characters, int>) (p => PoliticUtils.CalculateBotToPlayerRelations(p, gameState, GameStateManager.inst.GameRules)));
    string text = string.Format(LanguageManager.inst["conditions", "MinisterLoyalty2"], (object) how, (object) LanguageManager.inst["text_formatting", conditionOperator.ToString()], (object) value) + $"\n({LanguageManager.inst["conditions", "MinisterLoyalty3"]}: {(int) num})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) num, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAllSubjectsLoyalty(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    float num = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      Countries? puppetOf = cou.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && cou.Value.puppetType < Country.PuppetType.PuppetOtherState;
    })).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.RelationshipWithPlayer));
    string text = $"{LanguageManager.inst["conditions", "SubjectLoyalty"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry)}: {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}" + $"\n({LanguageManager.inst["conditions", "SubjectLoyalty1"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry)}: {(int) num})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) num, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCapturedMarketZoneCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    MarketEuropeZone marketEuropeZone,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", $"capturedMarketOf{marketEuropeZone}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.marketCaptured[marketEuropeZone], (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddRelationsWithCountryCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", "RelationsCountry"]} {CountryUtils.GetCountryName(gameState, country, true)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.countries[country].RelationshipWithPlayer, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddLiberalizationVectorCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", "LiberalizationCountry"]} {CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.countries[country].LiberalizationVector, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckUnderOurInfl(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes = true)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"CheckCountryInfluence{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country));
    bool flag = ConditionsExtensions.IsCountryUnderOurInfluence(gameState, country);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  private static bool IsCountryUnderOurInfluence(GameState gameState, Countries country)
  {
    Countries? puppetOf1 = gameState.countries[country].puppetOf;
    Countries playerCountry1 = gameState.playerCountry;
    if (puppetOf1.GetValueOrDefault() == playerCountry1 & puppetOf1.HasValue)
      return true;
    if (gameState.countries[country].puppetOf.HasValue)
    {
      Countries key = gameState.countries[country].puppetOf.Value;
      Countries? puppetOf2 = gameState.countries[key].puppetOf;
      Countries playerCountry2 = gameState.playerCountry;
      if (puppetOf2.GetValueOrDefault() == playerCountry2 & puppetOf2.HasValue)
        return true;
    }
    return false;
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckUnderInfl(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    Countries country2,
    bool yes = true,
    bool change_name = false)
  {
    string text = $"{CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["conditions", $"CheckCountryInfluence{(yes ? 2 : 3)}"]} {CountryUtils.GetCountryName(gameState, country2, change_name)}";
    int num;
    if (!yes)
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries countries = country2;
      num = !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) ? 1 : 0;
    }
    else
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries countries = country2;
      num = puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue ? 1 : 0;
    }
    bool status = num != 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddSovietMilitaryBaseCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? "StateHasBase" : "StateHasNoBase"], (object) CountryUtils.GetCountryName(gameState, country), (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true));
    bool flag = gameState.countries[country].hasBase == Country.BasesType.Soviet;
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAmericanMilitaryBaseCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? "StateHasBase" : "StateHasNoBase"], (object) CountryUtils.GetCountryName(gameState, country), (object) CountryUtils.GetCountryName(gameState, Countries.USA, true));
    bool status = yes ? gameState.countries[country].hasBase == Country.BasesType.American : gameState.countries[country].hasBase != 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEconomyAllianceCountInZone(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Country.EconomyAllianceType econTyupe,
    Country.ZoneType zoneTyupe,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int num = 0;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.economyAlliance == econTyupe && str.Value.zoneType == zoneTyupe)))
      ++num;
    string text = $"{LanguageManager.inst["conditions", "NumberOfCountries"]} «{CountryUtils.GetEconomicAllianceName(gameState, econTyupe)}» {LanguageManager.inst["country_names", $"ZR{(int) zoneTyupe}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMilitaryAllianceCountInZone(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Country.MilitaryAllianceType milTyupe,
    Country.ZoneType zoneTyupe,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int num = 0;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.militaryAlliance == milTyupe && str.Value.zoneType == zoneTyupe)))
      ++num;
    string text = $"{LanguageManager.inst["conditions", "NumberOfCountries"]} «{CountryUtils.GetMilitaryAllianceName(gameState, milTyupe)}» {LanguageManager.inst["country_names", $"ZR{(int) zoneTyupe}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAmericanPresidentCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    AmericanPresident president,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"usa_president_condition{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, gameState.regionsStorage[Regions.California], true), (object) LanguageManager.inst["usa_presidents", $"president{(int) president}"]);
    bool flag = gameState.activeModificators.ContainsKey(85) && gameState.americanPresident == president;
    return conditionsFormatter.AddCondition(text, yes ? flag : !flag);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckCountry(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries cou,
    bool yes,
    bool change_name = false)
  {
    string text = $"{CountryUtils.GetCountryName(gameState, cou, change_name)} {LanguageManager.inst["conditions", $"Exist{(yes ? 0 : 1)}"]}";
    bool status = yes ? gameState.countries[cou].activeInGame : !gameState.countries[cou].activeInGame;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMilitaryAllianceCount(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int number,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None)
  {
    int num = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.militaryAlliance == milTyupe && cou.Key != gameState.playerCountry)).Count<KeyValuePair<Countries, Country>>();
    string text = $"{LanguageManager.inst["conditions", "CountCountriesInAlliance"]} {CountryUtils.GetMilitaryAllianceName(gameState, milTyupe)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {number}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) number, conditionOperator);
    if (!сomparison)
      text += $"\n({LanguageManager.inst["conditions", "CountCountriesInAlliance"]} {CountryUtils.GetMilitaryAllianceName(gameState, milTyupe)}: {num})";
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddSubjectCountryCount(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int number,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int num = CountryUtils.GetRepublicsOfPlayerKeys(gameState).Count<Countries>();
    string text = $"{LanguageManager.inst["flag_desc", "flag_subjects"]} {CountryUtils.GetCountryName(gameState, Countries.USSR, true)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {number}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) number, conditionOperator);
    if (!сomparison)
      text += $"\n({LanguageManager.inst["flag_desc", "flag_subjects"]}: {CountryUtils.GetCountryName(gameState, Countries.USSR, true)}: {num})";
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEconomyAllianceCount(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int number,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator,
    Country.EconomyAllianceType econTyupe = Country.EconomyAllianceType.None)
  {
    int num = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.economyAlliance == econTyupe)).Count<KeyValuePair<Countries, Country>>();
    string text = $"{LanguageManager.inst["conditions", "CountCountriesInAlliance"]} {CountryUtils.GetEconomicAllianceName(gameState, econTyupe)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {number}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) number, conditionOperator);
    if (!сomparison)
      text += $"\n({LanguageManager.inst["conditions", "CountCountriesInAlliance"]} {CountryUtils.GetEconomicAllianceName(gameState, econTyupe)}: {num})";
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAllEconomyAllianceMembersRelationsCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int number,
    Country.EconomyAllianceType econTyupe = Country.EconomyAllianceType.None)
  {
    bool status = !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == econTyupe && c.Key != gameState.playerCountry && (double) c.Value.RelationshipWithPlayer <= (double) number));
    string text = $"{string.Format(LanguageManager.inst["conditions", "addEcomomyAllianceMembersRelationsConditions"], (object) CountryUtils.GetEconomicAllianceName(gameState, econTyupe))} {LanguageManager.inst["text_formatting", "Greater"]} {number}";
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAllMilitaryAllianceRelationsCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int number,
    Country.MilitaryAllianceType militaryAlliance = Country.MilitaryAllianceType.None)
  {
    bool status = !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == militaryAlliance && c.Key != gameState.playerCountry && (double) c.Value.RelationshipWithPlayer <= (double) number));
    string text = $"{string.Format(LanguageManager.inst["conditions", "addEcomomyAllianceMembersRelationsConditions"], (object) CountryUtils.GetMilitaryAllianceName(gameState, militaryAlliance))} {LanguageManager.inst["text_formatting", "Greater"]} {number}";
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMilitaryAllianceCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None)
  {
    string militaryAllianceName = CountryUtils.GetMilitaryAllianceName(gameState, milTyupe);
    string text = milTyupe == Country.MilitaryAllianceType.None ? string.Format(LanguageManager.inst["conditions", "StateIsNoMilitaryUnion"], (object) CountryUtils.GetCountryName(gameState, country, true), (object) militaryAllianceName) : string.Format(LanguageManager.inst["conditions", milTyupe != Country.MilitaryAllianceType.OfficialNeutrality ? (yes ? "StateIsInMilitaryAlliance" : "StateIsNoMilitaryAlliance") : (yes ? "StateIsInMilitaryAlliance1" : "StateIsNoMilitaryAlliance1")], (object) CountryUtils.GetCountryName(gameState, country), (object) militaryAllianceName);
    bool status = milTyupe == Country.MilitaryAllianceType.None ? gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.None : (yes ? gameState.countries[country].militaryAlliance == milTyupe : gameState.countries[country].militaryAlliance != milTyupe);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEconomyAllianceCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes,
    Country.EconomyAllianceType econTyupe = Country.EconomyAllianceType.None)
  {
    string economicAllianceName = CountryUtils.GetEconomicAllianceName(gameState, econTyupe);
    string text = econTyupe == Country.EconomyAllianceType.None ? string.Format(LanguageManager.inst["conditions", "StateIsNoEconomyUnion"], (object) CountryUtils.GetCountryName(gameState, country), (object) economicAllianceName) : string.Format(LanguageManager.inst["conditions", yes ? "StateIsInMilitaryAlliance" : "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, country), (object) economicAllianceName);
    bool status = econTyupe == Country.EconomyAllianceType.None ? gameState.countries[country].economyAlliance == Country.EconomyAllianceType.None : (yes ? gameState.countries[country].economyAlliance == econTyupe : gameState.countries[country].economyAlliance != econTyupe);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPuppetCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    Country.PuppetType puppetType = Country.PuppetType.None,
    bool yes = false)
  {
    string str = yes ? puppetType.ToString() : puppetType.ToString() + "0";
    string text = string.Format(LanguageManager.inst["conditions", str], (object) CountryUtils.GetCountryName(gameState, country));
    bool flag = CountryUtils.PuppetList(gameState, country, puppetType).Count > 0;
    return conditionsFormatter.AddCondition(text, yes ? flag : !flag);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCountryTradeCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = $"{LanguageManager.inst["conditions", yes ? "HaveTrade" : "HaveNotTrade"]} {CountryUtils.GetCountryName(gameState, country)}";
    bool status = yes ? gameState.countries[country].trade : !gameState.countries[country].trade;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter IsNotAtWarSide(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    WarInfo warInfo)
  {
    string text = $"{CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["wars_window", "notInWarSide"]}";
    bool status = !warInfo.firstSideSupporters.Contains(country) && !warInfo.secondSideSupporters.Contains(country);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter IsCountryHasWar(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes = false)
  {
    string text = $"{CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["wars_window", $"isInWar{(yes ? 0 : 1)}"]}";
    bool flag = gameState.currentWars.Any<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c => c.Value.secondSideMapCountry == country || c.Value.firstSideMapCountry == country));
    return conditionsFormatter.AddCondition(text, yes ? flag : !flag);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter UsedNapalm(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    WarInfo.WarSectorInfo sector)
  {
    string text = LanguageManager.inst["wars_window", "usedNo"];
    bool status = !sector.napalmAttacked;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter UsedChemicalWeapon(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    WarInfo.WarSectorInfo sector)
  {
    string text = LanguageManager.inst["wars_window", "usedNo"];
    bool status = !sector.chemicalAttacked;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter RegionNotUnderOurSide(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    WarInfo.WarSectorInfo sector,
    int ourSide)
  {
    string text = LanguageManager.inst["wars_window", "notUnderOurSide"];
    bool status = sector.ControlledBy != ourSide;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckIsFactionLegal(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Factions fac,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? (DoctrineUtils.IsOneParty(gameState) ? "IsFactionLegal" : "IsPartyLegal") : (DoctrineUtils.IsOneParty(gameState) ? "IsFactionIllegal" : "IsPartyIllegal")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, fac));
    bool status = yes ? gameState.factionsStates[fac].factionBanState == FactionState.FactionBanState.Legal : gameState.factionsStates[fac].factionBanState == FactionState.FactionBanState.Banned;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckMinisterCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    PoliticPosition post,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? "PostOccupied" : "PostVacant"], (object) PoliticUtils.GetPositionStringName(gameState, post, true));
    bool status = yes ? gameState.politicPositions[post].HasValue : !gameState.politicPositions[post].HasValue;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckAllMinisterCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState)
  {
    string text = string.Format(LanguageManager.inst["conditions", "AllPostOccupied"]);
    bool status = PoliticUtils.AreAllPoliticalPositionsFilled(gameState);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter NoEventsCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState)
  {
    string text = LanguageManager.inst["politics_window", "no_event"];
    bool status = gameState.currentEventsIds.Count <= 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckThisMinisterCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    PoliticPosition pos)
  {
    return conditionsFormatter.AddCondition($"{PoliticUtils.GetPositionStringName(gameState, pos)} - {LanguageManager.inst["politics_window", "has_position"]}", gameState.politicPositions[pos].HasValue);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCountryPartyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes,
    Countries country,
    Country.PartyName party = Country.PartyName.None)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? (party == Country.PartyName.None ? "CountryPartyYes0" : "CountryPartyYes") : (party == Country.PartyName.None ? "CountryPartyNo0" : "CountryPartyNo")], (object) CountryUtils.GetCountryName(gameState, country), (object) CountryUtils.GetPartyName(gameState, country, party).Item1);
    bool status = yes ? gameState.countries[country].rulingPartyName == party : gameState.countries[country].rulingPartyName != party;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCountryIsInOurCountryCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = $"{LanguageManager.inst["country_names", $"{country}_default"]} {LanguageManager.inst["conditions", $"AddCountryIsInOurCountry{(yes ? 0 : 1)}"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)}";
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    bool status = yes ? republicsOfPlayerKeys.Contains(country) : !republicsOfPlayerKeys.Contains(country);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCountryUnderSanctionsCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes = false,
    bool change_name = false)
  {
    string text = $"{CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["conditions", $"CountryUnderOurSanctions{(yes ? 0 : 1)}"]}";
    bool status = yes ? gameState.countries[country].underOurSanctions : !gameState.countries[country].underOurSanctions;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryNuclearWeapon(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"NuclearWeaponRepublic{(yes ? 2 : 3)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool status = yes ? gameState.countries[country].hasNuclearWeapon : !gameState.countries[country].hasNuclearWeapon;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCountryPuppetCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country_puppet,
    Countries country,
    Country.PuppetType puppetType = Country.PuppetType.None)
  {
    string str;
    switch (puppetType)
    {
      case Country.PuppetType.Autonomy:
        str = string.Format(LanguageManager.inst["puppet_type_name", "Autonomy"], (object) CountryUtils.GetCountryName(gameState, country, true));
        break;
      case Country.PuppetType.InnerState:
        str = string.Format(LanguageManager.inst["puppet_type_name", "InnerState"], (object) CountryUtils.GetCountryName(gameState, country, true));
        break;
      case Country.PuppetType.EqualState:
        str = string.Format(LanguageManager.inst["puppet_type_name", "EqualState"], (object) CountryUtils.GetCountryName(gameState, country, true));
        break;
      case Country.PuppetType.PuppetOtherState:
        str = string.Format(LanguageManager.inst["puppet_type_name", "PuppetOtherState"], (object) CountryUtils.GetCountryName(gameState, country, true));
        break;
      case Country.PuppetType.Occupied:
        str = string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, country, true));
        break;
      default:
        str = string.Format(LanguageManager.inst["puppet_type_name", "UnderInfluence"], (object) CountryUtils.GetCountryName(gameState, country, true));
        break;
    }
    string text = string.Format(LanguageManager.inst["conditions", puppetType == Country.PuppetType.None ? "CheckPuppetType1" : "CheckPuppetType"], (object) str, (object) CountryUtils.GetCountryName(gameState, country_puppet));
    int num;
    if (puppetType == Country.PuppetType.None)
      num = gameState.countries[country_puppet].puppetType == puppetType ? 1 : 0;
    else if (gameState.countries[country_puppet].puppetType == puppetType)
    {
      Countries? puppetOf = gameState.countries[country_puppet].puppetOf;
      Countries countries = country;
      num = puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue ? 1 : 0;
    }
    else
      num = 0;
    bool status = num != 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddSoldiersLoyalCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "ArmyLoyalty"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.ArmyLoyalty, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddArmyQuantityLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.ArmyQuantityLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddColonyLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = string.Format(LanguageManager.inst["conditions", "MoonColony"], (object) LanguageManager.inst["text_formatting", conditionOperator.ToString()], (object) value, (object) gameState.activeDecisions[79].level);
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.activeDecisions[79].level, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPLOCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int index = 0;
    Country country = gameState.countries[Countries.Israel];
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Israel{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) country.additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddHamasCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int index = 1;
    Country country = gameState.countries[Countries.Israel];
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Israel{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) country.additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMilosevicPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int index = 0;
    Country country = gameState.countries[Countries.Yugoslavia].activeInGame ? gameState.countries[Countries.Yugoslavia] : gameState.countries[Countries.SecondYugoslavia];
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Yugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) country.additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddSheshelPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    Country country = gameState.countries[Countries.Yugoslavia].activeInGame ? gameState.countries[Countries.Yugoslavia] : gameState.countries[Countries.SecondYugoslavia];
    int index = 1;
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Yugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) country.additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddYugoslavianLeftPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    Country country = gameState.countries[Countries.SecondYugoslavia];
    int index = 2;
    string text = $"{LanguageManager.inst["country_additionalDescription", $"SecondYugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) country.additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddYugoslavianDemocraticPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    Country country = gameState.countries[Countries.SecondYugoslavia];
    int index = 3;
    string text = $"{LanguageManager.inst["country_additionalDescription", $"SecondYugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) country.additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddOldYugoslavsPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int index = 2;
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Yugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.countries[Countries.Yugoslavia].additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMilitaryYugoslavsPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int index = 3;
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Yugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.countries[Countries.Yugoslavia].additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddNewYugoslavsPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int index = 4;
    string text = $"{LanguageManager.inst["country_additionalDescription", $"Yugoslavia{index}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.countries[Countries.Yugoslavia].additionalValues[index], (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddModifiesActiveCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? "ActiveEnabled" : "ActiveDisabled"], (object) LanguageManager.inst["modif_names", $"modif{num}"]);
    bool status = yes ? gameState.activeModificators.ContainsKey(num) : !gameState.activeModificators.ContainsKey(num);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDiplomacyButtonActive(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    Countries country,
    bool yes,
    bool addCountry = false,
    string button_name = null)
  {
    if (button_name == null)
      button_name = LanguageManager.inst["buttons_names", $"button{num}"];
    string str = yes ? "Active" : "UnActive";
    string text = string.Format(LanguageManager.inst["conditions", $"hasDiplomacyButton{str}{(addCountry ? 1 : 0)}"], (object) button_name, (object) CountryUtils.GetCountryName(gameState, country));
    Dictionary<Countries, DiplomacyButtonState> dictionary;
    bool flag = gameState.activeDiplomacyButtons.TryGetValue(num, out dictionary) && dictionary.Keys.Contains<Countries>(country);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDiplomacyButtonActiveNotCountry(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    Countries country,
    bool yes,
    string button_name = null)
  {
    if (button_name == null)
      button_name = LanguageManager.inst["buttons_names", $"button{num}"];
    string str = yes ? "Active" : "UnActive";
    string text = string.Format(LanguageManager.inst["conditions", "hasDiplomacyButton" + str], (object) button_name, (object) CountryUtils.GetCountryName(gameState, country));
    bool flag = gameState.activeDiplomacyButtons.ContainsKey(num);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDiplomacyButtonAccepted(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    Countries country,
    bool yes,
    bool addCountry = false,
    string button_name = null)
  {
    if (button_name == null)
      button_name = LanguageManager.inst["buttons_names", $"button{num}"];
    string str = yes ? "Yes" : "No";
    string text = string.Format(LanguageManager.inst["conditions", $"hasDiplomacyButtonAccepted{(addCountry ? 1 : 0)}_{str}"], (object) button_name, (object) CountryUtils.GetCountryName(gameState, country));
    Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
    // ISSUE: explicit non-virtual call
    bool flag = gameState.acceptedDiplomacyButtons != null && gameState.acceptedDiplomacyButtons.TryGetValue(num, out dictionary) && dictionary != null && __nonvirtual (dictionary.ContainsKey(country));
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddModifiesStatusCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    int level,
    bool yes,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal)
  {
    string text;
    bool status;
    if (yes && gameState.activeModificators.ContainsKey(num))
    {
      text = string.Format(LanguageManager.inst["conditions", "CheckModifesStatus"], (object) LanguageManager.inst["modif_names", $"modif{num}"], (object) LanguageManager.inst["modif_desc", $"modif{num}var{level}"], (object) (gameState.activeModificators.ContainsKey(num) ? gameState.activeModificators[num].level : 0));
      status = gameState.activeModificators.ContainsKey(num) && gameState.activeModificators[num].level == level;
    }
    else if (gameState.activeModificators.ContainsKey(num))
    {
      status = ConditionsExtensions.EvaluateСomparison((float) gameState.activeModificators[num].level, (float) level, conditionOperator);
      text = $"{LanguageManager.inst["conditions", "CheckModifesLevel"]} «{LanguageManager.inst["modif_names", $"modif{num}"]}» {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {level}";
    }
    else
    {
      if (yes)
        text = string.Format(LanguageManager.inst["conditions", "CheckModifesStatus"], (object) LanguageManager.inst["modif_names", $"modif{num}"], (object) LanguageManager.inst["modif_desc", $"modif{num}var{level}"], (object) (gameState.activeModificators.ContainsKey(num) ? gameState.activeModificators[num].level : 0));
      else
        text = $"{LanguageManager.inst["conditions", "CheckModifesLevel"]} «{LanguageManager.inst["modif_names", $"modif{num}"]}» {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {level}";
      status = false;
    }
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter CheckModifiesStatusCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    int level,
    bool yes)
  {
    string str1 = LanguageManager.inst["modif_names", $"modif{num}"];
    string str2 = LanguageManager.inst["modif_desc", $"modif{num}var{level}"];
    string str3 = $"CheckModifesStatus{(yes ? 0 : 1)}";
    string text = string.Format(LanguageManager.inst["conditions", str3], (object) str1, (object) str2);
    ModificatorState modificatorState1;
    ModificatorState modificatorState2;
    bool status = yes ? gameState.activeModificators.TryGetValue(num, out modificatorState2) && modificatorState2.level == level : !gameState.activeModificators.TryGetValue(num, out modificatorState1) || modificatorState1.level != level;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDecisionAcceptedCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int num,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", yes ? "DecisionEnabled" : "DecisionDisabled"], (object) LanguageManager.inst["decision_names", $"decision{num}"]);
    bool status = yes ? gameState.acceptedDecisions.Contains(num) : !gameState.acceptedDecisions.Contains(num);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddKGBPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "SpecialServices"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.SpecialServices, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCountryHasRegionCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    Regions reg,
    bool yes,
    bool change_name = false)
  {
    bool flag = CountryUtils.CheckIfCountryHasRegion(gameState, country, reg);
    string text = $"{CountryUtils.GetCountryName(gameState, country, change_name)} {LanguageManager.inst["conditions", $"HasRegion{(yes ? 0 : 1)}"]} {LanguageManager.inst["regions", $"{reg}"]}";
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckWarResultsWin(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Wars war,
    WarInfo.WarResultStatus side,
    bool needEnding = false,
    bool condition = false,
    string add = null)
  {
    string str1 = LanguageManager.inst["war_sides_names", $"war_{war}_side{(side == WarInfo.WarResultStatus.FirstSideWin ? 1 : 2)}"];
    string str2 = LanguageManager.inst["wars", $"war{war}"];
    string text = string.Format(LanguageManager.inst["conditions", "CheckWarResults"], (object) str1, (object) str2);
    bool status;
    if (needEnding)
    {
      text += add;
      WarEndingInfo warEndingInfo;
      status = ((!gameState.endedWars.TryGetValue(war, out warEndingInfo) ? 0 : (warEndingInfo.warResultStatus == side ? 1 : 0)) & (condition ? 1 : 0)) != 0;
    }
    else
    {
      WarEndingInfo warEndingInfo;
      status = gameState.endedWars.TryGetValue(war, out warEndingInfo) && warEndingInfo.warResultStatus == side;
    }
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckEndedWar(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Wars war)
  {
    string str = LanguageManager.inst["wars", $"war{war}"];
    string text = string.Format(LanguageManager.inst["conditions", "CheckWarEnded"], (object) str);
    bool status = gameState.endedWars.ContainsKey(war);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCombatabilityCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "Combatability"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.Combatability, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddValueCheckNowCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    int num,
    int now,
    bool yes)
  {
    string text = LanguageManager.inst["conditions", yes ? "ValueCheckNowYes" : "ValueCheckNowNo"];
    bool status = yes ? num == now : num != now;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDefconCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "DEFCON"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.Defcon, (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddLiberalizationLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.LiberalizationLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddOrderLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "OrderLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.OrderLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddHousingLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "HousingLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.HousingLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddUnityLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "UnityLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.UnityLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAmericanEconomyLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "AmericanEconomyLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.AmericanEconomyLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAmericanArmyLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "AmericanArmyLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.AmericanArmyLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddProductionPotentialCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    double ipi = (double) StatisticUtils.GetIPI(gameState);
    string text = $"{LanguageManager.inst["statistic_values_names", "ProductionPotential"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    double num = (double) value;
    int conditionOperator1 = (int) conditionOperator;
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) ipi, (float) num, (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator) conditionOperator1);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddReserveVsDebtCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "Reserve"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {LanguageManager.inst["buttons_desc", "button23var0"]}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.Reserve, (float) (gameState.USLoan + gameState.FraLoan + gameState.IMFLoan), conditionOperator);
    if (!сomparison)
      text += $"\n({LanguageManager.inst["statistic_values_names", "Reserve"]}: {gameState.Reserve}, {LanguageManager.inst["icon_desc", "icon54"]}: {gameState.USLoan + gameState.FraLoan + gameState.IMFLoan})";
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddProductionPotentialVsAmericanEconomyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    string text = $"{LanguageManager.inst["statistic_values_names", "ProductionPotential"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {LanguageManager.inst["icon_desc", "icon52"]} {CountryUtils.GetCountryName(gameState, Countries.USA, true)}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) ((int) ipi * 10), (float) (int) gameState.AmericanEconomyLevel, conditionOperator);
    if (!сomparison)
      text += $"\n({LanguageManager.inst["statistic_values_names", "ProductionPotential"]}: {(int) ipi * 10}, {LanguageManager.inst["statistic_values_names", "AmericanEconomyLevel"]}: {(int) gameState.AmericanEconomyLevel})";
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddRadicalsPowerCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.RadicalsPower, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPlannedEconomyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes)
  {
    string text = LanguageManager.inst["conditions", yes ? "CheckDoctrinePlan" : "CheckDoctrinePlanNo"];
    bool status = yes ? DoctrineUtils.IsPlannedEconomy(gameState) : !DoctrineUtils.IsPlannedEconomy(gameState);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMarketEconomyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes)
  {
    string text = LanguageManager.inst["conditions", $"CheckDoctrineMarket{(yes ? 0 : 1)}"];
    bool status = yes ? !DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsTransisitionalEconomy(gameState) : DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMixedEconomyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes)
  {
    string text = LanguageManager.inst["conditions", $"CheckDoctrineMixed{(yes ? 0 : 1)}"];
    bool status = yes ? DoctrineUtils.IsTransisitionalEconomy(gameState) : !DoctrineUtils.IsTransisitionalEconomy(gameState);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddOnePartySystemCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes)
  {
    string text = LanguageManager.inst["conditions", yes ? "CheckDoctrineGovernmentType" : "CheckDoctrineGovernmentTypeNo"];
    bool status = yes ? DoctrineUtils.IsOneParty(gameState) : !DoctrineUtils.IsOneParty(gameState);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryAuthoritarian(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryAuthoritarian{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType) || GameStateManager.inst.GameRules.authoritarian_right.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryDemocratic(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryDemocratic{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.liberal_left.Contains(governmentType) || GameStateManager.inst.GameRules.liberal_right.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryAuthoritarianLeft(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryAutorLeft{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryAuthoritarianRight(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryAutorRight{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.authoritarian_right.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryLiberalLeft(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryLiberalLeft{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.liberal_left.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryLiberalRight(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryLiberalRight{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.liberal_right.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryLeft(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryLeft{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType) || GameStateManager.inst.GameRules.liberal_left.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasCountryRight(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    bool yes)
  {
    Country.GovernmentType governmentType = gameState.countries[country].governmentType.Value;
    string text = string.Format(LanguageManager.inst["conditions", $"hasCountryRight{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true));
    bool flag = GameStateManager.inst.GameRules.authoritarian_right.Contains(governmentType) || GameStateManager.inst.GameRules.liberal_right.Contains(governmentType);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddGovernmentTypeCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    Country.GovernmentType tuype,
    bool yes = true)
  {
    string text = $"{LanguageManager.inst["icon_desc", "icon24"]} {CountryUtils.GetCountryName(gameState, country)} {LanguageManager.inst["icon_desc", $"icon{(yes ? 59 : 43)}"]} {LanguageManager.inst["government_type", $"{tuype}"]}";
    int num;
    if (!yes)
    {
      Country.GovernmentType? governmentType1 = gameState.countries[country].governmentType;
      Country.GovernmentType governmentType2 = tuype;
      num = !(governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue) ? 1 : 0;
    }
    else
    {
      Country.GovernmentType? governmentType3 = gameState.countries[country].governmentType;
      Country.GovernmentType governmentType4 = tuype;
      num = governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue ? 1 : 0;
    }
    bool status = num != 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddNewCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    string usl_text,
    bool usl)
  {
    string text = usl_text;
    bool status = usl;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCorruptionLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.CorruptionLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPoliticHasThisPostCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    PoliticPosition post,
    Characters character,
    bool yes)
  {
    string text = $"{PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["conditions", $"PoliticHasThisPost{(yes ? 0 : 1)}"]} «{PoliticUtils.GetPositionStringName(gameState, post, true)}»";
    int num;
    if (!yes)
    {
      PoliticPosition? politicPosition1 = gameState.politicPositions[character];
      PoliticPosition politicPosition2 = post;
      num = !(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue) ? 1 : 0;
    }
    else
    {
      PoliticPosition? politicPosition3 = gameState.politicPositions[character];
      PoliticPosition politicPosition4 = post;
      num = politicPosition3.GetValueOrDefault() == politicPosition4 & politicPosition3.HasValue ? 1 : 0;
    }
    bool status = num != 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPoliticHasAnyPostCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    bool yes)
  {
    string text = $"{PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["conditions", $"PoliticHasThisPost{(yes ? 0 : 1)}"]}";
    bool status = yes ? gameState.politicPositions[character].HasValue : !gameState.politicPositions[character].HasValue;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPoliticPositionHasThisFactionCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    PoliticPosition post,
    Factions faction,
    bool yes)
  {
    string[] strArray = new string[8]
    {
      $"{PoliticUtils.GetPositionStringName(gameState, post, true)} {LanguageManager.inst["conditions", $"PoliticPositionHasThisFaction{(yes ? 0 : 1)}_{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"]} {HighCouncilUtils.GetCurrentFactionName(gameState, faction)}",
      "\n",
      LanguageManager.inst["conditions", "PoliticPositionHasThisFactionAdd0"],
      ": ",
      null,
      null,
      null,
      null
    };
    GameState gameState1 = gameState;
    Characters? politicPosition = gameState.politicPositions[post];
    int character = (int) politicPosition.Value;
    strArray[4] = PoliticUtils.GetPoliticFullName(gameState1, (Characters) character);
    strArray[5] = " (";
    GameState gameState2 = gameState;
    Dictionary<Characters, CharacterInfo> characters1 = gameState.characters;
    politicPosition = gameState.politicPositions[post];
    int key1 = (int) politicPosition.Value;
    int factionFromPolitician1 = (int) PoliticUtils.GetFactionFromPolitician(characters1[(Characters) key1]);
    strArray[6] = HighCouncilUtils.GetCurrentFactionName(gameState2, (Factions) factionFromPolitician1);
    strArray[7] = ")";
    string text = string.Concat(strArray);
    int num1;
    if (!yes)
    {
      int num2 = (int) faction;
      Dictionary<Characters, CharacterInfo> characters2 = gameState.characters;
      politicPosition = gameState.politicPositions[post];
      int key2 = (int) politicPosition.Value;
      int factionFromPolitician2 = (int) PoliticUtils.GetFactionFromPolitician(characters2[(Characters) key2]);
      num1 = num2 != factionFromPolitician2 ? 1 : 0;
    }
    else
    {
      int num3 = (int) faction;
      Dictionary<Characters, CharacterInfo> characters3 = gameState.characters;
      politicPosition = gameState.politicPositions[post];
      int key3 = (int) politicPosition.Value;
      int factionFromPolitician3 = (int) PoliticUtils.GetFactionFromPolitician(characters3[(Characters) key3]);
      num1 = num3 == factionFromPolitician3 ? 1 : 0;
    }
    bool status = num1 != 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDesiredPositionCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    PoliticPosition post,
    Characters character)
  {
    string text = string.Format(LanguageManager.inst["conditions", "CharacterDesiredPosition"], (object) PoliticUtils.GetPositionStringName(gameState, post, true), (object) PoliticUtils.GetPoliticFullName(gameState, character));
    PoliticPosition? desiredPosition = gameState.characters[character].desiredPosition;
    PoliticPosition politicPosition = post;
    bool status = desiredPosition.GetValueOrDefault() == politicPosition & desiredPosition.HasValue;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddDecisionTransit(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int Id)
  {
    string text = string.Format(LanguageManager.inst["decision_desc", "decisionTransit"]);
    bool status = !gameState.decisionTransitions.ContainsKey(Id) || !(gameState.decisionTransitions[Id] > gameState.date);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddTechCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    ScienceTree tree,
    int num,
    bool yes)
  {
    AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(tree);
    string text = string.Format(LanguageManager.inst["conditions", yes ? "TechActive" : "TechDeactive"], (object) LanguageManager.inst["science_names", $"tech{technology.SubTechnologiesIds[num]}"]);
    bool status = yes ? gameState.technologies[tree][num].state == TechnologyStatus.TechnologyState.Completed : gameState.technologies[tree][num].state != TechnologyStatus.TechnologyState.Completed;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddTechInProgressCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes)
  {
    bool flag = gameState.technologies.Where<KeyValuePair<ScienceTree, TechnologyStatus[]>>((Func<KeyValuePair<ScienceTree, TechnologyStatus[]>, bool>) (t => t.Key != ScienceTree.American)).SelectMany<KeyValuePair<ScienceTree, TechnologyStatus[]>, TechnologyStatus>((Func<KeyValuePair<ScienceTree, TechnologyStatus[]>, IEnumerable<TechnologyStatus>>) (t => (IEnumerable<TechnologyStatus>) t.Value)).Count<TechnologyStatus>((Func<TechnologyStatus, bool>) (t => t.state == TechnologyStatus.TechnologyState.InProgess)) > 0;
    string text = string.Format(LanguageManager.inst["conditions", yes ? "TechInProgressYes" : "TechInProgressNo"]);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasEnemiesAlliances(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    bool yes)
  {
    string text = LanguageManager.inst["conditions", $"HasEnemiesAlliances{(yes ? 0 : 1)}"];
    bool flag = !string.IsNullOrEmpty(CountryUtils.GetStringEnemiesAlliances(gameState));
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCompetitivenessLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "CompetitivenessLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.CompetitivenessLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddForgeryLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["statistic_values_names", "ForgeryLevel"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.ForgeryLevel, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddColonialCreditCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Countries cou,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["buttons_desc", "button14var0"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) (gameState.activeDiplomacyButtons[13][cou].level / 2), value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter IsCountryWarSupporter(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Wars war,
    Countries country,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"IsCountryWarSupporter{(yes ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, country, true), (object) LanguageManager.inst["wars", $"war{war}"]);
    WarInfo warInfo;
    bool flag = gameState.currentWars.TryGetValue(war, out warInfo) && (warInfo.firstSideSupporters.Contains(country) || warInfo.secondSideSupporters.Contains(country));
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter CheckWarActive(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Wars war,
    bool yes)
  {
    string text = $"{LanguageManager.inst["wars", $"war{war}"]} {LanguageManager.inst["conditions", $"IsWarActive{(yes ? 0 : 1)}"]} ";
    bool status = gameState.currentWars.ContainsKey(war) == yes;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddWarFactionsCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Wars war,
    int faction,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int num = currentWar.PlayersSide(gameState).Value;
    string text = $"{LanguageManager.inst["conditions", "FactionsUpOneParty"]} {LanguageManager.inst["war_sides_names", $"war_{war}_side{gameState.currentWars[war].PlayersSide(gameState)}_subside{faction}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(faction == 1 ? (float) currentWar.FirstSideBalance : (float) currentWar.SecondSideBalance, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddWarOurSideControl(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Wars war,
    int side,
    int value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    WarInfo currentWar = gameState.currentWars[war];
    string text = $"{LanguageManager.inst["conditions", "WarControlBySide"]} {LanguageManager.inst["war_sides_names", $"war_{war}_side{side}"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(side == 1 ? (float) (100 - WarsUtils.GetTotalWarControl(gameState, war)) : (float) WarsUtils.GetTotalWarControl(gameState, war), (float) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddColonialCoupCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["buttons_desc", "button15var0"]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => gameState.activeDiplomacyButtons.ContainsKey(15) && gameState.activeDiplomacyButtons[15].ContainsKey(cou.Key))).Count<KeyValuePair<Countries, Country>>(), (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckDateCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int Month,
    int Year,
    bool yes)
  {
    string str = LanguageManager.inst["conditions", $"month{Month}"] ?? "";
    string text = $"{LanguageManager.inst["conditions", "Date" + (yes ? "After" : "Before")]} {str} {Year}";
    bool status = yes && (gameState.date.Year == Year && gameState.date.Month >= Month || gameState.date.Year > Year) || !yes && (gameState.date.Year == Year && gameState.date.Month <= Month || gameState.date.Year < Year);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCheckWarButtonCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Wars war,
    WarButtonsTypes button,
    bool yes)
  {
    bool status = gameState.currentWars[war].activateButtons.Contains(button) == yes;
    return conditionsFormatter.AddCondition($"{LanguageManager.inst["wars_buttons_name", (yes ? "TurnOn" : "TurnOff") ?? ""]} {LanguageManager.inst["wars_buttons_name", $"var{(int) button}Set"]}", status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter CheckDoctrine(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number,
    bool highter,
    bool yes = false)
  {
    DoctrineTransitionState doctrineTransitionState;
    if (gameState.doctrineTransitions.TryGetValue(doctrine, out doctrineTransitionState) && !doctrineTransitionState.isDone)
      return conditionsFormatter.AddCondition(string.Format(LanguageManager.inst["conditions", "AddDoctrineTransitCondition"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"]), false);
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[branch][number];
    string text = string.Format(LanguageManager.inst["conditions", $"CheckAllDoctines{(yes ? 1 : 0)}"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"], (object) LanguageManager.inst["doctrine_variant_names", $"var{num}"], (object) LanguageManager.inst["conditions", highter ? "more" : "less"], (object) DoctrineUtils.GetDoctrineVariantName(doctrine, gameState.doctrines[doctrine].branch, gameState.doctrines[doctrine].number));
    bool subDoctrineState = DoctrineUtils.GetSubDoctrineState(gameState, doctrine, branch, number, highter);
    return conditionsFormatter.AddCondition(text, subDoctrineState);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter CheckContradictoryDoctrines(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number,
    bool highter,
    bool yes = false)
  {
    bool flag = gameState.CheckContradictoryDoctrines(doctrine, new DoctrineState()
    {
      branch = branch,
      number = number
    });
    string text = string.Format(LanguageManager.inst["conditions", nameof (CheckContradictoryDoctrines)]);
    return conditionsFormatter.AddCondition(text, !flag);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter GetDoctrineType(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number,
    bool yes,
    bool change = false)
  {
    if (gameState.doctrineTransitions.ContainsKey(doctrine) && !gameState.doctrineTransitions[doctrine].isDone)
      return conditionsFormatter.AddCondition(string.Format(LanguageManager.inst["conditions", "AddDoctrineTransitCondition"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"]), false);
    int num = DoctrinesManager.inst.GetDoctrine(doctrine).Variants[branch][number];
    string text = string.Format(LanguageManager.inst["conditions", yes ? $"CheckDoctrinePlus{(change ? 1 : 0)}" : $"CheckDoctrineMinus{(change ? 1 : 0)}"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"], (object) LanguageManager.inst["doctrine_variant_names", $"var{num}"], (object) DoctrineUtils.GetDoctrineVariantName(doctrine, gameState.doctrines[doctrine].branch, gameState.doctrines[doctrine].number));
    bool status = yes ? gameState.doctrines[doctrine].branch == branch && gameState.doctrines[doctrine].number == number : gameState.doctrines[doctrine].branch != branch || gameState.doctrines[doctrine].number != number;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCharacterNotDead(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character)
  {
    string text = string.Format(LanguageManager.inst["conditions", nameof (AddCharacterNotDead)], (object) PoliticUtils.GetPoliticFullName(gameState, character));
    bool status = gameState.characters[character].status != CharacterInfo.PoliticStatus.Dead;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCharacterNotPlayer(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character)
  {
    string text = string.Format(LanguageManager.inst["conditions", nameof (AddCharacterNotPlayer)], (object) PoliticUtils.GetPoliticFullName(gameState, character));
    bool status = character != gameState.gameCharacter;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCharacterLoyalCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    float num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text;
    if (!gameState.politicPositions[character].HasValue)
      text = $"{LanguageManager.inst["conditions", "CharacterLoyalCheck0"]} {PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) num}";
    else
      text = $"{LanguageManager.inst["conditions", "CharacterLoyalCheck0"]} {PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) num} {(ValueType) '\n'} ({LanguageManager.inst["conditions", "CharacterLoyalCheck1"]}: {PoliticUtils.GetPositionStringName(gameState, (PoliticPosition) ((int) gameState.politicPositions[character] ?? 10))})";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) PoliticUtils.CalculateBotToPlayerRelations(character, gameState, GameStateManager.inst.GameRules), (float) (int) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCharLevelCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    CharacterInfo.PoliticCharacteristic charecteristic,
    int level,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    int num = gameState.characters[character].charLevel[charecteristic];
    string empty = string.Empty;
    string text;
    if (gameState.politicPositions[character].HasValue)
      text = $"{string.Format(LanguageManager.inst["conditions", "CharLevel"], (object) LanguageManager.inst["character_characteristics", charecteristic.ToString().ToLower() ?? ""])} {PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {level}\n({LanguageManager.inst["conditions", "CharacterLoyalCheck1"]}: {PoliticUtils.GetPositionStringName(gameState, gameState.politicPositions[character].Value)})";
    else
      text = $"{string.Format(LanguageManager.inst["conditions", "CharLevel"], (object) LanguageManager.inst["character_characteristics", charecteristic.ToString().ToLower() ?? ""])} {PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {level}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison((float) num, (float) level, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAverageRelationsToCharacterCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    float num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string text = $"{LanguageManager.inst["conditions", "average_rel_to"]} {PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) num}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Key != gameState.gameCharacter && c.Key != character)).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (c => c.Key.GetRelationsTo(character, gameState, GameStateManager.inst.GameRules))), (float) (int) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddReligionCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int numberOfReligion,
    bool yes)
  {
    string text = string.Format(LanguageManager.inst["conditions", $"religionModif{(yes ? 0 : 1)}"], (object) LanguageManager.inst["modif_desc", $"modif68var{numberOfReligion}"]);
    ModificatorState modificatorState;
    bool status = !yes ? !gameState.activeModificators.ContainsKey(68) || gameState.activeModificators[68].level != numberOfReligion : gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == numberOfReligion;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddAveragePolitburoRelationsToCharacterCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    float num,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    if (gameState.politBuro.Count < gameState.membersOfPolitBuro)
      return conditionsFormatter.AddIsPolitburoFull(gameState);
    string text = $"{LanguageManager.inst["conditions", (DoctrineUtils.IsOneParty(GameStateManager.inst.GameState) ? "average_Polrel_to" : "average_SovBezrel_to") ?? ""]} {PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) num}";
    bool сomparison = ConditionsExtensions.EvaluateСomparison(gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && gameState.politBuro.Contains(c.Key) && c.Key != gameState.gameCharacter && c.Key != character)).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (c => c.Key.GetRelationsTo(character, gameState, GameStateManager.inst.GameRules))), (float) (int) num, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddIsPolitburoFull(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState)
  {
    string text = $"{HighCouncilUtils.GetPolitburoName(gameState, Countries.USSR)}: {LanguageManager.inst["conditions", "PolitburoFull"]}";
    bool status = gameState.politBuro.Count >= gameState.membersOfPolitBuro;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPolitburoMemberCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    bool yes)
  {
    string text = $"{PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["conditions", (yes ? "isMember" : "isNoMember") ?? ""]} {HighCouncilUtils.GetPolitburoName(gameState, Countries.USSR)}";
    bool flag = gameState.politBuro.Contains(character);
    bool status = yes ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter HasDiplomacyButtonActive(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Countries country,
    int buttonNumber,
    bool enabled,
    bool needText = false,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton)
  {
    string str1 = diplomacyButton == DiplomacyButtonType.OneTimeButton ? $"button{buttonNumber}" : $"button{buttonNumber}var0";
    string str2 = enabled ? "Active" : "UnActive";
    int num = needText ? 1 : 0;
    string text = string.Format(LanguageManager.inst["conditions", $"hasDiplomacyButton{str2}{num}"], (object) LanguageManager.inst["buttons_names", str1], (object) CountryUtils.GetCountryName(gameState, country));
    Dictionary<Countries, DiplomacyButtonState> dictionary;
    bool flag = gameState.activeDiplomacyButtons.TryGetValue(buttonNumber, out dictionary) && dictionary.ContainsKey(country);
    bool status = enabled ? flag : !flag;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddEventAnswerAvailable(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int Id,
    int num)
  {
    Dictionary<int, EventAnswerState> dictionary1;
    if (!gameState.eventIdToChosenOptions.TryGetValue(Id, out dictionary1) || !dictionary1.ContainsKey(num))
      return conditionsFormatter;
    string text = string.Format(LanguageManager.inst["conditions", "AnswerUsesLeft"], (object) gameState.eventIdToChosenOptions[Id][num].usesLeft);
    Dictionary<int, EventAnswerState> dictionary2;
    bool status = gameState.eventIdToChosenOptions.TryGetValue(Id, out dictionary2) && dictionary2.ContainsKey(num) && dictionary2[num].usesLeft > 0;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddMinimumPolitburoMembers(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    float num)
  {
    string text = $"{LanguageManager.inst["conditions", "not_less_Politburo_members"]} {num}";
    bool status = (double) gameState.politBuro.Count >= (double) num;
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddPoliticRankCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    int num,
    bool yes = true,
    bool containted = true)
  {
    if (!containted)
      yes = false;
    PoliticPosition? politicPosition = gameState.politicPositions[character];
    string text;
    if (!politicPosition.HasValue)
    {
      text = $"{PoliticUtils.GetPoliticFullName(gameState, character)} {string.Format(LanguageManager.inst["conditions", $"CharacterRank{(yes ? 0 : 1)}"], (object) num)}";
    }
    else
    {
      string[] strArray = new string[8]
      {
        PoliticUtils.GetPoliticFullName(gameState, character),
        " ",
        string.Format(LanguageManager.inst["conditions", $"CharacterRank{(yes ? 0 : 1)}"], (object) num),
        "\n(",
        LanguageManager.inst["conditions", "CharacterLoyalCheck1"],
        ": ",
        null,
        null
      };
      GameState gameState1 = gameState;
      politicPosition = gameState.politicPositions[character];
      int position = (int) politicPosition ?? 10;
      strArray[6] = PoliticUtils.GetPositionStringName(gameState1, (PoliticPosition) position);
      strArray[7] = ")";
      text = string.Concat(strArray);
    }
    bool status = containted ? PoliticUtils.GetPowerfulPoliticians(gameState, num).Contains(character) : !PoliticUtils.GetPowerfulPoliticians(gameState, num).Contains(character);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddTraitCharacterCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character,
    Traits trait,
    bool yes = false)
  {
    string text;
    if (!gameState.politicPositions[character].HasValue)
      text = $"{PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["conditions", $"CharacterTraitCheck{(yes ? 0 : 1)}"]} {LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}";
    else
      text = $"{PoliticUtils.GetPoliticFullName(gameState, character)} {LanguageManager.inst["conditions", $"CharacterTraitCheck{(yes ? 0 : 1)}"]} {LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}\n({LanguageManager.inst["conditions", "CharacterLoyalCheck1"]}: {PoliticUtils.GetPositionStringName(gameState, (PoliticPosition) ((int) gameState.politicPositions[character] ?? 10))})";
    bool status = yes ? gameState.characters[character].traits.Contains(trait) : !gameState.characters[character].traits.Contains(trait);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter AddCharacterConspiracyCondition(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    Characters character0,
    Characters character1,
    ConspiracyInfo conspiracy,
    bool yes)
  {
    string text = gameState.politicPositions[character0].HasValue ? string.Format(LanguageManager.inst["conditions", yes ? "CharacterConsipacy1True" : "CharacterConsipacy1False"], (object) PoliticUtils.GetPoliticFullName(gameState, character0), (object) PoliticUtils.GetPoliticFullName(gameState, character1), (object) PoliticUtils.GetPositionStringName(gameState, (PoliticPosition) ((int) gameState.politicPositions[character0] ?? 10))) : string.Format(LanguageManager.inst["conditions", yes ? "CharacterConsipacy0True" : "CharacterConsipacy0False"], (object) PoliticUtils.GetPoliticFullName(gameState, character0), (object) PoliticUtils.GetPoliticFullName(gameState, character1));
    bool status = yes ? conspiracy.members.Contains(character0) : !conspiracy.members.Contains(character0);
    return conditionsFormatter.AddCondition(text, status);
  }

  public static Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter CheckEconomicSector(
    this Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter,
    GameState gameState,
    int what,
    float value,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator conditionOperator)
  {
    string str;
    bool сomparison;
    switch (what)
    {
      case 1:
        str = "LightIndustryEffectiveness";
        сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.LightIndustryEffectiveness, (float) what, conditionOperator);
        break;
      case 2:
        str = "HeavyIndustryEffectiveness";
        сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.HeavyIndustryEffectiveness, (float) what, conditionOperator);
        break;
      case 3:
        str = "ServicesEffectiveness";
        сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.ServicesEffectiveness, (float) what, conditionOperator);
        break;
      case 4:
        str = "AgroEffectiveness";
        сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.AgroEffectiveness, (float) what, conditionOperator);
        break;
      default:
        str = "ArmyIndustryEffectiveness";
        сomparison = ConditionsExtensions.EvaluateСomparison((float) (int) gameState.ArmyIndustryEffectiveness, (float) what, conditionOperator);
        break;
    }
    string text = $"{LanguageManager.inst["statistic_values_names", str]} {LanguageManager.inst["text_formatting", conditionOperator.ToString()]} {(int) value}";
    ConditionsExtensions.EvaluateСomparison((float) (int) gameState.SpecialServices, (float) (int) value, conditionOperator);
    return conditionsFormatter.AddCondition(text, сomparison);
  }
}
