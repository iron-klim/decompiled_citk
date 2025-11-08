using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class StatisticUtils
{
  public static void PrepareStatisticValuesChangesSources(
    GameState gameState,
    GameRules gameRules,
    StatisticImpactSourceType sourceType)
  {
    foreach (KeyValuePair<string, StatisticValueType> statisticValue in gameRules.statisticValues)
    {
      if (!gameState.gameStateHistory.lastValuesChangesSources.ContainsKey(statisticValue.Key))
        gameState.gameStateHistory.lastValuesChangesSources.Add(statisticValue.Key, new Dictionary<StatisticImpactSourceType, float>());
      gameState.gameStateHistory.lastValuesChangesSources[statisticValue.Key][sourceType] = StatisticUtils.GetStatisticValueByItsName(statisticValue.Key, gameState, new Countries?(gameState.playerCountry));
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (!CountryUtils.ShouldRelationsBeDisplayed(gameState, keyValuePair.Key))
      {
        gameState.gameStateHistory.lastRelationsValuesChangesSources.Remove(keyValuePair.Key);
      }
      else
      {
        if (!gameState.gameStateHistory.lastRelationsValuesChangesSources.ContainsKey(keyValuePair.Key))
          gameState.gameStateHistory.lastRelationsValuesChangesSources.Add(keyValuePair.Key, new Dictionary<StatisticImpactSourceType, float>());
        gameState.gameStateHistory.lastRelationsValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.RelationshipWithPlayer;
      }
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, keyValuePair.Key))
      {
        gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources.Remove(keyValuePair.Key);
      }
      else
      {
        if (!gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources.ContainsKey(keyValuePair.Key))
          gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources.Add(keyValuePair.Key, new Dictionary<StatisticImpactSourceType, float>());
        gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.LiberalizationVector;
      }
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (!gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources.ContainsKey(keyValuePair.Key))
        gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources.Add(keyValuePair.Key, new Dictionary<StatisticImpactSourceType, float>());
      gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.ForeignPolicyVector;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (!CountryUtils.ShouldStabilityBeDisplated(gameState, keyValuePair.Key))
      {
        gameState.gameStateHistory.lastSocStabilityValuesChangesSources.Remove(keyValuePair.Key);
        gameState.gameStateHistory.lastEconomStabilityValuesChangesSources.Remove(keyValuePair.Key);
      }
      else
      {
        if (!gameState.gameStateHistory.lastSocStabilityValuesChangesSources.ContainsKey(keyValuePair.Key))
          gameState.gameStateHistory.lastSocStabilityValuesChangesSources.Add(keyValuePair.Key, new Dictionary<StatisticImpactSourceType, float>());
        if (!gameState.gameStateHistory.lastEconomStabilityValuesChangesSources.ContainsKey(keyValuePair.Key))
          gameState.gameStateHistory.lastEconomStabilityValuesChangesSources.Add(keyValuePair.Key, new Dictionary<StatisticImpactSourceType, float>());
        gameState.gameStateHistory.lastSocStabilityValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.SocPolStability;
        gameState.gameStateHistory.lastEconomStabilityValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.EconomicStability;
      }
    }
  }

  public static void WriteStatisticValuesChangesSources(
    GameState gameState,
    GameRules gameRules,
    StatisticImpactSourceType sourceType)
  {
    foreach (KeyValuePair<string, StatisticValueType> statisticValue in gameRules.statisticValues)
      gameState.gameStateHistory.lastValuesChangesSources[statisticValue.Key][sourceType] = StatisticUtils.GetStatisticValueByItsName(statisticValue.Key, gameState, new Countries?(gameState.playerCountry)) - gameState.gameStateHistory.lastValuesChangesSources[statisticValue.Key][sourceType];
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (CountryUtils.ShouldRelationsBeDisplayed(gameState, keyValuePair.Key))
        gameState.gameStateHistory.lastRelationsValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.RelationshipWithPlayer - gameState.gameStateHistory.lastRelationsValuesChangesSources[keyValuePair.Key][sourceType];
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, keyValuePair.Key))
        gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.LiberalizationVector - gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources[keyValuePair.Key][sourceType];
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.ForeignPolicyVector - gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources[keyValuePair.Key][sourceType];
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      if (CountryUtils.ShouldStabilityBeDisplated(gameState, keyValuePair.Key))
      {
        gameState.gameStateHistory.lastSocStabilityValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.SocPolStability - gameState.gameStateHistory.lastSocStabilityValuesChangesSources[keyValuePair.Key][sourceType];
        gameState.gameStateHistory.lastEconomStabilityValuesChangesSources[keyValuePair.Key][sourceType] = keyValuePair.Value.EconomicStability - gameState.gameStateHistory.lastEconomStabilityValuesChangesSources[keyValuePair.Key][sourceType];
      }
    }
  }

  public static string GetStatisticValueDisplayPattern(
    string name,
    GameState gameState,
    GameRules gameRules,
    bool displayChanges)
  {
    if (name == "DEFCON" && !gameState.countries[Countries.USA].activeInGame || name == "ChinaRel" && !gameState.countries[Countries.China].activeInGame)
      return "-";
    return displayChanges ? $"{{0:F1}} ({gameState.gameStateHistory.lastValuesChange[name]:+0.0;-0.0})" : "{0:F1}";
  }

  public static string GetStatisticValueDesc(string name, GameState gameState)
  {
    string format = LanguageManager.inst["statistic_values_descs", name];
    switch (name)
    {
      case "ResearchPoints":
        format = string.Format(format, (object) StatisticUtils.GetStatisticValueByItsName("MilitaryPoints", gameState), (object) StatisticUtils.GetStatisticValueByItsName("PhysicPoints", gameState), (object) StatisticUtils.GetStatisticValueByItsName("CyberneticPoints", gameState), (object) StatisticUtils.GetStatisticValueByItsName("CivilPoints", gameState)).Replace("|", "\n<line-height=65%><sprite name=\"textline\">\n");
        break;
      case "Population":
        StringBuilder stringBuilder1 = new StringBuilder();
        stringBuilder1.AppendLine(format);
        foreach (Countries country in (IEnumerable<Countries>) CountryUtils.GetContributorsToPopulation(gameState).OrderByDescending<Countries, int>((Func<Countries, int>) (c => CountryUtils.GetCountryPopulation(gameState, c))))
        {
          stringBuilder1.AppendLine("<line-height=65%><sprite name=\"textline\">");
          stringBuilder1.AppendLine($"{LanguageManager.inst["country_names", $"{country}_default"]}: {(ValueType) (float) ((double) CountryUtils.GetCountryPopulation(gameState, country) / 10.0): 0.##;0.##}");
        }
        format = stringBuilder1.ToString();
        break;
      case "TotalIncome":
        StringBuilder stringBuilder2 = new StringBuilder();
        foreach (KeyValuePair<IncomeSource, int> keyValuePair in gameState.gameStateHistory.lastIncome)
        {
          stringBuilder2.Append(LanguageManager.inst["income_source_names", keyValuePair.Key.ToString()]);
          stringBuilder2.Append(": ");
          stringBuilder2.Append(keyValuePair.Value.ToString());
          int num = gameState.gameStateHistory.lastIncomeChange.ContainsKey(keyValuePair.Key) ? gameState.gameStateHistory.lastIncomeChange[keyValuePair.Key] : 0;
          string str = num >= 0 ? "#006400" : "#FF0000";
          stringBuilder2.Append($"<color={str}>");
          stringBuilder2.AppendFormat(" ({0:+0;-#})", (object) num);
          stringBuilder2.Append("</color>");
          stringBuilder2.AppendLine();
        }
        format = stringBuilder2.ToString();
        break;
      case "Balance":
        StringBuilder stringBuilder3 = new StringBuilder();
        if (gameState.gameStateHistory.lastValuesChangesSources.ContainsKey(name))
        {
          foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastValuesChangesSources[name])
          {
            if ((double) keyValuePair.Value != 0.0)
            {
              string str = (double) keyValuePair.Value > 0.0 ? "#006400" : "#FF0000";
              stringBuilder3.AppendLine("<line-height=65%><sprite name=\"textline\">");
              stringBuilder3.AppendLine($"{LanguageManager.inst["statistic_impact_source_name", keyValuePair.Key.ToString()]}: <color={str}>{keyValuePair.Value:F1}</color>");
            }
          }
        }
        stringBuilder3.AppendLine("<line-height=65%><sprite name=\"textline\">");
        stringBuilder3.AppendLine(LanguageManager.inst["statistic_values_names", "TotalIncome"]);
        foreach (KeyValuePair<IncomeSource, int> keyValuePair in gameState.gameStateHistory.lastIncome)
        {
          stringBuilder3.AppendLine("<line-height=65%><sprite name=\"textline\">");
          stringBuilder3.Append(LanguageManager.inst["income_source_names", keyValuePair.Key.ToString()]);
          stringBuilder3.Append(": ");
          stringBuilder3.Append(keyValuePair.Value.ToString());
          int num = gameState.gameStateHistory.lastIncomeChange.ContainsKey(keyValuePair.Key) ? gameState.gameStateHistory.lastIncomeChange[keyValuePair.Key] : 0;
          string str = num >= 0 ? "#006400" : "#FF0000";
          stringBuilder3.Append($"<color={str}>");
          stringBuilder3.AppendFormat(" ({0:+0;-#})", (object) num);
          stringBuilder3.Append("</color>");
          stringBuilder3.AppendLine();
        }
        format = $"{format}\n{stringBuilder3.ToString()}";
        break;
      default:
        if (gameState.gameStateHistory.lastValuesChangesSources.ContainsKey(name))
        {
          StringBuilder stringBuilder4 = new StringBuilder();
          foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastValuesChangesSources[name])
          {
            if ((double) keyValuePair.Value != 0.0)
            {
              string str = (double) keyValuePair.Value > 0.0 ? "#006400" : "#FF0000";
              stringBuilder4.AppendLine("<line-height=65%><sprite name=\"textline\">");
              stringBuilder4.AppendLine($"{LanguageManager.inst["statistic_impact_source_name", keyValuePair.Key.ToString()]}: <color={str}>{keyValuePair.Value:F1}</color>");
            }
          }
          format = $"{format}\n{stringBuilder4.ToString()}";
          break;
        }
        break;
    }
    return format;
  }

  public static float GetLastTotalWarControlChange(
    GameState gameState,
    GameRules gameRules,
    Wars war)
  {
    string key = $"WarControl{war}";
    return gameState.gameStateHistory.lastValuesChange.ContainsKey(key) ? gameState.gameStateHistory.lastValuesChange[key] : 0.0f;
  }

  public static float GetLastWarSectorControlChange(
    GameState gameState,
    GameRules gameRules,
    Wars war,
    int sector,
    int side)
  {
    string key = $"WarSectorControl{war}_{sector}_{side}";
    return gameState.gameStateHistory.lastValuesChange.ContainsKey(key) ? gameState.gameStateHistory.lastValuesChange[key] : 0.0f;
  }

  public static float GetLastWarSectorMoraleChange(
    GameState gameState,
    GameRules gameRules,
    Wars war,
    int sector,
    int side)
  {
    string key = $"WarSectorMorale{war}_{sector}_{side}";
    return gameState.gameStateHistory.lastValuesChange.ContainsKey(key) ? gameState.gameStateHistory.lastValuesChange[key] : 0.0f;
  }

  public static float GetLastWarSectorSupplyChange(
    GameState gameState,
    GameRules gameRules,
    Wars war,
    int sector,
    int side)
  {
    string key = $"WarSectorSupply{war}_{sector}_{side}";
    return gameState.gameStateHistory.lastValuesChange.ContainsKey(key) ? gameState.gameStateHistory.lastValuesChange[key] : 0.0f;
  }

  private static void WriteWarsStatisticBeforeTurn(GameState gameState, GameRules gameRules)
  {
    foreach (KeyValuePair<Wars, WarInfo> currentWar in gameState.currentWars)
    {
      string key1 = $"WarControl{currentWar.Key}";
      int totalWarControl = WarsUtils.GetTotalWarControl(gameState, currentWar.Key);
      gameState.gameStateHistory.lastValuesChange.Add(key1, (float) totalWarControl);
      for (int sectorNumber = 0; sectorNumber < currentWar.Value.sectors.Length; ++sectorNumber)
      {
        for (int side = 1; side <= 2; ++side)
        {
          string key2 = $"WarSectorControl{currentWar.Key}_{sectorNumber}_{side}";
          float num1 = currentWar.Value.sectors[sectorNumber].ControlBySide(side);
          gameState.gameStateHistory.lastValuesChange.Add(key2, num1);
          string key3 = $"WarSectorMorale{currentWar.Key}_{sectorNumber}_{side}";
          float num2 = currentWar.Value.sectors[sectorNumber].MoraleBySide(side);
          gameState.gameStateHistory.lastValuesChange.Add(key3, num2);
          string key4 = $"WarSectorSupply{currentWar.Key}_{sectorNumber}_{side}";
          int supplyLevel = WarsUtils.GetRegionSupplyAndDescription(gameState, gameRules, side, currentWar.Key, sectorNumber).supplyLevel;
          gameState.gameStateHistory.lastValuesChange.Add(key4, (float) supplyLevel);
        }
      }
    }
  }

  private static void WriteWarsStatisticAfterTurn(GameState gameState, GameRules gameRules)
  {
    foreach (KeyValuePair<Wars, WarInfo> currentWar in gameState.currentWars)
    {
      string key1 = $"WarControl{currentWar.Key}";
      int totalWarControl = WarsUtils.GetTotalWarControl(gameState, currentWar.Key);
      gameState.gameStateHistory.lastValuesChange[key1] = (float) totalWarControl - gameState.gameStateHistory.lastValuesChange[key1];
      for (int sectorNumber = 0; sectorNumber < currentWar.Value.sectors.Length; ++sectorNumber)
      {
        for (int side = 1; side <= 2; ++side)
        {
          string key2 = $"WarSectorControl{currentWar.Key}_{sectorNumber}_{side}";
          float num1 = currentWar.Value.sectors[sectorNumber].ControlBySide(side);
          gameState.gameStateHistory.lastValuesChange[key2] = num1 - gameState.gameStateHistory.lastValuesChange[key2];
          string key3 = $"WarSectorMorale{currentWar.Key}_{sectorNumber}_{side}";
          float num2 = currentWar.Value.sectors[sectorNumber].MoraleBySide(side);
          gameState.gameStateHistory.lastValuesChange[key3] = num2 - gameState.gameStateHistory.lastValuesChange[key3];
          string key4 = $"WarSectorSupply{currentWar.Key}_{sectorNumber}_{side}";
          int supplyLevel = WarsUtils.GetRegionSupplyAndDescription(gameState, gameRules, side, currentWar.Key, sectorNumber).supplyLevel;
          gameState.gameStateHistory.lastValuesChange[key4] = (float) supplyLevel - gameState.gameStateHistory.lastValuesChange[key4];
        }
      }
    }
  }

  public static void WriteStatisticBeforeTurn(GameState gameState, GameRules gameRules)
  {
    gameState.gameStateHistory.lastValuesChange.Clear();
    foreach (KeyValuePair<string, StatisticValueType> statisticValue in gameRules.statisticValues)
      gameState.gameStateHistory.lastValuesChange.Add(statisticValue.Key, StatisticUtils.GetStatisticValueByItsName(statisticValue.Key, gameState, new Countries?(gameState.playerCountry)));
    StatisticUtils.WriteWarsStatisticBeforeTurn(gameState, gameRules);
  }

  public static void WriteStatisticAfterTurn(GameState gameState, GameRules gameRules)
  {
    foreach (KeyValuePair<string, StatisticValueType> statisticValue in gameRules.statisticValues)
    {
      float statisticValueByItsName = StatisticUtils.GetStatisticValueByItsName(statisticValue.Key, gameState, new Countries?(gameState.playerCountry));
      gameState.gameStateHistory.lastValuesChange[statisticValue.Key] = statisticValueByItsName - gameState.gameStateHistory.lastValuesChange[statisticValue.Key];
    }
    StatisticUtils.WriteWarsStatisticAfterTurn(gameState, gameRules);
    StatisticUtils.WriteHalfYearStatisticIfNecessary(gameState, gameRules);
  }

  private static void WriteHalfYearStatisticIfNecessary(GameState gameState, GameRules gameRules)
  {
    if (gameState.date.Day != 1 || gameState.date.Month != 1 && gameState.date.Month != 7)
      return;
    foreach (KeyValuePair<string, StatisticValueType> statisticValue in gameRules.statisticValues)
    {
      if (statisticValue.Value == StatisticValueType.ZeroToHundred)
      {
        if (!gameState.gameStateHistory.valuesStatisticByDates.ContainsKey(statisticValue.Key))
        {
          Debug.Log((object) $"В valuesStatisticByDates отсутствовал, но был добавлен {statisticValue.Key}. Скорее всего это - ошибка.");
          gameState.gameStateHistory.valuesStatisticByDates.Add(statisticValue.Key, new Dictionary<DateTime, float>());
        }
        gameState.gameStateHistory.valuesStatisticByDates[statisticValue.Key].Add(gameState.date, StatisticUtils.GetStatisticValueByItsName(statisticValue.Key, gameState, new Countries?(gameState.playerCountry)));
      }
      else
      {
        IEnumerable<Countries> source = gameRules.statisticValuesCountries[statisticValue.Key].AsEnumerable<Countries>();
        if (!gameRules.statisticValuesCountries[statisticValue.Key].Contains(gameState.playerCountry))
          source = source.Append<Countries>(gameState.playerCountry);
        foreach (Countries countries in source)
        {
          if (!gameState.gameStateHistory.valuesStatisticByDates.ContainsKey(countries.ToString() + statisticValue.Key))
          {
            Debug.Log((object) $"В valuesStatisticByDates отсутствовал, но был добавлен {countries.ToString()}{statisticValue.Key}. Скорее всего это - ошибка.");
            gameState.gameStateHistory.valuesStatisticByDates.Add(countries.ToString() + statisticValue.Key, new Dictionary<DateTime, float>());
          }
          gameState.gameStateHistory.valuesStatisticByDates[countries.ToString() + statisticValue.Key].Add(gameState.date, StatisticUtils.GetStatisticValueByItsName(statisticValue.Key, gameState, new Countries?(countries)));
        }
      }
    }
  }

  public static float GetIPI(GameState gameState)
  {
    return ((IEnumerable<float>) new float[7]
    {
      gameState.HeavyIndustryEffectiveness,
      gameState.LightIndustryEffectiveness,
      gameState.ArmyIndustryEffectiveness,
      gameState.AgroEffectiveness,
      gameState.ServicesEffectiveness,
      100f - gameState.CorruptionLevel,
      100f - gameState.ForgeryLevel
    }).Average() / 10f;
  }

  public static float GetHDI(GameState gameState)
  {
    double num1 = ((double) StatisticUtils.GetAverageAge(gameState) - 20.0) / 70.0;
    float num2 = (float) (((double) gameState.EducationAccess / 83.0 + (double) gameState.Education / 83.0) / 2.0);
    float num3 = StatisticUtils.GetGDP(GameStateManager.inst.GameRules, gameState) + StatisticUtils.GetStatisticValueByItsName("Balance", gameState);
    float num4 = (float) (((double) Mathf.Log((float) (((double) num3 > 0.0 ? (double) num3 : 4.0) * 10000.0 / ((double) gameState.Population / 10.0)), 2.718f) - 4.599999904632568) / 5.900000095367432);
    double num5 = (double) num2;
    return Mathf.Min(Mathf.Pow((float) (num1 * num5) * num4, 0.33333334f) * 100f, 100f);
  }

  public static float GetAverageAge(GameState gameState)
  {
    return Mathf.Clamp(((IEnumerable<float>) new float[8]
    {
      30f,
      gameState.SelfFulfillment,
      gameState.FirstNeedsGoods,
      gameState.HealthCareAccess,
      gameState.HealthCare,
      gameState.Ecology,
      gameState.OrderLevel,
      gameState.LuxuryGoodsLevel
    }).Average(), 20f, 90f);
  }

  public static float GetForeignAverageAge(GameState gameState, Countries country)
  {
    int year = gameState.date.Year;
    switch (country)
    {
      case Countries.Japan:
        switch (year)
        {
          case 1985:
            return 76.9f;
          case 1986:
            return 77.3f;
          case 1987:
            return 77.6f;
          case 1988:
            return 77.9f;
          case 1989:
            return 78.3f;
          case 1990:
            return 78.5f;
          case 1991:
            return 78.8f;
          case 1992:
            return 79f;
          case 1993:
            return 79.3f;
          case 1994:
            return 79.5f;
          case 1995:
            return 79.6f;
          case 1996:
            return 79.9f;
          case 1997:
            return 80.2f;
          case 1998:
            return 80.3f;
          case 1999:
            return 80.6f;
          case 2000:
            return 81f;
          default:
            return 0.0f;
        }
      case Countries.Sweden:
        switch (year)
        {
          case 1985:
            return 76.1f;
          case 1986:
            return 76.3f;
          case 1987:
            return 76.5f;
          case 1988:
            return 76.7f;
          case 1989:
            return 76.9f;
          case 1990:
            return 77.1f;
          case 1991:
            return 77.3f;
          case 1992:
            return 77.4f;
          case 1993:
            return 77.6f;
          case 1994:
            return 77.8f;
          case 1995:
            return 78f;
          case 1996:
            return 78.2f;
          case 1997:
            return 78.4f;
          case 1998:
            return 78.6f;
          case 1999:
            return 78.8f;
          case 2000:
            return 79f;
          default:
            return 0.0f;
        }
      case Countries.Switzerland:
        switch (year)
        {
          case 1985:
            return 76.2f;
          case 1986:
            return 76.4f;
          case 1987:
            return 76.6f;
          case 1988:
            return 76.9f;
          case 1989:
            return 77.1f;
          case 1990:
            return 77.3f;
          case 1991:
            return 77.5f;
          case 1992:
            return 77.7f;
          case 1993:
            return 77.9f;
          case 1994:
            return 78.1f;
          case 1995:
            return 78.3f;
          case 1996:
            return 78.5f;
          case 1997:
            return 78.7f;
          case 1998:
            return 78.9f;
          case 1999:
            return 79.1f;
          case 2000:
            return 79.4f;
          default:
            return 0.0f;
        }
      case Countries.PostSovietFakeState:
        switch (year)
        {
          case 1985:
            return 68.4f;
          case 1986:
            return 69.6f;
          case 1987:
            return 69.8f;
          case 1988:
            return 69.5f;
          case 1989:
            return 69.5f;
          case 1990:
            return 69.3f;
          case 1991:
            return 67.5f;
          case 1992:
            return 67f;
          case 1993:
            return 66.25f;
          case 1994:
            return 65.75f;
          case 1995:
            return 65.75f;
          case 1996:
            return 66f;
          case 1997:
            return 66.75f;
          case 1998:
            return 67f;
          case 1999:
            return 67f;
          case 2000:
            return 67.5f;
          default:
            return 0.0f;
        }
      case Countries.WorldFakeState:
        switch (year)
        {
          case 1985:
            return 62.2f;
          case 1986:
            return 62.8f;
          case 1987:
            return 63.2f;
          case 1988:
            return 63.3f;
          case 1989:
            return 63.8f;
          case 1990:
            return 64f;
          case 1991:
            return 64.1f;
          case 1992:
            return 64.3f;
          case 1993:
            return 64.4f;
          case 1994:
            return 64.5f;
          case 1995:
            return 64.9f;
          case 1996:
            return 65.1f;
          case 1997:
            return 65.5f;
          case 1998:
            return 65.7f;
          case 1999:
            return 66.1f;
          case 2000:
            return 66.5f;
          default:
            return 0.0f;
        }
      default:
        return 0.0f;
    }
  }

  public static float GetGDP(GameRules gameRules, GameState gameState)
  {
    return ((float) gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (expenseType => expenseType.Value)) - (float) gameRules.expenseGroups[ExpenseGroup.Import].Sum<ExpenseType>((Func<ExpenseType, int>) (expenseType => gameState.expenses[expenseType]))) * (float) ((double) ((IEnumerable<float>) new float[4]
    {
      StatisticUtils.GetIPI(gameState) * 10f,
      gameState.Export,
      gameState.LuxuryGoodsLevel,
      gameState.CompetitivenessLevel
    }).Average() / 100.0 * 0.75);
  }

  public static string GetStringDate(
    DateTime endingDate,
    string color = "#006400",
    bool decision = false,
    bool button = false,
    int num = -1)
  {
    string str = LanguageManager.inst["decisions_window", $"month{endingDate.Month}"] ?? "";
    return num >= 0 ? $"<color={color}>{string.Format(LanguageManager.inst["decisions_window", decision ? "add_decision_until4" : (button ? "add_button_until2" : "mod_active_until2")], (object) LanguageManager.inst["decision_names", $"decision{num}"])}: {endingDate.Day} {str} {endingDate.Year}</color>" : $"<color={color}>{LanguageManager.inst["decisions_window", decision ? "add_decision_until" : (button ? "add_button_until" : "mod_active_until")]}: {endingDate.Day} {str} {endingDate.Year}</color>";
  }

  public static float GetUsGDP(GameState gameState)
  {
    return (float) ((double) gameState.AmericanEconomyLevel * 15.0 + (double) gameState.AmericanArmyLevel * 2.0 + (double) gameState.AmericanPopularHappiness * 2.0) + (float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)
        return true;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c => c.Value.militaryAlliance != Country.MilitaryAllianceType.NATO ? 25 : 100)) + (float) ((gameState.date.Year - 1984) * 17);
  }

  public static float GetFrGDP(GameState gameState)
  {
    return (float) ((gameState.countries[Countries.France].trade ? 15 : 0) + gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.France;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || c.Value.economyAlliance == gameState.countries[Countries.France].economyAlliance;
    })).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.France;
      return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) ? 15 : 30;
    })) + (gameState.date.Year - 1984) * 18);
  }

  public static float GetEnGDP(GameState gameState)
  {
    return (float) ((gameState.countries[Countries.Britain].trade ? 15 : 0) + gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.Britain;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || c.Value.economyAlliance == gameState.countries[Countries.Britain].economyAlliance || c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO;
    })).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c => c.Value.economyAlliance != gameState.countries[Countries.Britain].economyAlliance ? 15 : 30)) + (gameState.date.Year - 1984) * 20);
  }

  public static float GetUsHDI(GameState gameState)
  {
    float num = (float) (((double) ((gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO ? 1 : 0) + (gameState.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.NATO ? 1 : 0) + (gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO ? 1 : 0) + (gameState.countries[Countries.France].economyAlliance == Country.EconomyAllianceType.EU ? 1 : 0) + (gameState.countries[Countries.Britain].economyAlliance == Country.EconomyAllianceType.EU ? 1 : 0) + (gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.None ? 1 : 0) + (gameState.countries[Countries.China].militaryAlliance == Country.MilitaryAllianceType.None ? 1 : 0)) + (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == gameState.countries[Countries.USA].militaryAlliance)) / 5.0 + (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.zoneType != Country.ZoneType.SouthAmerica)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })) / 10.0 + (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.zoneType != Country.ZoneType.WestEurope)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })) / 5.0 + (double) (gameState.date.Year - 1985) / 8.0) / 100.0 + 1.0);
    return Mathf.Clamp((float) (((double) Mathf.Max(gameState.AmericanEconomyLevel, 40f) + (double) Mathf.Max(gameState.AmericanPopularHappiness, 40f)) / 2.0) * num, 0.0f, 100f);
  }

  public static float GetFrHDI(GameState gameState)
  {
    return Mathf.Clamp(50f * (float) (((double) ((gameState.countries[Countries.France].economyAlliance == Country.EconomyAllianceType.EU ? 1 : 0) + (gameState.countries[Countries.Britain].economyAlliance == gameState.countries[Countries.France].economyAlliance ? 5 : 0) + (gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.None ? 5 : 0) + gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.France;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }))) + (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == gameState.countries[Countries.France].economyAlliance)) * 5.0 + (double) (gameState.date.Year - 1984) / 10.0) / 100.0 + 1.0), 0.0f, 100f);
  }

  public static float GetEnHDI(GameState gameState)
  {
    return Mathf.Clamp(50f * (float) (((double) ((gameState.countries[Countries.Britain].militaryAlliance == gameState.countries[Countries.USA].militaryAlliance ? 1 : 0) + (gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.None ? 5 : 0) + (gameState.countries[Countries.China].militaryAlliance == Country.MilitaryAllianceType.None ? 5 : 0)) + (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf1 = c.Value.puppetOf;
      Countries countries1 = Countries.Britain;
      if (!(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue))
      {
        Countries? puppetOf2 = c.Value.puppetOf;
        Countries countries2 = Countries.USA;
        if (!(puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue))
          return false;
      }
      return c.Value.zoneType != Country.ZoneType.WestEurope;
    })) * 1.2000000476837158 + (double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == gameState.countries[Countries.Britain].militaryAlliance && c.Value.zoneType != Country.ZoneType.WestEurope)) * 3.0 + (double) (gameState.date.Year - 1984) / 10.0) / 100.0 + 1.0), 0.0f, 100f);
  }

  public static float GetStatisticValueByItsName(
    string name,
    GameState gameState,
    Countries? country = null,
    bool fabricated = true)
  {
    if (!country.HasValue)
      country = new Countries?(gameState.playerCountry);
    switch (name)
    {
      case "AgroEffectiveness":
        return !(DoctrineUtils.IsPlannedEconomy(gameState) & fabricated) ? gameState.AgroEffectiveness : Mathf.Min(100f, gameState.AgroEffectiveness + gameState.ForgeryLevel);
      case "AmericanArmyLevel":
        return gameState.AmericanArmyLevel;
      case "AmericanEconomyLevel":
        return gameState.AmericanEconomyLevel;
      case "AmericanPopularHappiness":
        return gameState.AmericanPopularHappiness;
      case "ArmyIndustryEffectiveness":
        return !(DoctrineUtils.IsPlannedEconomy(gameState) & fabricated) ? gameState.ArmyIndustryEffectiveness : Mathf.Min(100f, gameState.ArmyIndustryEffectiveness + gameState.ForgeryLevel / 2f);
      case "ArmyLoyalty":
        return gameState.ArmyLoyalty;
      case "ArmyQuantityLevel":
        return gameState.ArmyQuantityLevel;
      case "AverageAge":
        if (country.HasValue)
        {
          Countries? nullable = country;
          Countries playerCountry = gameState.playerCountry;
          if (!(nullable.GetValueOrDefault() == playerCountry & nullable.HasValue))
            return StatisticUtils.GetForeignAverageAge(gameState, country.Value);
        }
        return StatisticUtils.GetAverageAge(gameState);
      case "AverageSubjectLoyalty":
        return CountryUtils.GetAverageSubjectLoyalty(gameState);
      case "Balance":
        return (float) (gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (pair => pair.Value)) - gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (expense => expense.Value)));
      case "ChinaRel":
        return gameState.countries[Countries.China].RelationshipWithPlayer;
      case "CivilPoints":
        return (float) ResearchUtils.GetSciencePointsGeneretedInThisTurn(gameState).civilPoints;
      case "Combatability":
        return gameState.Combatability;
      case "CompetitivenessLevel":
        return gameState.CompetitivenessLevel;
      case "CorruptionLevel":
        return gameState.CorruptionLevel;
      case "CyberneticPoints":
        return (float) ResearchUtils.GetSciencePointsGeneretedInThisTurn(gameState).cyberneticPoints;
      case "DEFCON":
        return (float) gameState.Defcon;
      case "Ecology":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.Ecology + gameState.ForgeryLevel) : gameState.Ecology;
      case "Education":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.Education + gameState.ForgeryLevel) : gameState.Education;
      case "EducationAccess":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.EducationAccess + gameState.ForgeryLevel) : gameState.EducationAccess;
      case "EmploymentLevel":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.EmploymentLevel + gameState.ForgeryLevel) : gameState.EmploymentLevel;
      case "Export":
        return gameState.Export;
      case "FirstNeedsGoods":
        return gameState.FirstNeedsGoods;
      case "ForgeryLevel":
        return gameState.ForgeryLevel;
      case "FranceRel":
        return gameState.countries[Countries.France].RelationshipWithPlayer;
      case "FreedomLevel":
        return gameState.FreedomLevel;
      case "GDP":
        if (country.HasValue)
        {
          Countries? nullable1 = country;
          Countries playerCountry = gameState.playerCountry;
          if (!(nullable1.GetValueOrDefault() == playerCountry & nullable1.HasValue))
          {
            Countries? nullable2 = country;
            Countries countries1 = Countries.USA;
            if (nullable2.GetValueOrDefault() == countries1 & nullable2.HasValue)
              return StatisticUtils.GetUsGDP(gameState);
            nullable2 = country;
            Countries countries2 = Countries.France;
            if (nullable2.GetValueOrDefault() == countries2 & nullable2.HasValue)
              return StatisticUtils.GetFrGDP(gameState);
            nullable2 = country;
            Countries countries3 = Countries.Britain;
            return nullable2.GetValueOrDefault() == countries3 & nullable2.HasValue ? StatisticUtils.GetEnGDP(gameState) : (float) UnityEngine.Random.Range(0, 100);
          }
        }
        return StatisticUtils.GetGDP(GameStateManager.inst.GameRules, gameState);
      case "GDPGrowth":
        if (country.HasValue)
        {
          Countries? nullable = country;
          Countries playerCountry = gameState.playerCountry;
          if (!(nullable.GetValueOrDefault() == playerCountry & nullable.HasValue))
            throw new NotImplementedException();
        }
        string key = country.ToString() + "GDP";
        double statisticValueByItsName = (double) StatisticUtils.GetStatisticValueByItsName("GDP", gameState, country);
        float num1 = gameState.gameStateHistory.valuesStatisticByDates[key].Where<KeyValuePair<DateTime, float>>((Func<KeyValuePair<DateTime, float>, bool>) (pair => pair.Key <= gameState.date.AddYears(-1))).OrderByDescending<KeyValuePair<DateTime, float>, DateTime>((Func<KeyValuePair<DateTime, float>, DateTime>) (pair => pair.Key)).First<KeyValuePair<DateTime, float>>().Value;
        double num2 = (double) num1;
        return (float) ((statisticValueByItsName - num2) / (double) num1 * 100.0);
      case "HDI":
        if (country.HasValue)
        {
          Countries? nullable3 = country;
          Countries playerCountry = gameState.playerCountry;
          if (!(nullable3.GetValueOrDefault() == playerCountry & nullable3.HasValue))
          {
            Countries? nullable4 = country;
            Countries countries4 = Countries.USA;
            if (nullable4.GetValueOrDefault() == countries4 & nullable4.HasValue)
              return StatisticUtils.GetUsHDI(gameState);
            nullable4 = country;
            Countries countries5 = Countries.France;
            if (nullable4.GetValueOrDefault() == countries5 & nullable4.HasValue)
              return StatisticUtils.GetFrHDI(gameState);
            nullable4 = country;
            Countries countries6 = Countries.Britain;
            return nullable4.GetValueOrDefault() == countries6 & nullable4.HasValue ? StatisticUtils.GetEnHDI(gameState) : (float) UnityEngine.Random.Range(0, 100);
          }
        }
        return StatisticUtils.GetHDI(gameState);
      case "HealthCare":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.HealthCare + gameState.ForgeryLevel) : gameState.HealthCare;
      case "HealthCareAccess":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.HealthCareAccess + gameState.ForgeryLevel) : gameState.HealthCareAccess;
      case "HeavyIndustryEffectiveness":
        return !(DoctrineUtils.IsPlannedEconomy(gameState) & fabricated) ? gameState.HeavyIndustryEffectiveness : Mathf.Min(100f, gameState.HeavyIndustryEffectiveness + gameState.ForgeryLevel / 2f);
      case "HousingLevel":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.HousingLevel + gameState.ForgeryLevel) : gameState.HousingLevel;
      case "IPI":
        return StatisticUtils.GetIPI(gameState);
      case "IntelligentsiaLoyalty":
        return gameState.IntelligentsiaLoyalty;
      case "LiberalizationLevel":
        return gameState.LiberalizationLevel;
      case "LightIndustryEffectiveness":
        return !(DoctrineUtils.IsPlannedEconomy(gameState) & fabricated) ? gameState.LightIndustryEffectiveness : Mathf.Min(100f, gameState.LightIndustryEffectiveness + gameState.ForgeryLevel);
      case "LuxuryGoodsLevel":
        return gameState.LuxuryGoodsLevel;
      case "MilitaryPoints":
        return (float) ResearchUtils.GetSciencePointsGeneretedInThisTurn(gameState).militaryPoints;
      case "MilitaryStaffLoyalty":
        return gameState.MilitaryStaffLoyalty;
      case "OrderLevel":
        return !DoctrineUtils.IsPlannedEconomy(gameState) && fabricated ? Mathf.Min(100f, gameState.OrderLevel + gameState.ForgeryLevel) : gameState.OrderLevel;
      case "PhysicPoints":
        return (float) ResearchUtils.GetSciencePointsGeneretedInThisTurn(gameState).physicPoints;
      case "PoliticalPower":
        return gameState.PoliticalPower;
      case "Population":
        return (float) CountryUtils.GetPlayersPopulation(gameState) / 10f;
      case "PriceIndex":
        return gameState.PriceIndex;
      case "RadicalsPower":
        return gameState.RadicalsPower;
      case "ResearchPoints":
        return (float) ResearchUtils.GetSciencePointsGeneretedInThisTurn(gameState).Sum();
      case "Reserve":
        return (float) gameState.Reserve;
      case "SelfFulfillment":
        return gameState.SelfFulfillment;
      case "ServicesEffectiveness":
        return !(DoctrineUtils.IsPlannedEconomy(gameState) & fabricated) ? gameState.ServicesEffectiveness : Mathf.Min(100f, gameState.ServicesEffectiveness + gameState.ForgeryLevel);
      case "SpecialServices":
        return gameState.SpecialServices;
      case "SpecialServicesLoyalty":
        return gameState.SpecialServicesLoyalty;
      case "SpiritualContentment":
        return gameState.SpiritualContentment;
      case "SumOfTradeValues":
        return CountryUtils.GetSumOfTradeValues(gameState);
      case "TotalIncome":
        return (float) gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (pair => pair.Value));
      case "TradeLimit":
        return CountryUtils.GetTradeLimit(gameState);
      case "USARel":
        return gameState.countries[gameState.regionsStorage[Regions.California]].RelationshipWithPlayer;
      case "USSRRel":
        return gameState.countries[Countries.USSR].RelationshipWithPlayer;
      case "UnityLevel":
        return gameState.UnityLevel;
      case "WarheadsQuantity":
        return gameState.WarheadsQuantity;
      default:
        throw new Exception($"Показатель {name} не определен в методе GetStatisticValueByItsName");
    }
  }
}
