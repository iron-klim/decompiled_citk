using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(0)]
public class MapMode0 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    if (gameState.countries[country].militaryAlliance != Country.MilitaryAllianceType.None)
      return new (string, string)?((string.Empty, CountryUtils.GetMilitaryAllianceNameForCountry(gameState, country, true)));
    return this.IsWarsawPactCandidate(gameState, country) && this.HasConditionsCompleted(gameState, country) ? new (string, string)?((string.Empty, LanguageManager.inst["diplomacy_country_icons", "alliance_avaliable"])) : new (string, string)?();
  }

  public override MapBorderType GetBorderType(
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules)
  {
    Countries country1 = gameState.regionsStorage[region1];
    Countries country2 = gameState.regionsStorage[region2];
    if (country1 == country2)
      return MapBorderType.None;
    return this.IsPuppetBorder(gameState, country1, country2) ? MapBorderType.Semitransparent : MapBorderType.Opaque;
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[gameState.regionsStorage[region]];
    Country overlordCountry = this.GetOverlordCountry(gameState, country1);
    if (overlordCountry != null)
      return this.GetAllianceColor(gameRules, overlordCountry.militaryAlliance);
    if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
      return this.GetAllianceColor(gameRules, country1.militaryAlliance);
    return this.IsWarsawPactCandidate(gameState, country) && this.HasConditionsCompleted(gameState, country) ? gameRules.countriesColors[Countries.China].FromTupleToColor() : Color.white;
  }

  private bool IsPuppetBorder(GameState gameState, Countries country1, Countries country2)
  {
    Country country3 = gameState.countries[country1];
    Country country4 = gameState.countries[country2];
    Countries? puppetOf1 = country3.puppetOf;
    Countries countries1 = country2;
    Countries? puppetOf2;
    if (!(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue))
    {
      puppetOf2 = country4.puppetOf;
      Countries countries2 = country1;
      if (!(puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue))
      {
        puppetOf2 = country3.puppetOf;
        Countries? puppetOf3 = country4.puppetOf;
        return puppetOf2.GetValueOrDefault() == puppetOf3.GetValueOrDefault() & puppetOf2.HasValue == puppetOf3.HasValue && country3.puppetOf.HasValue && ((country3.puppetType == Country.PuppetType.Occupied ? 1 : (country3.puppetType < Country.PuppetType.PuppetOtherState ? 1 : 0)) & (country4.puppetType == Country.PuppetType.Occupied ? (true ? 1 : 0) : (country4.puppetType < Country.PuppetType.PuppetOtherState ? 1 : 0))) != 0;
      }
    }
    puppetOf2 = country3.puppetOf;
    Countries countries3 = country2;
    Country country5 = puppetOf2.GetValueOrDefault() == countries3 & puppetOf2.HasValue ? country3 : country4;
    return country5.puppetType == Country.PuppetType.Occupied || country5.puppetType < Country.PuppetType.PuppetOtherState;
  }

  private Country GetOverlordCountry(GameState gameState, Country country)
  {
    if (!country.puppetOf.HasValue)
      return (Country) null;
    Country.PuppetType puppetType = country.puppetType;
    int num;
    switch (puppetType)
    {
      case Country.PuppetType.Autonomy:
      case Country.PuppetType.InnerState:
      case Country.PuppetType.EqualState:
        num = 1;
        break;
      default:
        num = puppetType == Country.PuppetType.Occupied ? 1 : 0;
        break;
    }
    return num == 0 ? (Country) null : gameState.countries[country.puppetOf.Value];
  }

  private Color GetAllianceColor(GameRules gameRules, Country.MilitaryAllianceType alliance)
  {
    return gameRules.militaryAllianceColors[alliance].FromTupleToColor();
  }

  private bool IsWarsawPactCandidate(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.USSR];
    Country country2 = gameState.countries[country];
    Country country3 = gameState.countries[gameState.playerCountry];
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Libia,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    };
    return country2.militaryAlliance != Country.MilitaryAllianceType.WarsawPact && country1.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && country != gameState.playerCountry && country2.puppetType > Country.PuppetType.EqualState && (country2.zoneType < Country.ZoneType.Africa || countriesSet.Contains(country)) && country3.militaryAlliance == Country.MilitaryAllianceType.WarsawPact;
  }

  private bool HasConditionsCompleted(GameState gameState, Countries country)
  {
    return this.AddBaseConditions(gameState, country) && this.AddCountrySpecificConditionsWarsawPact(gameState, country);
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

  private bool AddBaseConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if ((double) gameState.PoliticalPower >= 100.0 && gameState.Reserve >= 25 && (double) gameState.Combatability >= 70.0)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry1 = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry1 & puppetOf.HasValue))
      {
        if (country1.puppetOf.HasValue && gameState.countries[country1.puppetOf.Value].puppetOf.HasValue)
        {
          puppetOf = gameState.countries[country1.puppetOf.Value].puppetOf;
          Countries playerCountry2 = gameState.playerCountry;
          if (!(puppetOf.GetValueOrDefault() == playerCountry2 & puppetOf.HasValue))
            goto label_8;
        }
        else
          goto label_8;
      }
      if (!gameState.currentWars.Any<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c => c.Value.secondSideMapCountry == country || c.Value.firstSideMapCountry == country)) && country1.militaryAlliance == Country.MilitaryAllianceType.None && country1.economyAlliance == Country.EconomyAllianceType.COMECON && !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && c.Key != gameState.playerCountry && (double) c.Value.RelationshipWithPlayer <= (double) this.GetNeededRelByDoctrines(gameState))))
        return CountryUtils.ShouldLibVectorBeDisplayed(gameState, country) ? (double) country1.LiberalizationVector < 5.0 : (double) country1.ForeignPolicyVector >= 90.0;
    }
label_8:
    return false;
  }

  private int GetNeededRelByDoctrines(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    AbstractDoctrine.DoctrineBranchType branch = doctrine.branch;
    int number = doctrine.number;
    int neededRelByDoctrines;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          neededRelByDoctrines = 70;
          break;
        }
        goto default;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            neededRelByDoctrines = 60;
            break;
          case 1:
            neededRelByDoctrines = 50;
            break;
          case 2:
            neededRelByDoctrines = 40;
            break;
          default:
            goto label_10;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            neededRelByDoctrines = 80 /*0x50*/;
            break;
          case 1:
            neededRelByDoctrines = 90;
            break;
          default:
            goto label_10;
        }
        break;
      default:
label_10:
        neededRelByDoctrines = 75;
        break;
    }
    return neededRelByDoctrines;
  }
}
