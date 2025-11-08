using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class CountryBlockHistory
{
  [JsonProperty]
  public DateTime lastChangeDate = DateTime.MinValue;
  [JsonProperty]
  public Country.MilitaryAllianceType? previousMilitaryAlliance;
  [JsonProperty]
  public Country.EconomyAllianceType? previousEconomicUnion;
  [JsonProperty]
  public Country.MilitaryAllianceType? currentMilitaryAlliance;
  [JsonProperty]
  public Country.EconomyAllianceType? currentEconomicUnion;
}
