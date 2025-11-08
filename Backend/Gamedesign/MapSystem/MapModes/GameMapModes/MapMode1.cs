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

[MapMode(1)]
public class MapMode1 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    Country country2 = gameState.countries[country];
    if (this.IsAllianceAvailable(country1, country2, gameState, country))
      return new (string, string)?(this.GetAvailableAlliancePopup(country2, gameState, country));
    if (country2.economyAlliance == Country.EconomyAllianceType.None)
      return new (string, string)?();
    switch (country2.economyAlliance)
    {
      case Country.EconomyAllianceType.EU:
      case Country.EconomyAllianceType.COMECON:
      case Country.EconomyAllianceType.AssociativeCOMECON:
        return new (string, string)?((CountryUtils.GetEconomicAllianceNameForCountry(gameState, country, true), $"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {CountryUtils.GetAllianceTradeValue(gameState, country)}\n<b>{LanguageManager.inst["icon_desc", "icon67"]} {CountryUtils.GetEconomicAllianceName(gameState, country2.economyAlliance)}:</b> {CountryUtils.GetTradeValueOfEconomyAlliance(gameState, country2.economyAlliance)}"));
      default:
        return new (string, string)?((string.Empty, CountryUtils.GetEconomicAllianceNameForCountry(gameState, country, true)));
    }
  }

  private bool IsAllianceAvailable(
    Country playerCountry,
    Country targetCountry,
    GameState gameState,
    Countries country)
  {
    if (playerCountry.economyAlliance == Country.EconomyAllianceType.COMECON && this.COMECONCondition(gameState, country) && this.HasEconomyAllianceCondition(gameState, country))
      return true;
    return playerCountry.economyAlliance == Country.EconomyAllianceType.EU && this.EUCondition(gameState, country) && this.HasEconomyAllianceCondition(gameState, country);
  }

  private (string desc, string title) GetAvailableAlliancePopup(
    Country targetCountry,
    GameState gameState,
    Countries country)
  {
    return targetCountry.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON ? (string.Empty, LanguageManager.inst["diplomacy_country_icons", "alliance_avaliable"]) : (CountryUtils.GetEconomicAllianceNameForCountry(gameState, country, true), LanguageManager.inst["diplomacy_country_icons", "alliance_avaliable"]);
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

  private Color GetAllianceColor(
    Country couInfo,
    GameRules gameRules,
    Country.EconomyAllianceType alliance)
  {
    return couInfo.economyAlliance != Country.EconomyAllianceType.TiesDisruption ? gameRules.economyAllianceTypeColors[alliance].FromTupleToColor() : gameRules.governmentTypeTypeColors[Country.GovernmentType.RightPopulism].FromTupleToColor();
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[gameState.regionsStorage[region]];
    Country country2 = gameState.countries[gameState.playerCountry];
    Country overlordCountry = this.GetOverlordCountry(gameState, country1);
    if (overlordCountry != null)
      return this.GetAllianceColor(country1, gameRules, overlordCountry.economyAlliance);
    if (this.IsCOMECONColored(country2, country1, gameState, country))
      return this.GetCOMECONColor(country1, gameState, country, gameRules);
    if (this.IsEUColored(country2, country1, gameState, country))
      return gameRules.countriesColors[Countries.France].FromTupleToColor();
    return country1.economyAlliance == Country.EconomyAllianceType.None ? Color.white : this.GetAllianceColor(country1, gameRules, country1.economyAlliance);
  }

  private bool IsCOMECONColored(
    Country player,
    Country currentCountry,
    GameState gameState,
    Countries country)
  {
    return player.economyAlliance == Country.EconomyAllianceType.COMECON && currentCountry.puppetType > Country.PuppetType.EqualState && this.COMECONCondition(gameState, country);
  }

  private Color GetCOMECONColor(
    Country currentCountry,
    GameState gameState,
    Countries country,
    GameRules gameRules)
  {
    if (currentCountry.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && this.HasEconomyAllianceCondition(gameState, country))
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialismNationalSpecific].FromTupleToColor();
    return currentCountry.economyAlliance == Country.EconomyAllianceType.None && this.HasEconomyAllianceCondition(gameState, country) ? gameRules.countriesColors[Countries.China].FromTupleToColor() : this.GetAllianceColor(currentCountry, gameRules, currentCountry.economyAlliance);
  }

  private bool IsEUColored(
    Country player,
    Country currentCountry,
    GameState gameState,
    Countries country)
  {
    return player.economyAlliance == Country.EconomyAllianceType.EU && currentCountry.economyAlliance == Country.EconomyAllianceType.None && this.EUCondition(gameState, country) && this.HasEconomyAllianceCondition(gameState, country);
  }

  private bool COMECONCondition(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.USSR];
    Country country2 = gameState.countries[country];
    Country country3 = gameState.countries[gameState.playerCountry];
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali,
      Countries.Libia
    };
    return country2.economyAlliance != Country.EconomyAllianceType.COMECON && country1.economyAlliance == Country.EconomyAllianceType.COMECON && country != gameState.playerCountry && country2.puppetType > Country.PuppetType.EqualState && (country2.zoneType != Country.ZoneType.Africa || countriesSet.Contains(country)) && country2.zoneType != Country.ZoneType.SouthAmerica && country3.economyAlliance == Country.EconomyAllianceType.COMECON;
  }

  private bool EUCondition(GameState gameState, Countries country)
  {
    HashSet<Country.ZoneType> zoneTypeSet = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.EastEurope,
      Country.ZoneType.WestEurope,
      Country.ZoneType.SovietZone
    };
    return gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU && zoneTypeSet.Contains(gameState.countries[country].zoneType);
  }

  private bool HasEconomyAllianceCondition(GameState gameState, Countries country)
  {
    return gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON ? this.AddBaseConditionsCOMECON(gameState, country) && this.AddCountrySpecificConditionsCOMECON(gameState, country) : gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU && this.AddBaseConditionsEU(gameState, country);
  }

  private bool AddBaseConditionsEU(GameState gameState, Countries country)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType govType = gameState.countries[gameState.playerCountry].governmentType.Value;
    Country countryInfo = gameState.countries[country];
    return (double) gameState.PoliticalPower >= 50.0 && countryInfo.economyAlliance == Country.EconomyAllianceType.None && (double) countryInfo.RelationshipWithPlayer >= 90.0 && !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame || c.Value.economyAlliance != Country.EconomyAllianceType.EU || c.Key == gameState.playerCountry || (double) c.Value.RelationshipWithPlayer > 90.0 || !gameRules.liberal_left.Contains(govType) && !gameRules.liberal_right.Contains(govType))
        return false;
      Countries? puppetOf = countryInfo.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue || (double) countryInfo.ForeignPolicyVector >= 70.0;
    }));
  }

  private bool AddBaseConditionsCOMECON(GameState gameState, Countries country)
  {
    Country country1;
    if (!gameState.countries.TryGetValue(country, out country1))
      return false;
    bool flag1 = gameState.Reserve >= 25 && (double) gameState.PoliticalPower >= 100.0 && (double) country1.ForeignPolicyVector >= 60.0;
    int num;
    if (!((IEnumerable<Countries>) new Countries[5]
    {
      Countries.China,
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative
    }).Contains<Countries>(country))
    {
      Countries? puppetOf1 = country1.puppetOf;
      Countries playerCountry1 = gameState.playerCountry;
      if (!(puppetOf1.GetValueOrDefault() == playerCountry1 & puppetOf1.HasValue))
      {
        if (country1.puppetOf.HasValue && gameState.countries[country1.puppetOf.Value].puppetOf.HasValue)
        {
          Countries? puppetOf2 = gameState.countries[country1.puppetOf.Value].puppetOf;
          Countries playerCountry2 = gameState.playerCountry;
          num = puppetOf2.GetValueOrDefault() == playerCountry2 & puppetOf2.HasValue ? 1 : 0;
          goto label_8;
        }
        num = 0;
        goto label_8;
      }
    }
    num = 1;
label_8:
    bool flag2 = num != 0;
    bool flag3 = country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || !gameState.currentWars.Any<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (war => war.Value.secondSideMapCountry == country || war.Value.firstSideMapCountry == country));
    bool flag4 = country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || country1.trade;
    bool flag5 = true;
    switch (country1.economyAlliance)
    {
      case Country.EconomyAllianceType.EU:
      case Country.EconomyAllianceType.WAFT:
        flag5 = country1.economyAlliance == Country.EconomyAllianceType.None;
        break;
    }
    return flag1 & flag4 & flag2 & flag3 & flag5;
  }

  private bool AddCountrySpecificConditionsCOMECON(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType = gameState.countries[gameState.playerCountry].governmentType.Value;
    if (new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    }.Contains(country) && !gameState.countries[country].isCoupAvailable)
    {
      if (country <= Countries.Somali)
      {
        if (country == Countries.Ethiopia)
          return gameState.endedWars.ContainsKey(Wars.EthiopianWar);
        if (country == Countries.Somali)
          return gameState.endedWars.ContainsKey(Wars.SomaliWar);
      }
      else
      {
        if (country == Countries.Algeria)
          return gameState.endedWars.ContainsKey(Wars.AlgerianWar);
        if (country == Countries.BurkinaFaso)
          return gameState.date.Year >= 1988;
        if (country == Countries.Angola)
          return gameState.endedWars.ContainsKey(Wars.AngolanWar);
      }
    }
    if (country <= Countries.India)
    {
      if (country <= Countries.Finland)
      {
        if (country == Countries.China)
          return this.HandleChinaConditions(gameState, country);
        if (country == Countries.Finland)
        {
          Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
          return (double) StatisticUtils.GetIPI(gameState) > 8.0 && (doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Top || doctrines[DoctrineType.InternationalTreaties].number <= 0) && doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top && doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrines[DoctrineType.COMECON].number == 1;
        }
      }
      else if (country != Countries.Iraq)
      {
        WarEndingInfo warEndingInfo;
        if (country == Countries.India && (!gameState.endedWars.TryGetValue(Wars.KashmirWar, out warEndingInfo) || warEndingInfo.warResultStatus != WarInfo.WarResultStatus.FirstSideWin))
          return !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO));
      }
      else if (gameState.eventsDone.ContainsKey(223))
        return gameState.eventsDone.ContainsKey(224 /*0xE0*/);
    }
    else if (country <= Countries.NorthYemen)
    {
      if (country != Countries.Albania)
      {
        if (country == Countries.NorthYemen && !gameState.countries[Countries.UnitedYemen].activeInGame && gameState.regionsStorage[gameState.regionsStorage[Regions.MainNorthYemen]].Count <= 1)
        {
          WarEndingInfo warEndingInfo;
          return gameState.endedWars.TryGetValue(Wars.YemeniteWar, out warEndingInfo) && warEndingInfo.endingNum != 0 && warEndingInfo.warResultStatus == WarInfo.WarResultStatus.FirstSideWin;
        }
      }
      else if (!gameState.eventsDone.ContainsKey(321))
        return gameState.activeDiplomacyButtons.ContainsKey(138);
    }
    else if (country != Countries.SouthYemen)
    {
      switch (country - 223)
      {
        case Countries.USSR:
          Countries? puppetOf1 = country1.puppetOf;
          Countries playerCountry1 = gameState.playerCountry;
          return puppetOf1.GetValueOrDefault() == playerCountry1 & puppetOf1.HasValue || gameRules.liberal_right.Contains(governmentType);
        case Countries.USA:
          Countries? puppetOf2 = country1.puppetOf;
          Countries playerCountry2 = gameState.playerCountry;
          ModificatorState modificatorState;
          return puppetOf2.GetValueOrDefault() == playerCountry2 & puppetOf2.HasValue || gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1 || gameRules.authoritarian_right.Contains(governmentType);
        case Countries.China:
          Countries? puppetOf3 = country1.puppetOf;
          Countries playerCountry3 = gameState.playerCountry;
          return puppetOf3.GetValueOrDefault() == playerCountry3 & puppetOf3.HasValue || DoctrineUtils.IsPlannedEconomy(gameState) || gameRules.liberal_left.Contains(governmentType) || gameRules.authoritarian_left.Contains(governmentType);
        case Countries.Ukraine:
          Countries? puppetOf4 = country1.puppetOf;
          Countries playerCountry4 = gameState.playerCountry;
          return puppetOf4.GetValueOrDefault() == playerCountry4 & puppetOf4.HasValue || gameRules.liberal_right.Contains(governmentType) || gameRules.authoritarian_right.Contains(governmentType);
      }
    }
    else
    {
      if (gameState.countries[Countries.UnitedYemen].activeInGame || gameState.regionsStorage[gameState.regionsStorage[Regions.MainNorthYemen]].Count > 1)
        return true;
      WarEndingInfo warEndingInfo;
      return gameState.endedWars.TryGetValue(Wars.YemeniteWar, out warEndingInfo) && warEndingInfo.endingNum != 0 && warEndingInfo.warResultStatus == WarInfo.WarResultStatus.SecondSideWin;
    }
    return true;
  }

  private bool HandleChinaConditions(GameState gameState, Countries country)
  {
    Country country1;
    if (!gameState.countries.TryGetValue(country, out country1) || !gameState.activeDiplomacyButtons.ContainsKey(60))
      return false;
    switch (country1.economyAlliance)
    {
      case Country.EconomyAllianceType.COMECON:
      case Country.EconomyAllianceType.AssociativeCOMECON:
        return !gameState.countries.Values.Any<Country>((Func<Country, bool>) (c => c.activeInGame && c.militaryAlliance == Country.MilitaryAllianceType.NATO));
      default:
        EventCompletionState eventCompletionState1;
        if (gameState.eventsDone.TryGetValue(279, out eventCompletionState1))
          return this.HandleChinaEvent279(gameState, eventCompletionState1.variantOfChoice.Value);
        EventCompletionState eventCompletionState2;
        if (gameState.eventsDone.TryGetValue(281, out eventCompletionState2))
          return this.HandleChinaEvent281(gameState, eventCompletionState2.variantOfChoice.Value);
        WarEndingInfo warResult;
        return gameState.endedWars.TryGetValue(Wars.ChineseWar, out warResult) ? this.HandleChinaWarResult(gameState, warResult) : gameState.date.Year >= 1993;
    }
  }

  private bool HandleChinaEvent279(GameState gameState, int variant)
  {
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    switch (variant)
    {
      case 0:
        return (DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState)) && doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Top && doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight;
      case 1:
        return (double) StatisticUtils.GetIPI(gameState) >= 8.0 && doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Top && doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Bottom && !DoctrineUtils.IsPlannedEconomy(gameState);
      case 2:
        return !DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsTransisitionalEconomy(gameState) && doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrines[DoctrineType.COMECON].number == 1 && doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight;
      default:
        return false;
    }
  }

  private bool HandleChinaEvent281(GameState gameState, int variant)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType = gameState.countries[gameState.playerCountry].governmentType.Value;
    switch (variant)
    {
      case 0:
        return gameRules.liberal_left.Contains(governmentType) || gameRules.authoritarian_left.Contains(governmentType);
      case 1:
        return gameRules.liberal_left.Contains(governmentType) || gameRules.liberal_right.Contains(governmentType);
      case 2:
        return gameRules.liberal_right.Contains(governmentType) || gameRules.authoritarian_right.Contains(governmentType);
      default:
        return false;
    }
  }

  private bool HandleChinaWarResult(GameState gameState, WarEndingInfo warResult)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType = gameState.countries[gameState.playerCountry].governmentType.Value;
    if (warResult.warResultStatus == WarInfo.WarResultStatus.SecondSideWin)
    {
      bool flag = gameRules.authoritarian_left.Contains(governmentType) || gameRules.authoritarian_right.Contains(governmentType);
      return (double) StatisticUtils.GetIPI(gameState) >= 8.0 & flag;
    }
    return warResult.warResultStatus == WarInfo.WarResultStatus.FirstSideWin && warResult.endingNum == 1 && !CountryUtils.PuppetList(gameState, Countries.China, Country.PuppetType.PuppetOtherState).Any<Countries>();
  }
}
