using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(10)]
public class MapMode10 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    Country country1 = gameState.countries[country];
    int num = country1.trade ? CountryUtils.GetTradeValue(gameState, country) : (country1.underOurSanctions ? -CountryUtils.GetTradeValue(gameState, country) : CountryUtils.GetAllianceTradeValue(gameState, country));
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
    {
      switch (gameState.countries[country].economyAlliance)
      {
        case Country.EconomyAllianceType.COMECON:
        case Country.EconomyAllianceType.AssociativeCOMECON:
          return new (string, string)?((CountryUtils.GetEconomicAllianceNameForCountry(gameState, country), $"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {num}"));
      }
    }
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU && gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU)
      return new (string, string)?((CountryUtils.GetEconomicAllianceNameForCountry(gameState, country), $"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {num}"));
    if (country1.trade && (double) country1.RelationshipWithPlayer < 30.0 && CountryUtils.ShouldRelationsBeDisplayed(gameState, country) && country != Countries.USA && country != Countries.China && country != Countries.France)
      return new (string, string)?((LanguageManager.inst["diplomacy_country_icons", "trade"], $"{string.Format(LanguageManager.inst["diplomacy_country_icons", "trade_break1"], (object) 25)}\n{LanguageManager.inst["diplomacy_country_icons", "trade_break0"]}\n<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {num}"));
    if (country1.trade)
      return new (string, string)?((LanguageManager.inst["diplomacy_country_icons", "trade"], $"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {num}"));
    if (!country1.trade && this.CheckAndGenerateConditions(gameState, country, country1) && !republicsOfPlayerKeys.Contains(country) && (country1.economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance || gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.None))
      return new (string, string)?((LanguageManager.inst["diplomacy_country_icons", "trade_avaliable"], $"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {num}"));
    return !republicsOfPlayerKeys.Contains(country) ? new (string, string)?((string.Empty, $"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {num}")) : new (string, string)?();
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
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
    {
      switch (gameState.countries[country].economyAlliance)
      {
        case Country.EconomyAllianceType.COMECON:
        case Country.EconomyAllianceType.AssociativeCOMECON:
          return republicsOfPlayerKeys.Contains(country) ? gameRules.economyAllianceTypeColors[gameState.countries[gameState.playerCountry].economyAlliance].FromTupleToColor() : gameRules.economyAllianceTypeColors[gameState.countries[country].economyAlliance].FromTupleToColor();
        default:
          if (!republicsOfPlayerKeys.Contains(country))
            break;
          goto case Country.EconomyAllianceType.COMECON;
      }
    }
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU && gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU || republicsOfPlayerKeys.Contains(country))
      return republicsOfPlayerKeys.Contains(country) ? gameRules.economyAllianceTypeColors[gameState.countries[gameState.playerCountry].economyAlliance].FromTupleToColor() : gameRules.economyAllianceTypeColors[gameState.countries[country].economyAlliance].FromTupleToColor();
    if (gameState.countries[country].trade && (double) gameState.countries[country].RelationshipWithPlayer < 30.0 && CountryUtils.ShouldRelationsBeDisplayed(gameState, country) && country != Countries.USA && country != Countries.China && country != Countries.France)
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.LiberalCorporativism].FromTupleToColor();
    if (gameState.countries[country].trade)
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.LeftPragmatism].FromTupleToColor();
    return !gameState.countries[country].trade && this.CheckAndGenerateConditions(gameState, country, gameState.countries[country]) && !republicsOfPlayerKeys.Contains(country) && (gameState.countries[country].economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance || gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.None) ? gameRules.countriesColors[Countries.China].FromTupleToColor() : Color.white;
  }

  private bool CheckAndGenerateConditions(
    GameState gameState,
    Countries country,
    Country countryInfo)
  {
    int tradeValue = CountryUtils.GetTradeValue(gameState, country);
    return this.BuildFirstCondition(gameState, countryInfo, country) && this.BuildSecondCondition(gameState, country, tradeValue, countryInfo) && this.SetZoneSpecificConditions(gameState, country, countryInfo);
  }

  private bool BuildFirstCondition(GameState gameState, Country countryInfo, Countries country)
  {
    return CountryUtils.ShouldLibVectorBeDisplayed(gameState, country) || (double) countryInfo.ForeignPolicyVector >= (double) (100 - gameState.Defcon * 15) || gameState.countries[Countries.USA].militaryAlliance != 0;
  }

  private bool BuildSecondCondition(
    GameState gameState,
    Countries country,
    int tradeValue,
    Country countryInfo)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    int num1;
    if (!CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
    {
      Countries? puppetOf = countryInfo.puppetOf;
      Countries playerCountry1 = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry1 & puppetOf.HasValue))
      {
        if (countryInfo.puppetOf.HasValue && gameState.countries[countryInfo.puppetOf.Value].puppetOf.HasValue)
        {
          puppetOf = gameState.countries[countryInfo.puppetOf.Value].puppetOf;
          Countries playerCountry2 = gameState.playerCountry;
          num1 = puppetOf.GetValueOrDefault() == playerCountry2 & puppetOf.HasValue ? 1 : 0;
        }
        else
          num1 = 0;
      }
      else
        num1 = 1;
    }
    else
      num1 = (double) countryInfo.RelationshipWithPlayer >= 75.0 ? 1 : 0;
    bool flag1 = (double) gameState.PoliticalPower >= (double) (3 * tradeValue) && gameState.Reserve >= 3 * tradeValue;
    bool flag2 = !countryInfo.underOurSanctions;
    bool flag3 = true;
    if (country1.economyAlliance != Country.EconomyAllianceType.None && country1.economyAlliance == countryInfo.economyAlliance)
      flag3 = false;
    else if (country1.economyAlliance != Country.EconomyAllianceType.None && country1.economyAlliance == Country.EconomyAllianceType.COMECON && countryInfo.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
      flag3 = false;
    bool flag4 = !gameState.currentWars.Any<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (war => war.Value.secondSideMapCountry == country || war.Value.firstSideMapCountry == country));
    bool flag5 = country != Countries.France || !gameState.activeModificators.ContainsKey(64 /*0x40*/);
    int num2 = flag1 ? 1 : 0;
    return (num1 & num2 & (flag2 ? 1 : 0) & (flag3 ? 1 : 0) & (flag4 ? 1 : 0) & (flag5 ? 1 : 0)) != 0;
  }

  private bool SetZoneSpecificConditions(
    GameState gameState,
    Countries country,
    Country countryInfo)
  {
    Countries? puppetOf1 = countryInfo.puppetOf;
    Countries countries = Countries.France;
    Country country1;
    if (puppetOf1.GetValueOrDefault() == countries & puppetOf1.HasValue && country != Countries.France && gameState.countries.TryGetValue(Countries.France, out country1))
    {
      Countries? puppetOf2 = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf2.GetValueOrDefault() == playerCountry & puppetOf2.HasValue))
        return gameState.countries[Countries.France].economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance || country1.trade;
    }
    int potentialForCountry = this.GetProductionPotentialForCountry(country);
    int num = potentialForCountry > 0 ? potentialForCountry : this.GetDefaultThreshold(countryInfo.zoneType);
    return (double) StatisticUtils.GetIPI(gameState) >= (double) num;
  }

  private int GetDefaultThreshold(Country.ZoneType zoneType)
  {
    int defaultThreshold;
    switch (zoneType)
    {
      case Country.ZoneType.WestEurope:
      case Country.ZoneType.Oceania:
        defaultThreshold = 7;
        break;
      case Country.ZoneType.EastEurope:
      case Country.ZoneType.SovietZone:
      case Country.ZoneType.NorthAmerica:
        defaultThreshold = 6;
        break;
      case Country.ZoneType.SouthEastAsia:
      case Country.ZoneType.Africa:
        defaultThreshold = 4;
        break;
      case Country.ZoneType.MiddleEast:
      case Country.ZoneType.OtherAsia:
      case Country.ZoneType.SouthAmerica:
        defaultThreshold = 5;
        break;
      default:
        defaultThreshold = 5;
        break;
    }
    return defaultThreshold;
  }

  private int GetProductionPotentialForCountry(Countries country)
  {
    int potentialForCountry;
    switch (country)
    {
      case Countries.USA:
      case Countries.Canada:
        potentialForCountry = 7;
        break;
      case Countries.Japan:
      case Countries.SouthKorea:
      case Countries.Taiwan:
        potentialForCountry = 8;
        break;
      case Countries.Papua:
        potentialForCountry = 4;
        break;
      default:
        potentialForCountry = 0;
        break;
    }
    return potentialForCountry;
  }
}
