using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class RegionsStorage
{
  [JsonProperty]
  private Dictionary<Countries, HashSet<Regions>> countryToRegions;
  [JsonProperty]
  private Dictionary<Regions, Countries> regionToCountry;

  public void ChangeRegionOwnership(Regions region, Countries newCountry)
  {
    int num = (int) this.regionToCountry[region];
    this.countryToRegions[this.regionToCountry[region]].Remove(region);
    this.regionToCountry[region] = newCountry;
    this.countryToRegions[newCountry].Add(region);
  }

  public Countries this[Regions region] => this.regionToCountry[region];

  public IReadOnlyCollection<Regions> this[Countries country]
  {
    get => (IReadOnlyCollection<Regions>) this.countryToRegions[country];
  }
}
