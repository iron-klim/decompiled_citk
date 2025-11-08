using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class GameStateHistory
{
  public Dictionary<string, Dictionary<DateTime, float>> valuesStatisticByDates = new Dictionary<string, Dictionary<DateTime, float>>();
  public Dictionary<string, float> lastValuesChange = new Dictionary<string, float>();
  public Dictionary<string, Dictionary<StatisticImpactSourceType, float>> lastValuesChangesSources = new Dictionary<string, Dictionary<StatisticImpactSourceType, float>>();
  public Dictionary<IncomeSource, int> lastIncome = new Dictionary<IncomeSource, int>();
  public Dictionary<IncomeSource, int> lastIncomeChange = new Dictionary<IncomeSource, int>();
  public Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>> lastRelationsValuesChangesSources = new Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>>();
  public Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>> lastDiplomacyVectorValuesChangesSources = new Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>>();
  public Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>> lastLiberalizationVectorValuesChangesSources = new Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>>();
  public Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>> lastSocStabilityValuesChangesSources = new Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>>();
  public Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>> lastEconomStabilityValuesChangesSources = new Dictionary<Countries, Dictionary<StatisticImpactSourceType, float>>();
}
