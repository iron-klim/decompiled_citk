using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class GameRules
{
  public Dictionary<WarRegions, WarPhysicalRegionInfo> warRegions = new Dictionary<WarRegions, WarPhysicalRegionInfo>();
  public Dictionary<Traits, int> traitsPrices = new Dictionary<Traits, int>();
  public HashSet<string> statisticValuesWithInvertedColors = new HashSet<string>();
  public Dictionary<string, StatisticValueType> statisticValues = new Dictionary<string, StatisticValueType>();
  public Dictionary<StatisticValueGroup, HashSet<string>> statisticValuesGroups = new Dictionary<StatisticValueGroup, HashSet<string>>();
  public HashSet<string> statisticValuesExcludedFromStatisticWindow = new HashSet<string>();
  public HashSet<Regions> sovietStartedRegions = new HashSet<Regions>();
  public HashSet<Regions> sovietPossibleRegions = new HashSet<Regions>();
  public HashSet<Country.GovernmentType> authoritarian_left = new HashSet<Country.GovernmentType>();
  public HashSet<Country.GovernmentType> authoritarian_right = new HashSet<Country.GovernmentType>();
  public HashSet<Country.GovernmentType> liberal_right = new HashSet<Country.GovernmentType>();
  public HashSet<Country.GovernmentType> liberal_left = new HashSet<Country.GovernmentType>();
  public HashSet<Country.GovernmentType> NATO_Regimes = new HashSet<Country.GovernmentType>();
  public HashSet<Country.GovernmentType> EU_Regimes = new HashSet<Country.GovernmentType>();
  public Dictionary<string, HashSet<Countries>> statisticValuesCountries = new Dictionary<string, HashSet<Countries>>();
  public Dictionary<ExpenseGroup, HashSet<ExpenseType>> expenseGroups = new Dictionary<ExpenseGroup, HashSet<ExpenseType>>();
  public Dictionary<Traits, HashSet<Traits>> traitsMutualExclusion = new Dictionary<Traits, HashSet<Traits>>();
  public Dictionary<Factions, List<Country.GovernmentType>> supportedStateSys = new Dictionary<Factions, List<Country.GovernmentType>>();
  public Dictionary<int, int> leftismOfDoctrines = new Dictionary<int, int>();
  public Dictionary<int, int> authismOfDoctrines = new Dictionary<int, int>();
  public Dictionary<DoctrineType, Dictionary<Factions, DoctrineState>> targetDoctrines = new Dictionary<DoctrineType, Dictionary<Factions, DoctrineState>>();
  public Dictionary<Factions, (byte, byte, byte)> factionsColors = new Dictionary<Factions, (byte, byte, byte)>();
  public Dictionary<Countries, (byte, byte, byte)> countriesColors = new Dictionary<Countries, (byte, byte, byte)>();
  public Dictionary<Country.MilitaryAllianceType, (byte, byte, byte)> militaryAllianceColors = new Dictionary<Country.MilitaryAllianceType, (byte, byte, byte)>();
  public Dictionary<Country.EconomyAllianceType, (byte, byte, byte)> economyAllianceTypeColors = new Dictionary<Country.EconomyAllianceType, (byte, byte, byte)>();
  public Dictionary<Country.GovernmentType, (byte, byte, byte)> governmentTypeTypeColors = new Dictionary<Country.GovernmentType, (byte, byte, byte)>();
  public Dictionary<Country.GovernmentType, GameRules.GovernmentTypeArea> governmentTypeArea = new Dictionary<Country.GovernmentType, GameRules.GovernmentTypeArea>();
  public Dictionary<Country.GovernmentType, (int, int)> governmentTypePoints = new Dictionary<Country.GovernmentType, (int, int)>();

  public class GovernmentTypeArea
  {
    public float topX;
    public float topY;
    public float bottomX;
    public float bottomY;
  }
}
