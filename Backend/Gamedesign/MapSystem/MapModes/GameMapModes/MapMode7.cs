using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(7)]
public class MapMode7 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    bool flag = this.CheckDisplayConditions(gameState, country);
    if (gameState.countries[country].hasBase == Country.BasesType.None & flag && this.AddBaseCondition(gameState, country))
      return new (string, string)?((string.Empty, string.Format(LanguageManager.inst["diplomacy_country_icons", "base_avaliable"])));
    return gameState.countries[country].hasBase != Country.BasesType.None ? new (string, string)?((string.Empty, string.Format(LanguageManager.inst["map_left_panel_ui", "military_base"], (object) CountryUtils.GetCountryName(gameState, gameState.countries[country].hasBase == Country.BasesType.American ? Countries.USA : Countries.USSR, true)))) : new (string, string)?();
  }

  public override MapBorderType GetBorderType(
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules)
  {
    Countries key1 = gameState.regionsStorage[region1];
    Countries key2 = gameState.regionsStorage[region2];
    if (key1 == key2)
      return MapBorderType.None;
    Countries? puppetOf1 = gameState.countries[key1].puppetOf;
    Countries countries1 = key2;
    if (!(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue))
    {
      puppetOf1 = gameState.countries[key2].puppetOf;
      Countries countries2 = key1;
      if (!(puppetOf1.GetValueOrDefault() == countries2 & puppetOf1.HasValue))
      {
        puppetOf1 = gameState.countries[key1].puppetOf;
        Countries? puppetOf2 = gameState.countries[key2].puppetOf;
        if (puppetOf1.GetValueOrDefault() == puppetOf2.GetValueOrDefault() & puppetOf1.HasValue == puppetOf2.HasValue && (gameState.countries[key1].puppetType == Country.PuppetType.Occupied && gameState.countries[key2].puppetType == Country.PuppetType.Occupied || gameState.countries[key1].puppetType == Country.PuppetType.Occupied && gameState.countries[key2].puppetType < Country.PuppetType.PuppetOtherState || gameState.countries[key1].puppetType < Country.PuppetType.PuppetOtherState && gameState.countries[key2].puppetType == Country.PuppetType.Occupied || gameState.countries[key1].puppetType < Country.PuppetType.PuppetOtherState && gameState.countries[key2].puppetType < Country.PuppetType.PuppetOtherState))
          return MapBorderType.Semitransparent;
        goto label_8;
      }
    }
    puppetOf1 = gameState.countries[key1].puppetOf;
    Countries countries3 = key2;
    Countries key3 = puppetOf1.GetValueOrDefault() == countries3 & puppetOf1.HasValue ? key1 : key2;
    if (gameState.countries[key3].puppetType == Country.PuppetType.Occupied || gameState.countries[key3].puppetType < Country.PuppetType.PuppetOtherState)
      return MapBorderType.Semitransparent;
label_8:
    return MapBorderType.Opaque;
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    bool flag = this.CheckDisplayConditions(gameState, country);
    if (((gameState.countries[country].hasBase != Country.BasesType.None ? 0 : (this.AddBaseCondition(gameState, country) ? 1 : 0)) & (flag ? 1 : 0)) != 0)
      return gameRules.countriesColors[Countries.China].FromTupleToColor();
    if (gameState.countries[country].hasBase == Country.BasesType.American || country == Countries.USA)
      return gameRules.militaryAllianceColors[Country.MilitaryAllianceType.NATO].FromTupleToColor();
    return gameState.countries[country].hasBase == Country.BasesType.Soviet || CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) ? gameRules.militaryAllianceColors[Country.MilitaryAllianceType.WarsawPact].FromTupleToColor() : Color.white;
  }

  private bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    };
    Country country1 = gameState.countries[country];
    bool flag1 = CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country1);
    bool flag2 = country == Countries.Cuba || country == Countries.Vietnam || country == Countries.Ethiopia || country == Countries.SouthYemen || countriesSet.Contains(country);
    bool flag3 = country1.hasBase == Country.BasesType.Soviet || country1.zoneType == Country.ZoneType.SovietZone;
    return country != gameState.playerCountry && ((!(flag1 | flag2) ? 0 : (country1.puppetType > Country.PuppetType.EqualState ? 1 : 0)) | (flag3 ? 1 : 0)) != 0 && !republicsOfPlayerKeys.Contains(country);
  }

  private bool AddBaseCondition(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (gameState.Reserve >= 25 && (double) gameState.PoliticalPower >= 50.0)
    {
      Countries? puppetOf1 = country1.puppetOf;
      Countries playerCountry1 = gameState.playerCountry;
      if (!(puppetOf1.GetValueOrDefault() == playerCountry1 & puppetOf1.HasValue))
      {
        if (country1.puppetOf.HasValue && gameState.countries[country1.puppetOf.Value].puppetOf.HasValue)
        {
          Countries? puppetOf2 = gameState.countries[country1.puppetOf.Value].puppetOf;
          Countries playerCountry2 = gameState.playerCountry;
          if (!(puppetOf2.GetValueOrDefault() == playerCountry2 & puppetOf2.HasValue))
            goto label_6;
        }
        else
          goto label_6;
      }
      if (country1.militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality && (country1.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance || country1.militaryAlliance == Country.MilitaryAllianceType.None) && gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight && country1.hasBase != Country.BasesType.American)
        return this.AddCountrySpecificConditionsWarsawPact(gameState, country);
    }
label_6:
    return false;
  }

  private bool AddCountrySpecificConditionsWarsawPact(GameState gameState, Countries country)
  {
    if (new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    }.Contains(country) && !gameState.countries[country].isCoupAvailable)
    {
      switch (country)
      {
        case Countries.Ethiopia:
          return gameState.endedWars.ContainsKey(Wars.EthiopianWar);
        case Countries.Somali:
          return gameState.endedWars.ContainsKey(Wars.SomaliWar);
        case Countries.Algeria:
          return gameState.endedWars.ContainsKey(Wars.AlgerianWar);
        case Countries.BurkinaFaso:
          return gameState.date.Year >= 1988;
        case Countries.Angola:
          return gameState.endedWars.ContainsKey(Wars.AngolanWar);
      }
    }
    return true;
  }
}
