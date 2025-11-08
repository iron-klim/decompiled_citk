using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class HighCouncilUtils
{
  public static (bool status, string desc, string header) GetInvestigateButtonState(
    GameState gameState)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCondition($"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} - {LanguageManager.inst["politics_window", "has_position"]}", gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue);
    conditionsFormatter.AddCondition(LanguageManager.inst["high_council_window", "one_banned"], gameState.factionsStates.Any<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => fac.Value.factionBanState == FactionState.FactionBanState.Banned)));
    (bool, string) tuple = conditionsFormatter.Finalize();
    return (tuple.Item1, $"{LanguageManager.inst["high_council_window", "investigate_desc"]}\n{tuple.Item2}", LanguageManager.inst["high_council_window", "investigate"]);
  }

  public static void ProcessInvestigateButton(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 33, true);
  }

  public static (string title, string description) GetFactionDescription(
    GameState gameState,
    Factions faction)
  {
    List<string> values = new List<string>();
    if (HighCouncilUtils.GetLeadingFaction(gameState) == faction)
      values.Add($"<sprite=57> <color=blue>{LanguageManager.inst["high_council_window", "leading"]}</color>");
    if (gameState.partyStates[faction].lastSurvDate.AddYears(20) > gameState.date)
    {
      values.Add($"{LanguageManager.inst["high_council_window", "last_surv_date"]}: {gameState.partyStates[faction].lastSurvDate.Month}.{gameState.partyStates[faction].lastSurvDate.Year}");
      values.Add($"{LanguageManager.inst["high_council_window", "last_numb_date"]}: {gameState.partyStates[faction].numbers}");
    }
    if (!DoctrineUtils.IsOneParty(gameState))
    {
      if (gameState.partyStates[faction].type == 3)
      {
        values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu"]}</color>\"");
        values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
        values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "PoliticalPower"]} +5</color>");
        values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]} +1</color>");
        values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]} +1</color>");
        values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color>");
      }
      else
      {
        switch (faction)
        {
          case Factions.SocialPatriot:
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu1"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} -1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "UnityLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} -1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "PoliticalPower"]} -5</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu2"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "OrderLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "UnityLevel"]} -1</color>");
            break;
          case Factions.NeoTrotskyist:
            if (gameState.partyStates[faction].type == 4)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "yakovlev_4"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "HealthCareAccess"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EducationAccess"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "Ecology"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
              break;
            }
            if (gameState.partyStates[faction].type == 5)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "yakovlev_5"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} -1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "ForgeryLevel"]} +1</color>");
              break;
            }
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu3"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "PoliticalPower"]} +5</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} -1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]} -1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu4"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "Ecology"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color>");
            break;
          case Factions.NeoStalinist:
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu5"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "ArmyIndustryEffectiveness"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "ForgeryLevel"]} +1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu6"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "HousingLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FirstNeedsGoods"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color>");
            break;
          case Factions.Conservative:
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu7"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "ArmyLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "HeavyIndustryEffectiveness"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu8"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "HousingLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FirstNeedsGoods"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
            break;
          case Factions.Moderate:
            if (gameState.partyStates[faction].type == 4)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "yakovlev_4"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "HealthCareAccess"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EducationAccess"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "Ecology"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
              break;
            }
            if (gameState.partyStates[faction].type == 5)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "yakovlev_5"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} -1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "ForgeryLevel"]} +1</color>");
              break;
            }
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu9"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "OrderLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu10"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
            break;
          case Factions.Reformist:
            if (gameState.partyStates[faction].type == 4)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "yakovlev_4"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EmploymentLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "HealthCareAccess"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "EducationAccess"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "Ecology"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
              break;
            }
            if (gameState.partyStates[faction].type == 5)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "yakovlev_5"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} -1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "ForgeryLevel"]} +1</color>");
              break;
            }
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu11"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu12"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color>");
            break;
          case Factions.LiberalDemocracy:
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu13"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "CompetitivenessLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "IntelligentsiaLoyalty"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpiritualContentment"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu14"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "FreedomLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} -1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "RadicalsPower"]} +1</color=red>");
            break;
          case Factions.NationalLiberal:
            if (gameState.partyStates[faction].type == 1)
            {
              values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu15"]}</color>\"");
              values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "OrderLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} +1</color>");
              values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "WarheadsQuantity"]} +1</color>");
              values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "UnityLevel"]} -1</color>");
              break;
            }
            values.Add($"\"<color=#006A0E>{LanguageManager.inst["high_council_window", "cpsu16"]}</color>\"");
            values.Add(LanguageManager.inst["high_council_window", "if_leading"] + ":");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "OrderLevel"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "MilitaryStaffLoyalty"]} +1</color>");
            values.Add($"<color=blue>{LanguageManager.inst["statistic_values_names", "SpecialServicesLoyalty"]} +1</color>");
            values.Add($"<color=red>{LanguageManager.inst["statistic_values_names", "CorruptionLevel"]} +1</color>");
            break;
        }
      }
    }
    values.Add($"<color=#AB5600>{LanguageManager.inst["high_council_window", $"{faction}"]}</color>");
    return ($"{LanguageManager.inst["high_council_window", "ideology"]}: {LanguageManager.inst["factions_names", $"{gameState.playerCountry}_faction{(int) faction}_{0}"]}", string.Join("\n", (IEnumerable<string>) values));
  }

  public static void TickParties(GameState gameState)
  {
    if (DoctrineUtils.IsOneParty(gameState))
      return;
    Factions leadingFaction = HighCouncilUtils.GetLeadingFaction(gameState);
    if (gameState.partyStates[leadingFaction].type == 3)
    {
      gameState.PoliticalPower += 5f;
      ++gameState.MilitaryStaffLoyalty;
      ++gameState.SpecialServicesLoyalty;
      ++gameState.RadicalsPower;
    }
    else
    {
      switch (leadingFaction)
      {
        case Factions.SocialPatriot:
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            gameState.PoliticalPower -= 5f;
            --gameState.RadicalsPower;
            --gameState.LiberalizationLevel;
            ++gameState.UnityLevel;
            break;
          }
          ++gameState.OrderLevel;
          ++gameState.ArmyQuantityLevel;
          ++gameState.SpiritualContentment;
          --gameState.UnityLevel;
          break;
        case Factions.NeoTrotskyist:
          if (gameState.partyStates[leadingFaction].type == 4)
          {
            ++gameState.EmploymentLevel;
            ++gameState.HealthCareAccess;
            ++gameState.EducationAccess;
            ++gameState.Ecology;
            ++gameState.CorruptionLevel;
            break;
          }
          if (gameState.partyStates[leadingFaction].type == 5)
          {
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.FreedomLevel;
            ++gameState.SpiritualContentment;
            --gameState.RadicalsPower;
            ++gameState.ForgeryLevel;
            break;
          }
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            gameState.PoliticalPower += 5f;
            --gameState.SpecialServicesLoyalty;
            --gameState.CorruptionLevel;
            ++gameState.LiberalizationLevel;
            break;
          }
          ++gameState.Ecology;
          ++gameState.FreedomLevel;
          ++gameState.LiberalizationLevel;
          ++gameState.RadicalsPower;
          break;
        case Factions.NeoStalinist:
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.SpecialServicesLoyalty;
            ++gameState.ForgeryLevel;
            ++gameState.ArmyIndustryEffectiveness;
            break;
          }
          ++gameState.HousingLevel;
          ++gameState.EmploymentLevel;
          ++gameState.FirstNeedsGoods;
          ++gameState.RadicalsPower;
          break;
        case Factions.Conservative:
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            ++gameState.MilitaryStaffLoyalty;
            ++gameState.ArmyLoyalty;
            ++gameState.CorruptionLevel;
            ++gameState.HeavyIndustryEffectiveness;
            break;
          }
          ++gameState.HousingLevel;
          ++gameState.EmploymentLevel;
          ++gameState.FirstNeedsGoods;
          ++gameState.CorruptionLevel;
          break;
        case Factions.Moderate:
          if (gameState.partyStates[leadingFaction].type == 4)
          {
            ++gameState.EmploymentLevel;
            ++gameState.HealthCareAccess;
            ++gameState.EducationAccess;
            ++gameState.Ecology;
            ++gameState.CorruptionLevel;
            break;
          }
          if (gameState.partyStates[leadingFaction].type == 5)
          {
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.FreedomLevel;
            ++gameState.SpiritualContentment;
            --gameState.RadicalsPower;
            ++gameState.ForgeryLevel;
            break;
          }
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            ++gameState.OrderLevel;
            ++gameState.EmploymentLevel;
            ++gameState.LiberalizationLevel;
            ++gameState.RadicalsPower;
            break;
          }
          ++gameState.MilitaryStaffLoyalty;
          ++gameState.EmploymentLevel;
          ++gameState.SpecialServicesLoyalty;
          ++gameState.CorruptionLevel;
          break;
        case Factions.Reformist:
          if (gameState.partyStates[leadingFaction].type == 4)
          {
            ++gameState.EmploymentLevel;
            ++gameState.HealthCareAccess;
            ++gameState.EducationAccess;
            ++gameState.Ecology;
            ++gameState.CorruptionLevel;
            break;
          }
          if (gameState.partyStates[leadingFaction].type == 5)
          {
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.FreedomLevel;
            ++gameState.SpiritualContentment;
            --gameState.RadicalsPower;
            ++gameState.ForgeryLevel;
            break;
          }
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            ++gameState.FreedomLevel;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.SpiritualContentment;
            ++gameState.RadicalsPower;
            break;
          }
          ++gameState.FreedomLevel;
          ++gameState.IntelligentsiaLoyalty;
          ++gameState.LiberalizationLevel;
          ++gameState.RadicalsPower;
          break;
        case Factions.LiberalDemocracy:
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            ++gameState.CompetitivenessLevel;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.SpiritualContentment;
            ++gameState.CorruptionLevel;
            break;
          }
          ++gameState.FreedomLevel;
          --gameState.CorruptionLevel;
          ++gameState.LiberalizationLevel;
          ++gameState.RadicalsPower;
          break;
        case Factions.NationalLiberal:
          if (gameState.partyStates[leadingFaction].type == 1)
          {
            ++gameState.OrderLevel;
            ++gameState.ArmyQuantityLevel;
            ++gameState.WarheadsQuantity;
            --gameState.UnityLevel;
            break;
          }
          ++gameState.OrderLevel;
          ++gameState.MilitaryStaffLoyalty;
          ++gameState.SpecialServicesLoyalty;
          ++gameState.CorruptionLevel;
          break;
      }
    }
  }

  public static string GetPolitburoName(GameState gameState, Countries country)
  {
    if (country != Countries.USSR)
      return (string) null;
    return DoctrineUtils.IsOneParty(gameState) ? $"{LanguageManager.inst["politics_window", "politburo_name"]} {CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1}" : $"{LanguageManager.inst["politics_window", "SovBez_name"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)}";
  }

  public static string GetOfficialParliamentName(
    GameState gameState,
    int padej = 0,
    bool includeCountryName = false,
    Countries country = Countries.USSR,
    string Add = null)
  {
    string str = country != Countries.USSR ? LanguageManager.inst["SupremeSoviet_names", $"PR{padej}"] : (gameState.acceptedDecisions.Contains(112 /*0x70*/) ? (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? LanguageManager.inst["SupremeSoviet_names", $"GD{padej}"] : LanguageManager.inst["SupremeSoviet_names", $"MA{padej}"]) : LanguageManager.inst["SupremeSoviet_names", $"SS{padej}"]);
    if (Add != null)
      str = LanguageManager.inst["SupremeSoviet_names", $"{Add}{padej}"];
    return !includeCountryName ? str : $"{str} {CountryUtils.GetCountryName(gameState, country, true)}";
  }

  public static string GetCurrentHighCounciName(GameState gameState, int padej = 0, Countries cou = Countries.USSR)
  {
    if (DoctrineUtils.IsOneParty(gameState))
      return $"{LanguageManager.inst["SupremeSoviet_names", $"CK{padej}"]} {CountryUtils.GetPartyName(gameState, cou, gameState.countries[cou].rulingPartyName).Item1}";
    if (!gameState.acceptedDecisions.Contains(112 /*0x70*/))
      return $"{LanguageManager.inst["SupremeSoviet_names", $"SS{padej}"]} {CountryUtils.GetCountryName(gameState, cou, true)}";
    if (gameState.acceptedDecisions.Contains(112 /*0x70*/) && gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      return $"{LanguageManager.inst["SupremeSoviet_names", $"MA{padej}"]} {CountryUtils.GetCountryName(gameState, cou, true)}";
    return gameState.acceptedDecisions.Contains(112 /*0x70*/) ? $"{LanguageManager.inst["SupremeSoviet_names", $"GD{padej}"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)}" : "HighCouncilName";
  }

  public static Factions GetLeadingFaction(GameState gameState)
  {
    Dictionary<Factions, int> dictionary = new Dictionary<Factions, int>();
    gameState.GetDisplayableParliamentState(dictionary);
    KeyValuePair<Factions, int> keyValuePair = dictionary.Aggregate<KeyValuePair<Factions, int>>((Func<KeyValuePair<Factions, int>, KeyValuePair<Factions, int>, KeyValuePair<Factions, int>>) ((max, next) => next.Value <= max.Value ? max : next));
    if (!DoctrineUtils.IsOneParty(gameState) && (double) keyValuePair.Value >= (double) dictionary.Sum<KeyValuePair<Factions, int>>((Func<KeyValuePair<Factions, int>, int>) (par => par.Value)) / 2.0)
      return keyValuePair.Key;
    if ((double) dictionary[Factions.NationalLiberal] > (double) dictionary[Factions.SocialPatriot] * 0.699999988079071 && dictionary[Factions.NationalLiberal] + dictionary[Factions.SocialPatriot] / 5 > dictionary[Factions.NeoTrotskyist] + dictionary[Factions.NeoStalinist] + dictionary[Factions.Conservative] + dictionary[Factions.Moderate] + dictionary[Factions.Reformist] + dictionary[Factions.LiberalDemocracy] / 3)
      return Factions.NationalLiberal;
    if ((double) dictionary[Factions.LiberalDemocracy] > (double) dictionary[Factions.Reformist] * 0.699999988079071 && dictionary[Factions.LiberalDemocracy] + dictionary[Factions.Reformist] / 5 > dictionary[Factions.NeoTrotskyist] / 3 + dictionary[Factions.NeoStalinist] + dictionary[Factions.Conservative] + dictionary[Factions.Moderate] + dictionary[Factions.SocialPatriot] + dictionary[Factions.NationalLiberal] / 3)
      return Factions.LiberalDemocracy;
    if ((double) dictionary[Factions.Reformist] > (double) dictionary[Factions.Moderate] * 0.699999988079071 && dictionary[Factions.Reformist] + dictionary[Factions.Moderate] / 5 > dictionary[Factions.NeoTrotskyist] + dictionary[Factions.NeoStalinist] + dictionary[Factions.Conservative] + dictionary[Factions.LiberalDemocracy] / 3 + dictionary[Factions.SocialPatriot] + dictionary[Factions.NationalLiberal])
      return Factions.Reformist;
    if ((double) dictionary[Factions.Moderate] > (double) dictionary[Factions.Conservative] * 0.699999988079071 && dictionary[Factions.Moderate] + dictionary[Factions.Conservative] / 5 > dictionary[Factions.NeoTrotskyist] + dictionary[Factions.NeoStalinist] + dictionary[Factions.Reformist] / 3 + dictionary[Factions.LiberalDemocracy] + dictionary[Factions.SocialPatriot] + dictionary[Factions.NationalLiberal])
      return Factions.Moderate;
    if ((double) dictionary[Factions.NeoStalinist] > (double) dictionary[Factions.SocialPatriot] * 0.699999988079071 && dictionary[Factions.NeoStalinist] + dictionary[Factions.SocialPatriot] / 5 > dictionary[Factions.NeoTrotskyist] + dictionary[Factions.Conservative] / 3 + dictionary[Factions.Moderate] + dictionary[Factions.Reformist] + dictionary[Factions.LiberalDemocracy] + dictionary[Factions.NationalLiberal])
      return Factions.NeoStalinist;
    if ((double) dictionary[Factions.NeoTrotskyist] > (double) dictionary[Factions.LiberalDemocracy] * 0.699999988079071 && dictionary[Factions.NeoTrotskyist] + dictionary[Factions.LiberalDemocracy] / 5 > dictionary[Factions.NeoStalinist] + dictionary[Factions.Conservative] + dictionary[Factions.Moderate] + dictionary[Factions.Reformist] / 3 + dictionary[Factions.SocialPatriot] + dictionary[Factions.NationalLiberal])
      return Factions.NeoTrotskyist;
    if ((double) dictionary[Factions.SocialPatriot] > (double) dictionary[Factions.NationalLiberal] * 0.699999988079071 && dictionary[Factions.SocialPatriot] + dictionary[Factions.NationalLiberal] / 5 > dictionary[Factions.NeoTrotskyist] + dictionary[Factions.NeoStalinist] / 3 + dictionary[Factions.Conservative] + dictionary[Factions.Moderate] + dictionary[Factions.Reformist] + dictionary[Factions.LiberalDemocracy])
      return Factions.SocialPatriot;
    return (double) dictionary[Factions.Conservative] > (double) dictionary[Factions.Moderate] * 0.699999988079071 && dictionary[Factions.Conservative] + dictionary[Factions.Moderate] / 5 > dictionary[Factions.NeoStalinist] + dictionary[Factions.NeoTrotskyist] + dictionary[Factions.LiberalDemocracy] + dictionary[Factions.Reformist] / 3 + dictionary[Factions.SocialPatriot] + dictionary[Factions.NationalLiberal] ? Factions.Conservative : keyValuePair.Key;
  }

  public static void GetDisplayableParliamentState(
    this GameState gameState,
    Dictionary<Factions, int> places)
  {
    if (DoctrineUtils.IsOneParty(gameState))
    {
      gameState.GetParliamentState(places);
    }
    else
    {
      places.Clear();
      foreach (Factions key in (Factions[]) Enum.GetValues(typeof (Factions)))
      {
        if (gameState.factionsStates[key].factionBanState == FactionState.FactionBanState.Legal)
          places.Add(key, gameState.partyStates[key].displayNumbersWhenMultiParty);
        else
          places.Add(key, 0);
      }
    }
  }

  public static void GetParliamentState(this GameState gameState, Dictionary<Factions, int> places)
  {
    places.Clear();
    Factions[] values = (Factions[]) Enum.GetValues(typeof (Factions));
    foreach (Factions factions in values)
    {
      if (gameState.factionsStates[factions].factionBanState == FactionState.FactionBanState.Legal)
      {
        if (gameState.parliamentState[factions] <= 0)
        {
          gameState.parliamentState[factions]++;
          gameState.parliamentState[gameState.parliamentState.GetNumOfMax()]--;
        }
        places.Add(factions, gameState.parliamentState[factions]);
        gameState.partyStates[factions].displayNumbersWhenMultiParty = gameState.parliamentState[factions];
      }
      else
      {
        places.Add(factions, 0);
        gameState.partyStates[factions].displayNumbersWhenMultiParty = 0;
      }
    }
    Factions factions1 = (Factions) (values.Length / 2);
    IEnumerable<int> source = Enumerable.Range(0, ((IEnumerable<Factions>) values).Count<Factions>()).Where<int>((Func<int, bool>) (i => gameState.factionsStates[(Factions) i].factionBanState == FactionState.FactionBanState.Legal));
    foreach (Factions factions2 in ((IEnumerable<Factions>) values).Where<Factions>((Func<Factions, bool>) (faction => gameState.factionsStates[faction].factionBanState == FactionState.FactionBanState.Banned)))
    {
      Factions faction = factions2;
      int? nullable1 = source.Select<int, int?>((Func<int, int?>) (f => new int?(f))).FirstOrDefault<int?>((Func<int?, bool>) (fac =>
      {
        int num = (int) faction;
        int? nullable2 = fac;
        int valueOrDefault = nullable2.GetValueOrDefault();
        return num < valueOrDefault & nullable2.HasValue;
      }));
      int? nullable3 = source.Select<int, int?>((Func<int, int?>) (f => new int?(f))).LastOrDefault<int?>((Func<int?, bool>) (fac =>
      {
        int num = (int) faction;
        int? nullable4 = fac;
        int valueOrDefault = nullable4.GetValueOrDefault();
        return num > valueOrDefault & nullable4.HasValue;
      }));
      int key = source.OrderBy<int, int>((Func<int, int>) (fac => Mathf.Min(Mathf.Abs((int) (fac - faction)), Mathf.Abs((int) (faction - fac))))).First<int>();
      if (faction <= factions1)
      {
        if (nullable1.HasValue)
        {
          places[(Factions) nullable1.Value] += gameState.parliamentState[faction];
          gameState.partyStates[(Factions) nullable1.Value].displayNumbersWhenMultiParty += gameState.parliamentState[faction];
        }
        else if (nullable3.HasValue)
        {
          places[(Factions) nullable3.Value] += gameState.parliamentState[faction];
          gameState.partyStates[(Factions) nullable3.Value].displayNumbersWhenMultiParty += gameState.parliamentState[faction];
        }
        else
        {
          places[(Factions) key] += gameState.parliamentState[faction];
          gameState.partyStates[(Factions) key].displayNumbersWhenMultiParty += gameState.parliamentState[faction];
        }
      }
      else if (nullable3.HasValue)
      {
        places[(Factions) nullable3.Value] += gameState.parliamentState[faction];
        gameState.partyStates[(Factions) nullable3.Value].displayNumbersWhenMultiParty += gameState.parliamentState[faction];
      }
      else if (nullable1.HasValue)
      {
        places[(Factions) nullable1.Value] += gameState.parliamentState[faction];
        gameState.partyStates[(Factions) nullable1.Value].displayNumbersWhenMultiParty += gameState.parliamentState[faction];
      }
      else
      {
        places[(Factions) key] += gameState.parliamentState[faction];
        gameState.partyStates[(Factions) key].displayNumbersWhenMultiParty += gameState.parliamentState[faction];
      }
    }
  }

  public static float GetHiddenPercent(GameState gameState, Factions fac)
  {
    return (float) gameState.parliamentState[(int) fac] * 100f / gameState.parliamentState.GetSum();
  }

  public static float GetOpenPercent(GameState gameState, Factions fac)
  {
    Dictionary<Factions, int> places = new Dictionary<Factions, int>();
    gameState.GetDisplayableParliamentState(places);
    return (float) places[fac] * 100f / (float) places.Values.Sum();
  }

  public static string GetCurrentFactionName(
    GameState gameState,
    Factions faction,
    bool sprite = false,
    bool short_name = false)
  {
    string str1 = short_name ? "foreign_party_names" : "factions_names";
    string str2 = short_name ? "party" : nameof (faction);
    return DoctrineUtils.IsOneParty(gameState) ? (sprite ? $"<sprite={(int) (58 + faction)}>{LanguageManager.inst["factions_names", $"{gameState.playerCountry}_faction{(int) faction}_{0}"]}" : LanguageManager.inst["factions_names", $"{gameState.playerCountry}_faction{(int) faction}_{0}"]) : (sprite ? $"<sprite={(int) (58 + faction)}>{LanguageManager.inst[str1 ?? "", $"{gameState.playerCountry}_{str2}{(int) faction}_{gameState.partyStates[faction].nameType}"]}" : LanguageManager.inst[str1 ?? "", $"{gameState.playerCountry}_{str2}{(int) faction}_{gameState.partyStates[faction].nameType}"]);
  }

  public static int GetLeadingWing(GameState gameState, Factions faction)
  {
    if (DoctrineUtils.IsOneParty(gameState))
      throw new ArgumentException("ОДНОПАРТИЙНОЕ ГОСУДАРСТВО!!!!!!!!!");
    int num = (int) ((double) gameState.FreedomLevel - 50.0) / 10 + (int) (50.0 - (double) gameState.LuxuryGoodsLevel) / 10 + (int) (50.0 - (double) gameState.SelfFulfillment) / 10 + (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? 5 : -5) + (DoctrineUtils.IsPlannedEconomy(gameState) ? 5 : -5);
    switch (faction)
    {
      case Factions.SocialPatriot:
        num = num + (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Central ? 5 : -5) + (gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? -5 : 5) + (gameState.activeModificators.ContainsKey(46) || gameState.activeModificators.ContainsKey(49) ? -5 : 0) + (gameState.activeModificators.ContainsKey(47) || gameState.activeModificators.ContainsKey(48 /*0x30*/) ? 5 : 0) + (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? -5 : 5);
        break;
      case Factions.NeoTrotskyist:
        num = num + (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Central ? -5 : 5) + (gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 5 : -5) + (gameState.activeModificators.ContainsKey(46) || gameState.activeModificators.ContainsKey(49) ? 5 : 0) + (gameState.activeModificators.ContainsKey(47) || gameState.activeModificators.ContainsKey(48 /*0x30*/) ? -5 : 0) + (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 5 : -5);
        break;
      case Factions.NeoStalinist:
        num = num + (gameState.doctrines[DoctrineType.ChambersOfParliament].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.ChambersOfParliament].branch == AbstractDoctrine.DoctrineBranchType.Central ? 5 : -5) + (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number <= 0 ? -5 : 5) + (gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TradeUnions].number <= 0 ? -5 : 5) + (int) (50.0 - (double) gameState.UnityLevel) / 10 + (int) (50.0 - (double) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
        {
          Countries? puppetOf = cou.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && cou.Value.puppetType <= Country.PuppetType.EqualState;
        })).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.RelationshipWithPlayer))) / 10;
        break;
      case Factions.Conservative:
        num = num + (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Central ? 5 : -5) + (gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 5 : -5) + (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number <= 0 ? 5 : -5) + (gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TradeUnions].number <= 0 ? 5 : -5) + (int) (50.0 - (double) gameState.UnityLevel) / 10;
        break;
      case Factions.Moderate:
        num = num + (int) ((double) gameState.LiberalizationLevel - 50.0) / 10 + (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number <= 0 ? 5 : -5) + (gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TradeUnions].number <= 0 ? 5 : -5) + (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? 5 : -5) + (int) (50.0 - (double) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
        {
          Countries? puppetOf = cou.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && cou.Value.puppetType <= Country.PuppetType.EqualState;
        })).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.RelationshipWithPlayer))) / 10;
        break;
      case Factions.Reformist:
        num = num + (int) (50.0 - (double) gameState.LiberalizationLevel) / 10 + (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Central ? -5 : 5) + (gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 5 : -5) + (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number <= 0 ? -5 : 5) + (gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TradeUnions].number <= 0 ? -5 : 5);
        break;
      case Factions.LiberalDemocracy:
        num = num + (int) ((double) gameState.LiberalizationLevel - 50.0) / 10 + (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Central ? 5 : -5) + (gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? -5 : 5) + (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top ? -5 : 5) + (int) (50.0 - (double) gameState.UnityLevel) / 10;
        break;
      case Factions.NationalLiberal:
        num = num + (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.Central ? -5 : 5) + (gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 5 : -5) + (gameState.activeModificators.ContainsKey(47) || gameState.activeModificators.ContainsKey(48 /*0x30*/) ? -5 : 0) + (int) ((double) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
        {
          Countries? puppetOf = cou.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && cou.Value.puppetType <= Country.PuppetType.EqualState;
        })).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.RelationshipWithPlayer)) - 50.0) / 10 + (int) ((double) gameState.UnityLevel - 50.0) / 10;
        break;
    }
    return num <= 0 ? 1 : 2;
  }

  public static (bool, string) GetBanButtonState(GameState gameState, Factions faction, bool toBan)
  {
    Factions leadingFaction = HighCouncilUtils.GetLeadingFaction(gameState);
    if (toBan && leadingFaction != faction)
    {
      if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0)
        return (false, LanguageManager.inst["faction_window", "cant_ban_doctrine"]);
      if (faction == Factions.SocialPatriot && (leadingFaction == Factions.NeoStalinist || leadingFaction == Factions.NationalLiberal))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoStalinist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)}");
      if (faction == Factions.NeoTrotskyist && (leadingFaction == Factions.Reformist || leadingFaction == Factions.LiberalDemocracy))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
      if (faction == Factions.NeoStalinist && (leadingFaction == Factions.SocialPatriot || leadingFaction == Factions.Conservative || leadingFaction == Factions.NationalLiberal))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Conservative)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)}");
      if (faction == Factions.Conservative && leadingFaction != Factions.LiberalDemocracy && leadingFaction != Factions.NationalLiberal)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)}");
      if (faction == Factions.Moderate && (leadingFaction == Factions.NeoTrotskyist || leadingFaction == Factions.Conservative || leadingFaction == Factions.Reformist))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoTrotskyist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Conservative)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}");
      if (faction == Factions.Reformist && (leadingFaction == Factions.NeoTrotskyist || leadingFaction == Factions.Moderate || leadingFaction == Factions.LiberalDemocracy))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoTrotskyist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Moderate)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
      if (faction == Factions.LiberalDemocracy && (leadingFaction == Factions.NeoTrotskyist || leadingFaction == Factions.Reformist))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoTrotskyist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}");
      if (faction == Factions.NationalLiberal && (leadingFaction == Factions.SocialPatriot || leadingFaction == Factions.Reformist || leadingFaction == Factions.LiberalDemocracy))
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
    }
    else if (!toBan)
    {
      ModificatorState modificatorState;
      if (gameState.activeModificators.TryGetValue(53, out modificatorState))
      {
        if (modificatorState.level == 6)
        {
          if (faction != Factions.SocialPatriot && faction != Factions.NeoStalinist && faction != Factions.NationalLiberal)
            return (false, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var6"]}");
        }
        else if (modificatorState.level == 7 && faction != Factions.Reformist && faction != Factions.LiberalDemocracy && faction != Factions.NationalLiberal)
          return (false, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var7"]}");
      }
      if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0)
        return (false, LanguageManager.inst["faction_window", "cant_ban_doctrine2"]);
      if (faction == Factions.SocialPatriot && leadingFaction != Factions.NeoStalinist && leadingFaction != Factions.NationalLiberal)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoStalinist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)}");
      if (faction == Factions.NeoTrotskyist && leadingFaction != Factions.Reformist && leadingFaction != Factions.LiberalDemocracy)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
      if (faction == Factions.NeoStalinist && leadingFaction != Factions.SocialPatriot && leadingFaction != Factions.Conservative && leadingFaction != Factions.NationalLiberal)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Conservative)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)}");
      if (faction == Factions.Conservative && leadingFaction == Factions.LiberalDemocracy)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
      if (faction == Factions.Moderate && leadingFaction != Factions.NeoTrotskyist && leadingFaction != Factions.Conservative && leadingFaction != Factions.Reformist)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoTrotskyist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Conservative)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}");
      if (faction == Factions.Reformist && leadingFaction != Factions.NeoTrotskyist && leadingFaction != Factions.Moderate && leadingFaction != Factions.LiberalDemocracy)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoTrotskyist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Moderate)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
      if (faction == Factions.LiberalDemocracy && leadingFaction != Factions.NeoTrotskyist && leadingFaction != Factions.Reformist)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NeoTrotskyist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}");
      if (faction == Factions.NationalLiberal && leadingFaction != Factions.SocialPatriot && leadingFaction != Factions.Reformist && leadingFaction != Factions.LiberalDemocracy)
        return (false, $" {LanguageManager.inst["faction_window", "cant_ban_wo_factions"]} {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.Reformist)}, {HighCouncilUtils.GetCurrentFactionName(gameState, Factions.LiberalDemocracy)}");
    }
    else if (leadingFaction == faction)
      return (false, LanguageManager.inst["faction_window", "cant_selfban"]);
    return gameState.activeModificators.ContainsKey(69) ? (true, $"{(toBan ? LanguageManager.inst["faction_window", "ban"] : LanguageManager.inst["faction_window", "unban"])}\n<color=red>{LanguageManager.inst["faction_window", "yakovlev_dem_off"]}</color>") : (true, toBan ? $"{LanguageManager.inst["faction_window", "ban"]} {string.Format(LanguageManager.inst["science_window", "political_points_required"], (object) "50")}." : LanguageManager.inst["faction_window", "unban"] ?? "");
  }

  public static string IntToRoman(int num)
  {
    int[] numArray = new int[13]
    {
      1000,
      900,
      500,
      400,
      100,
      90,
      50,
      40,
      10,
      9,
      5,
      4,
      1
    };
    string[] strArray = new string[13]
    {
      "M",
      "CM",
      "D",
      "CD",
      "C",
      "XC",
      "L",
      "XL",
      "X",
      "IX",
      "V",
      "IV",
      "I"
    };
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < numArray.Length && num > 0; ++index)
    {
      while (num >= numArray[index])
      {
        num -= numArray[index];
        stringBuilder.Append(strArray[index]);
      }
    }
    return stringBuilder.ToString();
  }

  public static void TickHighCouncilUtils(GameState gameState)
  {
    HighCouncilUtils.TickFactions(gameState);
    HighCouncilUtils.TickParties(gameState);
  }

  public static void TickFactions(GameState gameState)
  {
    foreach (KeyValuePair<Factions, FactionState> keyValuePair in gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => fac.Value.isBeingSupported)))
    {
      gameState.parliamentState[keyValuePair.Key] += 10;
      gameState.SpecialServices -= 2f;
      gameState.PoliticalPower -= 50f;
      if ((double) gameState.SpecialServices < 50.0)
        keyValuePair.Value.isBeingSupported = false;
    }
  }

  public static bool GetSummFactionPolitician(GameState gameState, Factions faction, int max)
  {
    Traits needTrate = (Traits) (30 + faction);
    return (double) gameState.parliamentState[faction] + (double) gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains(needTrate))).Sum<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power / 100f)) > (double) max;
  }

  public static float GetSummFactionPoliticianNum(GameState gameState, Factions faction)
  {
    Traits needTrate = (Traits) (30 + faction);
    return (float) gameState.parliamentState[faction] + gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains(needTrate))).Sum<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power / 10f));
  }

  public static Factions GetLargestSummFactionPolitician(GameState gameState)
  {
    return gameState.factionsStates.Select<KeyValuePair<Factions, FactionState>, (Factions, FactionState, float)>((Func<KeyValuePair<Factions, FactionState>, (Factions, FactionState, float)>) (fac => (fac.Key, fac.Value, HighCouncilUtils.GetSummFactionPoliticianNum(gameState, fac.Key)))).OrderByDescending<(Factions, FactionState, float), float>((Func<(Factions, FactionState, float), float>) (fac => fac.Power)).First<(Factions, FactionState, float)>().Item1;
  }

  public static (bool, string) GetSupportButtonState(GameState gameState, Factions faction)
  {
    if (gameState.factionsStates[faction].factionBanState != FactionState.FactionBanState.Legal)
      return (false, LanguageManager.inst["faction_window", "banned_forbidden"]);
    if (gameState.factionsStates[faction].isBeingSupported)
      return (true, LanguageManager.inst["faction_window", "supported"]);
    return (true, $"{LanguageManager.inst["faction_window", "unsupported"]}\n{LanguageManager.inst["faction_window", "evr"]}:\n<color=red>{LanguageManager.inst["faction_window", "spec_power"]} -2\n{LanguageManager.inst["faction_window", "pp"]} -50</color>\n<color=blue>{LanguageManager.inst["faction_window", "fac_change"]} +2.5%</color>\n{LanguageManager.inst["faction_window", "stop"]}");
  }

  public static void ChangeFactionBanState(
    GameState gameState,
    Factions faction,
    FactionState.FactionBanState newState)
  {
    gameState.factionsStates[faction].factionBanState = newState;
    PoliticUtils.ChangeLoyalByFaction(gameState, faction, newState == FactionState.FactionBanState.Legal ? 15f : -30f);
    if (newState == FactionState.FactionBanState.Banned)
    {
      if (gameState.factionsStates[faction].isBeingSupported)
        HighCouncilUtils.ChangeFactionSupportState(gameState, faction, false);
      gameState.PoliticalPower -= 50f;
    }
    if (!gameState.activeModificators.ContainsKey(69))
      return;
    gameState.activeModificators.Remove(69);
    EventManager.inst.ProccessEventImmediately(gameState, 30, true);
  }

  public static void ChangeFactionSupportState(
    GameState gameState,
    Factions faction,
    bool newState)
  {
    gameState.factionsStates[faction].isBeingSupported = newState;
  }
}
