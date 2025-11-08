using Backend.Gamedesign.DiplomacyButtonsSystem.Utils;
using Backend.Gamedesign.DiplomacyIconsSystem.Utils;
using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.GovernmentTypeSystem.Utils;
using Backend.Gamedesign.TechnologiesSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class CountryUtils
{
  public static void UpdateLeaderChangeHistory(GameState gameState)
  {
    foreach (KeyValuePair<Countries, Country> country1 in gameState.countries)
    {
      if (country1.Value.activeInGame && country1.Value.leaderType != Country.LeaderType.None)
      {
        Country.LeaderType? nullable1;
        if (!country1.Value.lastLeader.HasValue)
        {
          Country country2 = country1.Value;
          country1.Value.previousLeader = nullable1 = new Country.LeaderType?(country1.Value.leaderType);
          Country.LeaderType? nullable2 = nullable1;
          country2.lastLeader = nullable2;
          country1.Value.leaderChangeDate = new DateTime?();
        }
        nullable1 = country1.Value.lastLeader;
        Country.LeaderType leaderType = country1.Value.leaderType;
        if (!(nullable1.GetValueOrDefault() == leaderType & nullable1.HasValue))
        {
          country1.Value.previousLeader = country1.Value.lastLeader;
          country1.Value.lastLeader = new Country.LeaderType?(country1.Value.leaderType);
          country1.Value.leaderChangeDate = new DateTime?(gameState.date);
        }
      }
    }
  }

  public static int GetPlayersPopulation(GameState gameState)
  {
    return CountryUtils.GetContributorsToPopulation(gameState).Sum<Countries>((Func<Countries, int>) (c => CountryUtils.GetCountryPopulation(gameState, c)));
  }

  public static IEnumerable<Countries> GetContributorsToPopulation(GameState gameState)
  {
    return CountryUtils.GetRepublicsOfPlayerKeys(gameState).Append<Countries>(gameState.playerCountry).Distinct<Countries>().Where<Countries>((Func<Countries, bool>) (c => CountryUtils.GetCountryPopulation(gameState, c) > 0));
  }

  public static int GetCountryPopulation(GameState gameState, Countries country)
  {
    return (int) gameState.regionsStorage[country].Sum<Regions>((Func<Regions, float>) (region => gameState.regions[region].population));
  }

  public static void TransferRegion(
    GameState gameState,
    Regions region,
    Countries newCountry,
    bool deleteCountryIfNoRegions = true)
  {
    Countries country = gameState.regionsStorage[region];
    if (country == newCountry)
      return;
    gameState.regionsStorage.ChangeRegionOwnership(region, newCountry);
    if (!deleteCountryIfNoRegions || gameState.regionsStorage[country].Any<Regions>())
      return;
    CountryUtils.DeleteCountry(gameState, country);
  }

  public static void UpdateCountriesBlockHistory(GameState gameState, GameRules gameRules)
  {
    Country.MilitaryAllianceType? nullable1;
    Country.EconomyAllianceType? nullable2;
    foreach (KeyValuePair<Countries, Country> country in gameState.countries)
    {
      if (country.Value.activeInGame)
      {
        if (!gameState.countriesBlocksHistory.ContainsKey(country.Key))
        {
          gameState.countriesBlocksHistory[country.Key] = new CountryBlockHistory();
          gameState.countriesBlocksHistory[country.Key].lastChangeDate = gameState.date;
          CountryBlockHistory countryBlockHistory1 = gameState.countriesBlocksHistory[country.Key];
          gameState.countriesBlocksHistory[country.Key].currentMilitaryAlliance = nullable1 = new Country.MilitaryAllianceType?(country.Value.militaryAlliance);
          Country.MilitaryAllianceType? nullable3 = nullable1;
          countryBlockHistory1.previousMilitaryAlliance = nullable3;
          CountryBlockHistory countryBlockHistory2 = gameState.countriesBlocksHistory[country.Key];
          gameState.countriesBlocksHistory[country.Key].currentEconomicUnion = nullable2 = new Country.EconomyAllianceType?(country.Value.economyAlliance);
          Country.EconomyAllianceType? nullable4 = nullable2;
          countryBlockHistory2.previousEconomicUnion = nullable4;
        }
        else
        {
          nullable1 = gameState.countriesBlocksHistory[country.Key].currentMilitaryAlliance;
          Country.MilitaryAllianceType militaryAlliance = country.Value.militaryAlliance;
          if (nullable1.GetValueOrDefault() == militaryAlliance & nullable1.HasValue)
          {
            nullable2 = gameState.countriesBlocksHistory[country.Key].currentEconomicUnion;
            Country.EconomyAllianceType economyAlliance = country.Value.economyAlliance;
            if (nullable2.GetValueOrDefault() == economyAlliance & nullable2.HasValue)
              continue;
          }
          gameState.countriesBlocksHistory[country.Key].lastChangeDate = gameState.date;
          gameState.countriesBlocksHistory[country.Key].previousMilitaryAlliance = gameState.countriesBlocksHistory[country.Key].currentMilitaryAlliance;
          gameState.countriesBlocksHistory[country.Key].previousEconomicUnion = gameState.countriesBlocksHistory[country.Key].currentEconomicUnion;
          gameState.countriesBlocksHistory[country.Key].currentMilitaryAlliance = new Country.MilitaryAllianceType?(country.Value.militaryAlliance);
          gameState.countriesBlocksHistory[country.Key].currentEconomicUnion = new Country.EconomyAllianceType?(country.Value.economyAlliance);
        }
      }
    }
  }

  public static float GetAverageSubjectLoyalty(GameState gameState)
  {
    return gameState.countries.Values.Where<Country>((Func<Country, bool>) (country =>
    {
      if (country.activeInGame)
      {
        Countries? puppetOf = country.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
          return country.puppetType < Country.PuppetType.PuppetOtherState;
      }
      return false;
    })).Average<Country>((Func<Country, float>) (country => country.RelationshipWithPlayer));
  }

  public static (string description, string header) GetEconomyAllianceDescriptionForLink(
    GameState gameState,
    Country.EconomyAllianceType econType)
  {
    if (econType == Country.EconomyAllianceType.AssociativeCOMECON)
      econType = Country.EconomyAllianceType.COMECON;
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "economyAllianceName"]}: </b>{CountryUtils.GetEconomicAllianceName(gameState, econType, true)}");
    List<string> economicAlliance1 = CountryUtils.GetCountriesInEconomicAlliance(gameState, econType);
    string str1 = string.Join(", ", (IEnumerable<string>) economicAlliance1);
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["flag_desc", "flag_alliance"]} {CountryUtils.GetEconomicAllianceName(gameState, econType)}</b>: {economicAlliance1.Count}");
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "members"]} {CountryUtils.GetEconomicAllianceName(gameState, econType)}:</b> {str1}");
    if (econType == Country.EconomyAllianceType.COMECON && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON)))
    {
      List<string> economicAlliance2 = CountryUtils.GetCountriesInEconomicAlliance(gameState, Country.EconomyAllianceType.AssociativeCOMECON);
      string str2 = string.Join(", ", (IEnumerable<string>) economicAlliance2);
      stringBuilder.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "partner_count"]} {CountryUtils.GetEconomicAllianceName(gameState, econType)}</b>: {economicAlliance2.Count}");
      stringBuilder.AppendLine($"<b>{CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.AssociativeCOMECON, true)}:</b> {str2}");
    }
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["icon_desc", "icon67"]} {CountryUtils.GetEconomicAllianceName(gameState, econType)}:</b> {CountryUtils.GetTradeValueOfEconomyAlliance(gameState, econType)}");
    return (stringBuilder.ToString(), CountryUtils.GetEconomicAllianceName(gameState, econType, true));
  }

  public static (string description, string header) GetMilitaryAllianceDescriptionForLink(
    GameState gameState,
    Country.MilitaryAllianceType milType)
  {
    if (milType == Country.MilitaryAllianceType.PartnershipNATO)
      milType = Country.MilitaryAllianceType.NATO;
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "militaryAllianceName"]}: </b>{CountryUtils.GetMilitaryAllianceName(gameState, milType, true)}");
    string str1 = string.Join(", ", (IEnumerable<string>) CountryUtils.GetCountriesInMilitaryAlliance(gameState, milType));
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["flag_desc", "flag_alliance"]} {CountryUtils.GetMilitaryAllianceName(gameState, milType)}</b>: {CountryUtils.GetNumberOfCountriesInMilitaryAlliance(gameState, milType)}");
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "members"]} {CountryUtils.GetMilitaryAllianceName(gameState, milType)}:</b> {str1}");
    if (milType == Country.MilitaryAllianceType.NATO && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)))
    {
      string str2 = string.Join(", ", (IEnumerable<string>) CountryUtils.GetCountriesInMilitaryAlliance(gameState, Country.MilitaryAllianceType.PartnershipNATO));
      stringBuilder.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "partner_count"]} {CountryUtils.GetMilitaryAllianceName(gameState, milType)}</b>: {CountryUtils.GetNumberOfCountriesInMilitaryAlliance(gameState, Country.MilitaryAllianceType.PartnershipNATO)}");
      stringBuilder.AppendLine($"<b>{CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.PartnershipNATO, true)}:</b> {str2}");
    }
    return (stringBuilder.ToString(), CountryUtils.GetMilitaryAllianceName(gameState, milType, true));
  }

  public static (string description, string header) GetCountryDescriptionForLink(
    GameState gameState,
    Countries country)
  {
    Country country1 = gameState.countries[country];
    StringBuilder stringBuilder1 = new StringBuilder();
    stringBuilder1.AppendLine($"<b>{LanguageManager.inst["flag_desc", "flag_name"]}: </b>{CountryUtils.GetCountryName(gameState, country)}");
    if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country) && country != gameState.playerCountry)
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type4"]}: </b>{country1.RelationshipWithPlayer}");
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country) && country != gameState.playerCountry)
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type6"]}: </b>{country1.LiberalizationVector}");
    else if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country) && country != gameState.playerCountry)
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type5"]}: </b>{country1.ForeignPolicyVector}");
    if (country == gameState.playerCountry)
    {
      int num = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
      {
        if (cou.Value.activeInGame)
        {
          Countries? puppetOf = cou.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
            return cou.Value.puppetType < Country.PuppetType.PuppetOtherState;
        }
        return false;
      }));
      if (num > 0)
        stringBuilder1.AppendLine($"<b>{LanguageManager.inst["flag_desc", "flag_subjects"]}</b>: {num}.");
    }
    if (country1.economyAlliance != Country.EconomyAllianceType.None)
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type1"]}: </b>{CountryUtils.GetEconomicAllianceNameForCountry(gameState, country)}");
    if (country1.militaryAlliance != Country.MilitaryAllianceType.None)
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type0"]}: </b>{CountryUtils.GetMilitaryAllianceNameForCountry(gameState, country)}");
    if (country1.leaderType != Country.LeaderType.None)
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["leader_type_name", "Icon_name"]}: </b>{LanguageManager.inst["leader_type_name", $"{country1.leaderType}"]}");
    if (country1.hasBase != Country.BasesType.None)
    {
      string str = country1.hasBase == Country.BasesType.American ? CountryUtils.GetCountryName(gameState, Countries.USA, true) : CountryUtils.GetCountryName(gameState, Countries.USSR, true);
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type7"]}: </b>{string.Format(LanguageManager.inst["map_left_panel_ui", "military_base"], (object) str)}");
    }
    stringBuilder1.AppendLine($"<b>{LanguageManager.inst["flag_desc", "flag_rulingPartyName"]}</b>: {CountryUtils.GetPartyName(gameState, country, country1.rulingPartyName).Item2}");
    stringBuilder1.AppendLine($"<b>{LanguageManager.inst["flag_desc", "flag_governmentType"]}</b>: {LanguageManager.inst["government_type", $"{country1.governmentType}"]}");
    if (country1.puppetOf.HasValue)
    {
      StringBuilder stringBuilder2 = stringBuilder1;
      string str1 = LanguageManager.inst["map_type_name", "type2"];
      string format = LanguageManager.inst["puppet_type_name", $"{country1.puppetType}"];
      GameState gameState1 = gameState;
      int country2 = (int) country1.puppetOf.Value;
      Countries? puppetOf = country1.puppetOf;
      Countries countries1 = Countries.USA;
      int num;
      if (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue))
      {
        puppetOf = country1.puppetOf;
        Countries countries2 = Countries.USSR;
        if (!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue))
        {
          num = 0;
          goto label_22;
        }
      }
      num = 1;
label_22:
      string countryName = CountryUtils.GetCountryName(gameState1, (Countries) country2, num != 0);
      string str2 = string.Format(format, (object) countryName);
      string str3 = $"<b>{str1}</b>: {str2}";
      stringBuilder2.AppendLine(str3);
    }
    if (country1.economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance)
    {
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade"]}: </b>{LanguageManager.inst["diplomacy_country_icons", (country1.trade ? "yes" : "no") ?? ""]}");
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {CountryUtils.GetTradeValue(gameState, country)}");
      stringBuilder1.AppendLine($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_volume"]}:</b> {CountryUtils.GetSumOfTradeValues(gameState)}");
    }
    return (stringBuilder1.ToString(), CountryUtils.GetCountryName(gameState, country));
  }

  public static float GetCollapsePoints(GameState gameState)
  {
    HashSet<Regions> regionsOfCountry = CountryUtils.GetRegionsOfCountry(gameState, Countries.USSR);
    HashSet<Regions> second = new HashSet<Regions>()
    {
      Regions.MainPoland,
      Regions.MainRussia,
      Regions.Manchuria,
      Regions.MainUkraine,
      Regions.MainBelorussia,
      Regions.MainMoldavia,
      Regions.MainLitva,
      Regions.MainLatvia,
      Regions.MainEstonia,
      Regions.MainAzerbaijan,
      Regions.MainArmenia,
      Regions.MainGeorgia,
      Regions.MainUzbekistan,
      Regions.MainKyrgizia,
      Regions.MainTurkmenia,
      Regions.MainKasakhstan,
      Regions.TajikAfghanistan,
      Regions.MainMongolia,
      Regions.Finland
    };
    float collapsePoints = (float) regionsOfCountry.Intersect<Regions>((IEnumerable<Regions>) second).Count<Regions>();
    foreach (Regions regions in regionsOfCountry)
    {
      if (!second.Contains(regions))
        collapsePoints += 0.1f;
    }
    return collapsePoints;
  }

  public static bool IsCountryCollapse(GameState gameState)
  {
    return (double) CountryUtils.GetCollapsePoints(gameState) < 5.0;
  }

  private static List<string> GetCountriesInEconomicAlliance(
    GameState gameState,
    Country.EconomyAllianceType econType)
  {
    List<string> economicAlliance = new List<string>();
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == econType)))
    {
      bool letters = CountryUtils.GetCountryName(gameState, keyValuePair.Key).Split(new char[1]
      {
        ' '
      }, StringSplitOptions.RemoveEmptyEntries).Length > 2;
      economicAlliance.Add(CountryUtils.GetCountryName(gameState, keyValuePair.Key, letters));
    }
    return economicAlliance;
  }

  private static List<string> GetCountriesInMilitaryAlliance(
    GameState gameState,
    Country.MilitaryAllianceType milType)
  {
    List<string> militaryAlliance = new List<string>();
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == milType)))
    {
      bool letters = CountryUtils.GetCountryName(gameState, keyValuePair.Key).Split(new char[1]
      {
        ' '
      }, StringSplitOptions.RemoveEmptyEntries).Length > 2;
      militaryAlliance.Add(CountryUtils.GetCountryName(gameState, keyValuePair.Key, letters));
    }
    return militaryAlliance;
  }

  public static string GetRelationsDescription(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    bool flag = false;
    Country country1 = gameState.countries[country];
    if (country1.puppetType == Country.PuppetType.Occupied)
    {
      textFormatter2.AddText(CountryUtils.HandleDecsriptionOccopationForRelations(gameState, country).Item2);
    }
    else
    {
      (int, string) valueTuple1 = CountryUtils.HandleStandartUpperThresholdForRelations(gameState, country);
      (int, string) valueTuple2 = CountryUtils.HandleUpperThresholdForRelationsByCountry(gameState, country);
      (int, string) valueTuple3 = CountryUtils.HandleStandartLowerThresholdForRelations(gameState, country);
      (int, string) valueTuple4 = CountryUtils.HandleLowerThresholdForRelationsByCountry(gameState, country);
      if (CountryUtils.GetUpperThreshold(valueTuple1, valueTuple2).Item1 >= 0)
        textFormatter2.AddText(CountryUtils.GetUpperThreshold(valueTuple1, valueTuple2).Item2, "#FF0000", notNeedLine: true);
      if (CountryUtils.GetLowerThreshold(valueTuple3, valueTuple4).Item1 >= 0)
        textFormatter2.AddText(CountryUtils.GetLowerThreshold(valueTuple3, valueTuple4).Item2, "#006400", notNeedLine: true);
    }
    if (gameState.gameStateHistory.lastRelationsValuesChangesSources.ContainsKey(country))
    {
      foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastRelationsValuesChangesSources[country])
      {
        if ((double) keyValuePair.Value != 0.0)
        {
          flag = true;
          textFormatter1.AddText($"{LanguageManager.inst["statistic_impact_source_name", keyValuePair.Key.ToString()]}: {keyValuePair.Value:+0.##;-0.##}", Math.Sign(keyValuePair.Value) == -1 ? "#FF0000" : "#006400");
        }
      }
    }
    string str = string.Empty;
    if (CountryUtils.IsBotCountryMultyParty(country1) && country != Countries.USA && country != Countries.California && country != Countries.NeoUSA && country != Countries.China && country != Countries.USSR && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) && country != Countries.India && country != Countries.Japan && country != Countries.SouthKorea)
      str = $"{str}\n<b>{LanguageManager.inst["icon_desc", "icon68"]}:</b> {CountryUtils.GetStringElectionDate(gameState, country)}\n";
    string relationsDescription;
    if (flag)
      relationsDescription = $"{str}{textFormatter2.Finalize()}<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n{textFormatter1.FinalizeInColor()}";
    else
      relationsDescription = $"{str}{textFormatter2.Finalize()}<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n<color=red>{LanguageManager.inst["icon_desc", "icon26"]}.</color>";
    List<int> additionalValues = gameState.countries[country].additionalValues;
    if ((additionalValues != null ? (additionalValues.Any<int>() ? 1 : 0) : 0) != 0)
      relationsDescription = $"{relationsDescription}\n{CountryUtils.GetCountryAdditionalDescription(gameState, country)}";
    return relationsDescription;
  }

  private static string GetCountryAdditionalDescription(GameState gameState, Countries country)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["country_additionalDescription", "influenceOfPowers"]}:</color>");
    for (int index = 0; index < gameState.countries[country].additionalValues.Count; ++index)
    {
      if (LanguageManager.inst.CheckItemAvailabilityInCategory("country_additionalDescription", $"{country}{index}"))
        stringBuilder.AppendLine($"<b>{LanguageManager.inst["country_additionalDescription", $"{country}{index}"]}: {gameState.countries[country].additionalValues[index]}</b>");
    }
    return stringBuilder.ToString();
  }

  public static string GetLibVectorDescription(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    bool flag = false;
    Country country1 = gameState.countries[country];
    (int, string) tuple1 = CountryUtils.HandleLowerThresholdForLiberalizationByCountry(gameState, country);
    (int, string) tuple2 = CountryUtils.HandleUpperThresholdForLiberalizationByCountry(gameState, country);
    if (tuple1.Item1 >= 0)
      textFormatter2.AddText(tuple1.Item2, notNeedLine: true);
    if (tuple2.Item1 >= 0)
      textFormatter2.AddText(tuple2.Item2, notNeedLine: true);
    if (gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources.ContainsKey(country))
    {
      foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources[country])
      {
        if ((double) keyValuePair.Value != 0.0)
        {
          flag = true;
          textFormatter1.AddText($"{LanguageManager.inst["statistic_impact_source_name", keyValuePair.Key.ToString()]}: {keyValuePair.Value:+0.##;-0.##}", Math.Sign(keyValuePair.Value) == -1 ? "#FF0000" : "#006400");
        }
      }
    }
    return flag ? $"{textFormatter2.Finalize()}<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n{textFormatter1.FinalizeInColor()}" : $"{textFormatter2.Finalize()}<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n<color=red>{LanguageManager.inst["icon_desc", "icon26"]}.</color>";
  }

  public static string GetDiplomacyVectorDescription(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    bool flag = false;
    Country country1 = gameState.countries[country];
    textFormatter2.AddText(CountryUtils.HandleDecsroptionDipVectorPuppet(gameState, country).Item2);
    CountryUtils.AddAllianceJoinDescription(gameState, textFormatter2, country, country1);
    (int, string) valueTuple1 = CountryUtils.HandleUpperThresholdForDipVectorByUSPresident(gameState, country);
    (int, string) valueTuple2 = CountryUtils.HandleStandartUpperThresholdForDipVector(gameState, country);
    (int, string) valueTuple3 = CountryUtils.HandleUpperThresholdForDipVectorByCountry(gameState, country);
    (int, string) valueTuple4 = CountryUtils.HandleStandartLowerThresholdForDipVector(gameState, country);
    (int, string) valueTuple5 = CountryUtils.HandleLowerThresholdForDipVectorByCountry(gameState, country);
    if (CountryUtils.GetUpperThreshold(valueTuple1, valueTuple2, valueTuple3).Item1 >= 0)
      textFormatter2.AddText(CountryUtils.GetUpperThreshold(valueTuple1, valueTuple2, valueTuple3).Item2, "#FF0000", notNeedLine: true);
    if (CountryUtils.GetLowerThreshold(valueTuple4, valueTuple5).Item1 >= 0)
      textFormatter2.AddText(CountryUtils.GetLowerThreshold(valueTuple4, valueTuple5).Item2, "#006400", notNeedLine: true);
    if (gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources.ContainsKey(country))
    {
      foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources[country])
      {
        if ((double) keyValuePair.Value != 0.0)
        {
          flag = true;
          textFormatter1.AddText($"{LanguageManager.inst["statistic_impact_source_name", keyValuePair.Key.ToString()]}: {keyValuePair.Value:+0.##;-0.##}", Math.Sign(keyValuePair.Value) == -1 ? "#FF0000" : "#006400");
        }
      }
    }
    return flag ? $"{textFormatter2.Finalize()}<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n{textFormatter1.FinalizeInColor()}" : $"{textFormatter2.Finalize()}<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n<color=red>{LanguageManager.inst["icon_desc", "icon26"]}.</color>";
  }

  private static void AddAllianceJoinDescription(
    GameState gameState,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis2,
    Countries country,
    Country countryInfo)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    if (!CountryUtils.GetCountriesInFocusForAlliances(gameState, gameRules.NATO_Regimes, gameRules.EU_Regimes).Contains(country))
      return;
    int num = !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) ? 0 : (gameState.countries[country].militaryAlliance != 0 ? 1 : 0);
    bool flag = gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU)) && gameState.countries[Countries.USSR].economyAlliance != Country.EconomyAllianceType.EU && gameState.date.Year > 1992 && gameState.countries[country].economyAlliance != 0;
    if (num != 0)
    {
      opis2.AddText(CountryUtils.HandleNATOAllianceDescription(gameState, countryInfo, country));
    }
    else
    {
      if (!flag)
        return;
      opis2.AddText(CountryUtils.HandleEUAllianceDescription(gameState, countryInfo, country));
    }
  }

  private static (float, string) HandleDecsriptionOccopationForRelations(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    float num = 0.0f;
    Country country2 = gameState.countries[gameState.playerCountry];
    switch (country1.puppetOf.Value)
    {
      case Countries.USSR:
        if (gameState.playerCountry == Countries.USSR)
        {
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon2"]}: 100 ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true))})", "#006400");
          break;
        }
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon20"]} {CountryUtils.GetCountryName(gameState, Countries.USSR)} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true))})", "#FF0000");
        break;
      case Countries.USA:
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon20"]} {CountryUtils.GetCountryName(gameState, Countries.USA)} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true))})", "#FF0000");
        break;
      default:
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon20"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, country1.puppetOf.Value))})", "#FF0000");
        break;
    }
    return (num, textFormatter.Finalize());
  }

  private static (int, string) HandleLowerThresholdForRelationsByCountry(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num1 = 0;
    int num2 = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    if (false)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon2"]}: {num1} ({LanguageManager.inst["country_bar", $"{country}{num2}"]})", "#006400");
    else
      num1 = -1;
    return (num1, textFormatter.Finalize());
  }

  private static (int, string) HandleUpperThresholdForRelationsByCountry(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num1 = 0;
    bool flag = false;
    int num2 = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    switch (country)
    {
      case Countries.China:
        Dictionary<Countries, DiplomacyButtonState> dictionary1;
        flag = !gameState.activeDiplomacyButtons.TryGetValue(60, out dictionary1) || !dictionary1.ContainsKey(Countries.China);
        num2 = 1;
        num1 = 70;
        break;
      case Countries.Israel:
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary2;
        int num3;
        if (!gameState.acceptedDiplomacyButtons.TryGetValue(88, out dictionary2) || !dictionary2.ContainsKey(Countries.Israel))
        {
          Countries? puppetOf = gameState.countries[Countries.Israel].puppetOf;
          Countries countries = Countries.USSR;
          num3 = !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) ? 1 : 0;
        }
        else
          num3 = 0;
        flag = num3 != 0;
        num1 = 50;
        break;
      case Countries.Albania:
        Countries? puppetOf1 = country1.puppetOf;
        Countries countries1 = Countries.USSR;
        flag = !(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue) && !gameState.eventsDone.ContainsKey(321);
        num1 = 70;
        break;
    }
    if (flag)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: {num1} ({LanguageManager.inst["country_bar", $"{country}{num2}"]})", "#FF0000");
    else
      num1 = -1;
    return (num1, textFormatter.Finalize());
  }

  private static (int, string) HandleStandartLowerThresholdForRelations(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    if (country1.economyAlliance == Country.EconomyAllianceType.EU && country2.economyAlliance == Country.EconomyAllianceType.EU)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || country1.puppetType != Country.PuppetType.PuppetOtherState)
      {
        num = 10;
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon2"]}: {num} ({LanguageManager.inst["icon_desc", "icon25"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)})", "#006400");
        goto label_5;
      }
    }
    if (gameState.activeDiplomacyButtons.ContainsKey(6) && gameState.activeDiplomacyButtons[6].ContainsKey(country))
    {
      num = 20;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon2"]}: {num} ({LanguageManager.inst["icon_desc", "icon28"]})", "#006400");
    }
label_5:
    return (num, textFormatter.Finalize());
  }

  private static (int, string) HandleStandartUpperThresholdForRelations(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num = -1;
    Country country2 = gameState.countries[gameState.playerCountry];
    Dictionary<Countries, DiplomacyButtonState> dictionary;
    if (country1.hasBase == Country.BasesType.American && (!gameState.activeDiplomacyButtons.TryGetValue(37, out dictionary) || !dictionary.ContainsKey(Countries.USA)))
    {
      num = 75;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: {num} ({string.Format(LanguageManager.inst["map_left_panel_ui", "military_base"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true))})", "#FF0000");
    }
    else if (country1.leaderType == Country.LeaderType.Separatist)
    {
      num = 75;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: {num} ({LanguageManager.inst["leader_type_name", "Icon_name"]}: {LanguageManager.inst["leader_type_name", "Separatist"]})", "#FF0000");
    }
    else if (country1.economyAlliance == Country.EconomyAllianceType.WAFT)
    {
      num = 75;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon1"]}: {num} ({LanguageManager.inst["icon_desc", "icon25"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.WAFT)})", "#FF0000");
    }
    return (num, textFormatter.Finalize());
  }

  public static bool AreIdeologiesCompatible(GameState gameState, Countries cou1, Countries cou2)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType1 = gameState.countries[cou1].governmentType.Value;
    Country.GovernmentType governmentType2 = gameState.countries[cou2].governmentType.Value;
    if (gameRules.authoritarian_left.Contains(governmentType1) && gameRules.authoritarian_left.Contains(governmentType2) || gameRules.authoritarian_right.Contains(governmentType1) && gameRules.authoritarian_right.Contains(governmentType2) || gameRules.liberal_left.Contains(governmentType1) && gameRules.liberal_left.Contains(governmentType2))
      return true;
    return gameRules.liberal_right.Contains(governmentType1) && gameRules.liberal_right.Contains(governmentType2);
  }

  public static bool AreIdeologiesOpposite(GameState gameState, Countries cou1, Countries cou2)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType1 = gameState.countries[cou1].governmentType.Value;
    Country.GovernmentType governmentType2 = gameState.countries[cou2].governmentType.Value;
    if (gameRules.authoritarian_left.Contains(governmentType1) && gameRules.liberal_right.Contains(governmentType2) || gameRules.authoritarian_left.Contains(governmentType2) && gameRules.liberal_right.Contains(governmentType1) || gameRules.authoritarian_right.Contains(governmentType2) && gameRules.liberal_left.Contains(governmentType1))
      return true;
    return gameRules.authoritarian_right.Contains(governmentType1) && gameRules.liberal_left.Contains(governmentType2);
  }

  public static bool AreIdeologiesFromOneHalf(GameState gameState, Countries cou1, Countries cou2)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType1 = gameState.countries[cou1].governmentType.Value;
    Country.GovernmentType governmentType2 = gameState.countries[cou2].governmentType.Value;
    if ((gameRules.authoritarian_left.Contains(governmentType1) || gameRules.liberal_left.Contains(governmentType1)) && (gameRules.authoritarian_left.Contains(governmentType2) || gameRules.liberal_left.Contains(governmentType2)))
      return true;
    if (!gameRules.authoritarian_right.Contains(governmentType1) && !gameRules.authoritarian_right.Contains(governmentType1))
      return false;
    return gameRules.authoritarian_right.Contains(governmentType2) || gameRules.liberal_right.Contains(governmentType2);
  }

  public static bool AreIdeologiesFromOneHalfHorizontal(
    GameState gameState,
    Countries cou1,
    Countries cou2)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Country.GovernmentType governmentType1 = gameState.countries[cou1].governmentType.Value;
    Country.GovernmentType governmentType2 = gameState.countries[cou2].governmentType.Value;
    if (gameRules.authoritarian_left.Contains(governmentType1) && gameRules.authoritarian_right.Contains(governmentType2) || gameRules.liberal_left.Contains(governmentType1) && gameRules.liberal_right.Contains(governmentType2) || gameRules.authoritarian_left.Contains(governmentType2) && gameRules.authoritarian_right.Contains(governmentType1))
      return true;
    return gameRules.liberal_left.Contains(governmentType2) && gameRules.liberal_right.Contains(governmentType1);
  }

  private static (int, string) HandleLowerThresholdForLiberalizationByCountry(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num1 = 0;
    bool flag = false;
    int num2 = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    if (country == Countries.Poland)
    {
      EventCompletionState eventCompletionState1;
      int num3;
      if (!gameState.eventsDone.TryGetValue(320, out eventCompletionState1) || eventCompletionState1.choice != 2)
      {
        EventCompletionState eventCompletionState2;
        if (gameState.eventsDone.TryGetValue(320, out eventCompletionState2) && eventCompletionState2.choice == 1)
        {
          int? variantOfChoice = eventCompletionState2.variantOfChoice;
          int num4 = 1;
          num3 = !(variantOfChoice.GetValueOrDefault() == num4 & variantOfChoice.HasValue) ? 1 : 0;
        }
        else
          num3 = 1;
      }
      else
        num3 = 0;
      flag = num3 != 0;
      num1 = 25;
    }
    if (flag)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon6"]}: {num1} ({LanguageManager.inst["country_bar", $"{country}{num2}"]})", "#FF0000");
    else
      num1 = -1;
    return (num1, textFormatter.Finalize());
  }

  private static (int, string) HandleUpperThresholdForLiberalizationByCountry(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num1 = 0;
    int num2 = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    if (false)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon5"]}: {num1} ({LanguageManager.inst["country_bar", $"{country}{num2}"]})", "#006400");
    else
      num1 = -1;
    return (num1, textFormatter.Finalize());
  }

  private static (int, string) GetUpperThreshold(params (int, string)[] items)
  {
    List<(int, string)> source = new List<(int, string)>();
    foreach ((int, string) tuple in items)
    {
      if (tuple.Item1 != -1)
        source.Add(tuple);
    }
    return source.Count == 0 ? (-1, (string) null) : source.OrderBy<(int, string), int>((Func<(int, string), int>) (x => x.Item1)).First<(int, string)>();
  }

  private static (int, string) GetLowerThreshold(params (int, string)[] items)
  {
    List<(int, string)> source = new List<(int, string)>();
    foreach ((int, string) tuple in items)
    {
      if (tuple.Item1 != -1)
        source.Add(tuple);
    }
    return source.Count == 0 ? (-1, (string) null) : source.OrderByDescending<(int, string), int>((Func<(int, string), int>) (x => x.Item1)).First<(int, string)>();
  }

  private static (int, string) HandleDecsroptionDipVectorPuppet(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    if (country1.puppetType == Country.PuppetType.Occupied)
    {
      switch (country1.puppetOf.Value)
      {
        case Countries.USSR:
          if (gameState.playerCountry == Countries.USSR)
          {
            num = 100;
            textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true))})", "#006400");
            break;
          }
          num = (int) gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, Countries.USSR)} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true))})", "#FF0000");
          break;
        case Countries.USA:
          num = (int) gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, Countries.USA)} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true))})", "#FF0000");
          break;
        default:
          num = (int) gameState.countries[country1.puppetOf.Value].ForeignPolicyVector;
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)} ({string.Format(LanguageManager.inst["puppet_type_name", "Occupied"], (object) CountryUtils.GetCountryName(gameState, country1.puppetOf.Value))})", "#FF0000");
          break;
      }
    }
    else if (country1.puppetType == Country.PuppetType.PuppetOtherState)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries countries1 = Countries.USA;
      if (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue))
      {
        puppetOf = country1.puppetOf;
        Countries countries2 = Countries.USSR;
        if (!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue))
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon19"]} {CountryUtils.GetCountryName(gameState, country1.puppetOf.Value)} ({string.Format(LanguageManager.inst["puppet_type_name", "PuppetOtherState"], (object) CountryUtils.GetCountryName(gameState, country1.puppetOf.Value))})", "#FF0000");
      }
    }
    return (num, textFormatter.Finalize());
  }

  private static void EffectsFromMajorEuropeCountries(GameRules gameRules, GameState gameState)
  {
    bool flag1 = gameRules.authoritarian_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || gameRules.authoritarian_right.Contains(gameState.countries[gameState.playerCountry].governmentType.Value);
    bool flag2 = gameRules.authoritarian_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || gameRules.liberal_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value);
    int num = gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO ? 1 : (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS ? 1 : 0);
    ModificatorState modificatorState;
    bool flag3 = gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1;
    if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.LiberalConservativeParty)
      gameState.countries[Countries.Britain].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Britain].ForeignPolicyVector / 50.0 * 2.0);
    else if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.CentristParty)
    {
      if (flag2)
        gameState.countries[Countries.Britain].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Britain].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Britain].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.Britain].ForeignPolicyVector) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.LiberalProgressiveParty)
    {
      if (flag1)
        gameState.countries[Countries.Britain].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Britain].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Britain].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.Britain].ForeignPolicyVector) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.SocialistParty)
    {
      if (flag1)
        gameState.countries[Countries.Britain].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Britain].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Britain].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.Britain].ForeignPolicyVector) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.LeftPragmatismParty)
    {
      if (!flag2)
        gameState.countries[Countries.Britain].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Britain].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Britain].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.Britain].ForeignPolicyVector) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.PopulistConservativeParty)
    {
      if (!flag3)
        gameState.countries[Countries.Britain].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Britain].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Britain].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.Britain].ForeignPolicyVector) / 50.0 * 2.0);
    }
    if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.LiberalConservativeParty)
      gameState.countries[Countries.France].ForeignPolicyVector -= gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact ? (float) (((double) gameState.countries[Countries.France].ForeignPolicyVector - 50.0) / 50.0 * 2.0) : (float) ((double) gameState.countries[Countries.France].ForeignPolicyVector / 50.0 * 2.0);
    else if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.CentristParty)
    {
      if (flag2)
        gameState.countries[Countries.France].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.France].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.France].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.France].ForeignPolicyVector) / 50.0 * 2.0);
      if (gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
        gameState.countries[Countries.France].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.France].RelationshipWithPlayer) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.SocialDemocracyParty)
      gameState.countries[Countries.France].ForeignPolicyVector -= gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact ? (float) (((double) gameState.countries[Countries.France].ForeignPolicyVector - 50.0) / 50.0 * 2.0) : (float) ((double) gameState.countries[Countries.France].ForeignPolicyVector / 50.0 * 2.0);
    else if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.SocialistParty)
    {
      if (flag2)
        gameState.countries[Countries.France].ForeignPolicyVector += (float) ((double) gameState.countries[Countries.France].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.France].ForeignPolicyVector -= (float) ((100.0 - (double) gameState.countries[Countries.France].ForeignPolicyVector) / 50.0 * 2.0);
      gameState.countries[Countries.France].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.France].RelationshipWithPlayer) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.PopulistConservativeParty)
    {
      if (flag2 && !flag3)
        gameState.countries[Countries.France].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.France].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.France].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.France].ForeignPolicyVector) / 50.0 * 2.0);
    }
    if (gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.SocialDemocracyParty || gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.LiberalProgressiveParty)
    {
      if ((double) gameState.countries[Countries.Italy].ForeignPolicyVector > 50.0)
        gameState.countries[Countries.Italy].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Italy].ForeignPolicyVector / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.LiberalConservativeParty || gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.CentristParty)
    {
      gameState.countries[Countries.Italy].ForeignPolicyVector -= gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact ? (float) (((double) gameState.countries[Countries.Italy].ForeignPolicyVector - 50.0) / 50.0 * 2.0) : (float) ((double) gameState.countries[Countries.Italy].ForeignPolicyVector / 50.0 * 2.0);
      if (!flag2)
        gameState.countries[Countries.Italy].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.Italy].RelationshipWithPlayer) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.SocialistParty)
    {
      if (!flag2)
        gameState.countries[Countries.Italy].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Italy].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Italy].ForeignPolicyVector -= gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact ? (float) (((double) gameState.countries[Countries.Italy].ForeignPolicyVector - 50.0) / 50.0 * 2.0) : (float) ((double) gameState.countries[Countries.Italy].ForeignPolicyVector / 50.0 * 2.0);
      if (!flag1)
        gameState.countries[Countries.Italy].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.Italy].RelationshipWithPlayer) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.Italy].rulingPartyName == Country.PartyName.PopulistConservativeParty)
    {
      if (flag2 && !flag3)
        gameState.countries[Countries.Italy].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.Italy].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.Italy].ForeignPolicyVector += (float) ((double) gameState.countries[Countries.Italy].ForeignPolicyVector / 50.0 * 2.0);
      if (!flag2 | flag3)
        gameState.countries[Countries.Italy].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.Italy].RelationshipWithPlayer) / 50.0 * 2.0);
    }
    if (gameState.countries[Countries.FRG].rulingPartyName == Country.PartyName.LiberalCorporativismParty)
    {
      if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU)
        gameState.countries[Countries.FRG].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.FRG].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.FRG].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.FRG].ForeignPolicyVector) / 50.0 * 2.0);
      if (!flag2)
        gameState.countries[Countries.FRG].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.FRG].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[Countries.FRG].RelationshipWithPlayer -= (float) ((double) gameState.countries[Countries.FRG].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.FRG].rulingPartyName == Country.PartyName.LiberalConservativeParty)
    {
      gameState.countries[Countries.FRG].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.FRG].ForeignPolicyVector / 50.0 * 2.0);
      gameState.countries[Countries.FRG].RelationshipWithPlayer -= (float) ((double) gameState.countries[Countries.FRG].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.FRG].rulingPartyName == Country.PartyName.SocialDemocracyParty)
    {
      gameState.countries[Countries.FRG].ForeignPolicyVector -= gameState.Defcon >= 4 ? (float) (((double) gameState.countries[Countries.FRG].ForeignPolicyVector - 50.0) / 50.0 * 2.0) : 0.0f;
      if (flag2)
        gameState.countries[Countries.FRG].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.FRG].RelationshipWithPlayer) / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.FRG].rulingPartyName == Country.PartyName.LiberalProgressiveParty)
    {
      if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU)
        gameState.countries[Countries.FRG].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.FRG].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[Countries.FRG].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[Countries.FRG].ForeignPolicyVector) / 50.0 * 2.0);
      if (!flag1)
        gameState.countries[Countries.FRG].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.FRG].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[Countries.FRG].RelationshipWithPlayer -= (float) ((double) gameState.countries[Countries.FRG].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[Countries.FRG].rulingPartyName == Country.PartyName.PopulistConservativeParty)
    {
      gameState.countries[Countries.FRG].ForeignPolicyVector -= (float) ((double) gameState.countries[Countries.FRG].ForeignPolicyVector / 50.0 * 2.0);
      if (!flag2 | flag3)
        gameState.countries[Countries.FRG].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.FRG].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[Countries.FRG].RelationshipWithPlayer -= (float) ((double) gameState.countries[Countries.FRG].RelationshipWithPlayer / 50.0 * 2.0);
    }
    Countries key = !gameState.countries.ContainsKey(Countries.UnitedGermanyAustria) || !gameState.countries[Countries.UnitedGermanyAustria].activeInGame ? Countries.UnitedGermany : Countries.UnitedGermanyAustria;
    if (gameState.countries[key].rulingPartyName == Country.PartyName.LiberalCorporativismParty)
    {
      if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU)
        gameState.countries[key].ForeignPolicyVector -= (float) ((double) gameState.countries[key].ForeignPolicyVector / 50.0 * 2.0);
      else
        gameState.countries[key].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[key].ForeignPolicyVector) / 50.0 * 2.0);
      if (!flag2)
        gameState.countries[key].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[key].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[key].RelationshipWithPlayer -= (float) ((double) gameState.countries[key].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[key].rulingPartyName == Country.PartyName.LiberalConservativeParty)
    {
      gameState.countries[key].ForeignPolicyVector -= (float) ((double) gameState.countries[key].ForeignPolicyVector / 50.0 * 2.0);
      gameState.countries[key].RelationshipWithPlayer -= (float) ((double) gameState.countries[key].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[key].rulingPartyName == Country.PartyName.CentristParty)
    {
      gameState.countries[key].ForeignPolicyVector -= gameState.Defcon >= 4 ? (float) (((double) gameState.countries[key].ForeignPolicyVector - 50.0) / 50.0 * 2.0) : 0.0f;
      if (flag2 && !flag1)
        gameState.countries[key].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[key].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[key].RelationshipWithPlayer -= (float) ((double) gameState.countries[key].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[key].rulingPartyName == Country.PartyName.MarketAuthoritarianParty)
    {
      gameState.countries[key].ForeignPolicyVector -= (float) ((double) gameState.countries[key].ForeignPolicyVector / 50.0 * 2.0);
      if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU)
        gameState.countries[key].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[key].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[key].RelationshipWithPlayer -= (float) ((double) gameState.countries[key].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else if (gameState.countries[key].rulingPartyName == Country.PartyName.PopulistConservativeParty)
    {
      if (gameState.countries[gameState.playerCountry].militaryAlliance != gameState.countries[key].militaryAlliance)
        gameState.countries[key].ForeignPolicyVector -= (float) ((double) gameState.countries[key].ForeignPolicyVector / 50.0 * 2.0);
      if (!flag2 | flag3)
        gameState.countries[key].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[key].RelationshipWithPlayer) / 50.0 * 2.0);
      else
        gameState.countries[key].RelationshipWithPlayer -= (float) ((double) gameState.countries[key].RelationshipWithPlayer / 50.0 * 2.0);
    }
    else
    {
      if (gameState.countries[key].rulingPartyName != Country.PartyName.SocialistParty && gameState.countries[key].rulingPartyName != Country.PartyName.LeftNationalismParty)
        return;
      gameState.countries[key].ForeignPolicyVector += (float) ((100.0 - (double) gameState.countries[key].ForeignPolicyVector) / 50.0 * 2.0);
      gameState.countries[key].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[key].RelationshipWithPlayer) / 50.0 * 2.0);
    }
  }

  private static void TickLeavePlayerAlliance(GameState gameState)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    HashSet<Countries> focusForAlliances = CountryUtils.GetCountriesInFocusForAlliances(gameState, gameRules.NATO_Regimes, gameRules.EU_Regimes);
    if (focusForAlliances.Count == 0)
      return;
    foreach (int message in focusForAlliances)
      Debug.Log((object) (Countries) message);
    bool flag1 = gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO));
    bool flag2 = gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU));
    bool flag3 = gameState.countries[Countries.USSR].economyAlliance != 0;
    bool flag4 = gameState.date.Year > 1992;
    foreach (Countries countries in focusForAlliances)
    {
      Country country = gameState.countries[countries];
      CountryUtils.UpdateTreasonTimer(gameState, country);
      if (flag1 && country.militaryAlliance != Country.MilitaryAllianceType.NATO)
        CountryUtils.HandleNATOAlliance(gameState, country, countries, gameRules.NATO_Regimes);
      else if (flag2 & flag3 & flag4 && country.economyAlliance != Country.EconomyAllianceType.EU)
        CountryUtils.HandleEUAlliance(gameState, country, countries, gameRules.EU_Regimes);
    }
  }

  private static HashSet<Countries> GetCountriesInFocusForAlliances(
    GameState gameState,
    HashSet<Country.GovernmentType> NATO_Regimes,
    HashSet<Country.GovernmentType> EU_Regimes)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (cou.Value.activeInGame && cou.Key != gameState.playerCountry)
      {
        Countries? puppetOf = cou.Value.puppetOf;
        Countries countries = Countries.USSR;
        if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && (NATO_Regimes.Contains(cou.Value.governmentType.Value) || EU_Regimes.Contains(cou.Value.governmentType.Value)) && (cou.Value.militaryAlliance == Country.MilitaryAllianceType.None || cou.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO) && cou.Value.economyAlliance != Country.EconomyAllianceType.EU && cou.Value.economyAlliance != Country.EconomyAllianceType.COMECON && cou.Value.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON)
          return cou.Value.zoneType == Country.ZoneType.SovietZone || cou.Value.zoneType == Country.ZoneType.EastEurope;
      }
      return false;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToHashSet<Countries>();
  }

  private static void UpdateTreasonTimer(GameState gameState, Country cou)
  {
    if (cou.treasonTimer <= 0)
      return;
    if (cou.militaryAlliance != Country.MilitaryAllianceType.NATO)
    {
      --cou.treasonTimer;
    }
    else
    {
      if (gameState.date.Year <= 1992)
        return;
      --cou.treasonTimer;
    }
  }

  private static void HandleNATOAlliance(
    GameState gameState,
    Country cou,
    Countries country,
    HashSet<Country.GovernmentType> NATO_Regimes)
  {
    if (cou.treasonTimer > 0)
      return;
    bool flag1 = ((country == Countries.Estonia || country == Countries.Latvia ? 1 : (country == Countries.Litva ? 1 : 0)) | (country == Countries.Moldavia || country == Countries.Russia || country == Countries.Ukraine ? (true ? 1 : 0) : (country == Countries.Belorussia ? 1 : 0))) != 0 || cou.zoneType == Country.ZoneType.EastEurope;
    bool flag2 = gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO;
    bool flag3 = gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO;
    if ((((double) cou.ForeignPolicyVector > 25.0 || cou.puppetOf.HasValue ? 0 : (NATO_Regimes.Contains(cou.governmentType.Value) ? 1 : 0)) & (flag2 ? 1 : 0)) != 0)
    {
      cou.puppetOf = new Countries?(Countries.USA);
      cou.puppetType = Country.PuppetType.UnderInfluence;
      cou.treasonTimer = 6;
    }
    else if ((double) cou.ForeignPolicyVector <= 15.0 && NATO_Regimes.Contains(cou.governmentType.Value) && cou.militaryAlliance == Country.MilitaryAllianceType.None)
    {
      cou.militaryAlliance = Country.MilitaryAllianceType.PartnershipNATO;
      cou.treasonTimer = 6;
      cou.economyAlliance = Country.EconomyAllianceType.None;
    }
    else
    {
      if ((((double) cou.ForeignPolicyVector > 10.0 || !NATO_Regimes.Contains(cou.governmentType.Value) ? 0 : (cou.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO ? 1 : 0)) & (flag1 ? 1 : 0)) == 0)
        return;
      cou.militaryAlliance = Country.MilitaryAllianceType.NATO;
      cou.economyAlliance = Country.EconomyAllianceType.None;
      cou.treasonTimer = 12;
      if (!(!flag2 & flag3))
        return;
      cou.puppetOf = new Countries?(Countries.Britain);
      cou.puppetType = Country.PuppetType.UnderInfluence;
    }
  }

  private static string HandleNATOAllianceDescription(
    GameState gameState,
    Country cou,
    Countries country)
  {
    if (!GameStateManager.inst.GameRules.NATO_Regimes.Contains(cou.governmentType.Value))
      return (string) null;
    bool flag = country == Countries.Estonia || country == Countries.Latvia || country == Countries.Litva || country == Countries.Moldavia || country == Countries.Russia || country == Countries.Ukraine || country == Countries.Belorussia || cou.zoneType == Country.ZoneType.EastEurope;
    int num = cou.treasonTimer > 0 ? 0 : 1;
    if (!cou.puppetOf.HasValue && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
      return string.Format(LanguageManager.inst["icon_desc", $"icon{45 + num}"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true), (object) cou.treasonTimer, (object) 25);
    if (cou.militaryAlliance == Country.MilitaryAllianceType.None)
      return string.Format(LanguageManager.inst["icon_desc", $"icon{47 + num}"], (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.PartnershipNATO), (object) cou.treasonTimer, (object) 15);
    return cou.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO & flag ? string.Format(LanguageManager.inst["icon_desc", $"icon{47 + num}"], (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.NATO), (object) cou.treasonTimer, (object) 10) : (string) null;
  }

  private static string HandleEUAllianceDescription(
    GameState gameState,
    Country cou,
    Countries country)
  {
    if (cou.puppetOf.HasValue || !GameStateManager.inst.GameRules.EU_Regimes.Contains(cou.governmentType.Value))
      return (string) null;
    if ((cou.economyAlliance == Country.EconomyAllianceType.None ? 1 : (cou.economyAlliance == Country.EconomyAllianceType.TiesDisruption ? 1 : 0)) == 0)
      return (string) null;
    int num1 = country == Countries.Estonia || country == Countries.Latvia ? 1 : (country == Countries.Litva ? 1 : 0);
    bool flag1 = country == Countries.Moldavia || country == Countries.Russia || country == Countries.Ukraine || country == Countries.Belorussia;
    bool flag2 = country == Countries.Azerbaijan || country == Countries.Armenia || country == Countries.Georgia;
    int num2 = flag1 ? 1 : 0;
    if (((num1 | num2 | (flag2 ? 1 : 0)) != 0 ? 1 : (cou.zoneType == Country.ZoneType.EastEurope ? 1 : 0)) == 0)
      return (string) null;
    int num3 = cou.treasonTimer > 0 ? 0 : 1;
    return string.Format(LanguageManager.inst["icon_desc", $"icon{47 + num3}"], (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU), (object) cou.treasonTimer, (object) 25);
  }

  private static void HandleEUAlliance(
    GameState gameState,
    Country cou,
    Countries country,
    HashSet<Country.GovernmentType> EU_Regimes)
  {
    if (cou.treasonTimer > 0 || gameState.date.Year <= 1992 || (double) cou.ForeignPolicyVector > 25.0 || (cou.economyAlliance == Country.EconomyAllianceType.None ? 1 : (cou.economyAlliance == Country.EconomyAllianceType.TiesDisruption ? 1 : 0)) == 0 || cou.puppetOf.HasValue || !EU_Regimes.Contains(cou.governmentType.Value))
      return;
    int num1 = country == Countries.Estonia || country == Countries.Latvia ? 1 : (country == Countries.Litva ? 1 : 0);
    bool flag1 = country == Countries.Moldavia || country == Countries.Russia || country == Countries.Ukraine || country == Countries.Belorussia;
    bool flag2 = country == Countries.Azerbaijan || country == Countries.Armenia || country == Countries.Georgia;
    int num2 = flag1 ? 1 : 0;
    if (((num1 | num2 | (flag2 ? 1 : 0)) != 0 ? 1 : (cou.zoneType == Country.ZoneType.EastEurope ? 1 : 0)) == 0)
      return;
    cou.economyAlliance = Country.EconomyAllianceType.EU;
  }

  private static (int, string) HandleUpperThresholdForDipVectorByUSPresident(
    GameState gameState,
    Countries country)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num = 0;
    bool flag = false;
    Country country2 = gameState.countries[gameState.playerCountry];
    if (country == Countries.Israel)
    {
      flag = gameState.americanPresident == AmericanPresident.Buchanan;
      num = 40;
    }
    if (flag)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon5"]}: {num} ({LanguageManager.inst["modif_names", "modif85"]} {LanguageManager.inst["usa_presidents", $"president{(int) gameState.americanPresident}"]})", "#006400");
    else
      num = -1;
    return (num, textFormatter.Finalize());
  }

  private static (int, string) HandleLowerThresholdForDipVectorByCountry(
    GameState gameState,
    Countries country)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num1 = 0;
    bool flag = false;
    int num2 = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    switch (gameState.americanPresident)
    {
      case AmericanPresident.Sanders:
        Countries? puppetOf1 = country1.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        flag = !(puppetOf1.GetValueOrDefault() == playerCountry & puppetOf1.HasValue) && !gameRules.liberal_left.Contains(country1.governmentType.Value) && !gameRules.liberal_right.Contains(country1.governmentType.Value);
        num1 = 40;
        break;
      case AmericanPresident.Buchanan:
        flag = country1.zoneType == Country.ZoneType.Africa;
        num1 = 40;
        break;
    }
    switch (country)
    {
      case Countries.China:
        flag = !gameState.eventsDone.ContainsKey(280);
        num1 = 40;
        break;
      case Countries.Iran:
        Country.GovernmentType? governmentType1 = country1.governmentType;
        Country.GovernmentType governmentType2 = Country.GovernmentType.ReactonaryAuthoritarian;
        EventCompletionState eventCompletionState;
        flag = governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue && (!gameState.eventsDone.TryGetValue(220, out eventCompletionState) || eventCompletionState.choice != 2);
        num1 = 40;
        break;
      case Countries.Israel:
        num1 = 40;
        flag = gameState.americanPresident == AmericanPresident.Buchanan;
        break;
      case Countries.Albania:
        Countries? puppetOf2 = country1.puppetOf;
        Countries countries = Countries.USSR;
        flag = !(puppetOf2.GetValueOrDefault() == countries & puppetOf2.HasValue) && !gameState.eventsDone.ContainsKey(321);
        num1 = 40;
        break;
      case Countries.SecondYugoslavia:
        flag = !EventUtils.HasEventWithChoice(gameState, 268, 2) && !EventUtils.HasEventWithChoice(gameState, 274, 3);
        num1 = 40;
        break;
    }
    if (flag)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num1} ({LanguageManager.inst["country_bar", $"{country}{num2}"]})", "#006400");
    else
      num1 = -1;
    return (num1, textFormatter.Finalize());
  }

  private static (int, string) HandleUpperThresholdForDipVectorByCountry(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num1 = 0;
    bool flag = false;
    int num2 = 0;
    Country country2 = gameState.countries[gameState.playerCountry];
    switch (country)
    {
      case Countries.USA:
        flag = true;
        num1 = 0;
        break;
      case Countries.China:
        flag = !gameState.eventsDone.ContainsKey(280);
        num1 = 60;
        break;
      case Countries.Iran:
        Country.GovernmentType? governmentType1 = country1.governmentType;
        Country.GovernmentType governmentType2 = Country.GovernmentType.ReactonaryAuthoritarian;
        EventCompletionState eventCompletionState;
        flag = governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue && (!gameState.eventsDone.TryGetValue(220, out eventCompletionState) || eventCompletionState.choice != 1);
        num1 = 60;
        break;
      case Countries.Israel:
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
        int num3;
        if (!gameState.acceptedDiplomacyButtons.TryGetValue(88, out dictionary) || !dictionary.ContainsKey(Countries.Israel))
        {
          Countries? puppetOf = gameState.countries[Countries.Israel].puppetOf;
          Countries countries = Countries.USSR;
          num3 = !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) ? 1 : 0;
        }
        else
          num3 = 0;
        flag = num3 != 0;
        num1 = 40;
        break;
      case Countries.Albania:
        Countries? puppetOf1 = country1.puppetOf;
        Countries countries1 = Countries.USSR;
        flag = !(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue) && !gameState.eventsDone.ContainsKey(321);
        num1 = 60;
        break;
    }
    if (flag)
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num1} ({LanguageManager.inst["country_bar", $"{country}{num2}"]})", "#FF0000");
    else
      num1 = -1;
    return (num1, textFormatter.Finalize());
  }

  private static (int, string) HandleStandartUpperThresholdForDipVector(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    int num = -1;
    Countries? puppetOf1 = country1.puppetOf;
    Countries countries1 = Countries.USA;
    if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue && country1.puppetType == Country.PuppetType.PuppetOtherState)
    {
      num = 25;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({string.Format(LanguageManager.inst["puppet_type_name", "PuppetOtherState"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true))})", "#FF0000");
    }
    else if (country1.economyAlliance == Country.EconomyAllianceType.WAFT)
    {
      num = 50;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({LanguageManager.inst["icon_desc", "icon25"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.WAFT)})", "#FF0000");
    }
    else
    {
      if (country1.economyAlliance == Country.EconomyAllianceType.EU && country2.economyAlliance != Country.EconomyAllianceType.EU)
      {
        Countries? puppetOf2 = country1.puppetOf;
        Countries countries2 = Countries.USSR;
        if (puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue || country1.puppetType != Country.PuppetType.PuppetOtherState)
        {
          num = 60;
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({LanguageManager.inst["icon_desc", "icon25"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)})", "#FF0000");
          goto label_15;
        }
      }
      if (country1.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
      {
        num = 75;
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({LanguageManager.inst["diplomacy_country_icons", "neutral"]})", "#FF0000");
      }
      else if (country1.leaderType == Country.LeaderType.Separatist)
      {
        num = 75;
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({LanguageManager.inst["leader_type_name", "Icon_name"]}: {LanguageManager.inst["leader_type_name", "Separatist"]})", "#FF0000");
      }
      else if (country1.economyAlliance == Country.EconomyAllianceType.TiesDisruption || gameState.countries[country].nuclearPower && country != gameState.playerCountry)
      {
        num = 90;
        if (gameState.countries[country].nuclearPower && country != gameState.playerCountry)
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({LanguageManager.inst["map_left_panel_ui", "nuclear_Power"]})", "#FF0000");
        else
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon3"]}: {num} ({CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.TiesDisruption)})", "#FF0000");
      }
    }
label_15:
    return (num, textFormatter.Finalize());
  }

  private static (int, string) HandleStandartLowerThresholdForDipVector(
    GameState gameState,
    Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country1 = gameState.countries[country];
    int num = -1;
    Country country2 = gameState.countries[gameState.playerCountry];
    Countries? puppetOf1 = country1.puppetOf;
    Countries countries1 = Countries.USSR;
    if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue && country1.puppetType == Country.PuppetType.PuppetOtherState && gameState.playerCountry == Countries.USSR)
    {
      num = 75;
      textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num} ({string.Format(LanguageManager.inst["puppet_type_name", "PuppetOtherState"], (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true))})", "#006400");
    }
    else
    {
      Countries? puppetOf2 = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf2.GetValueOrDefault() == playerCountry & puppetOf2.HasValue && country1.puppetType < Country.PuppetType.PuppetOtherState)
      {
        num = Math.Abs((int) (country1.puppetType - 3)) * 25;
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num} ({string.Format(LanguageManager.inst["puppet_type_name", $"{country1.puppetType}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true))})", "#006400");
      }
      else if (country1.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
      {
        num = 25;
        textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num} ({LanguageManager.inst["diplomacy_country_icons", "neutral"]})", "#006400");
      }
      else
      {
        if (!gameState.countries[country].nuclearPower || country == gameState.playerCountry || country == Countries.USA)
        {
          if (country1.economyAlliance == Country.EconomyAllianceType.EU)
          {
            puppetOf2 = gameState.countries[country].puppetOf;
            Countries countries2 = Countries.USSR;
            if (!(puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue) && gameState.countries[country].puppetType == Country.PuppetType.PuppetOtherState)
              goto label_12;
          }
          else
            goto label_12;
        }
        num = 10;
        if (gameState.countries[country].nuclearPower && country != gameState.playerCountry && country != Countries.USA)
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num} ({LanguageManager.inst["map_left_panel_ui", "nuclear_Power"]})", "#006400");
        else
          textFormatter.AddText($"— {LanguageManager.inst["icon_desc", "icon4"]}: {num} ({LanguageManager.inst["icon_desc", "icon25"]} {CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)})", "#006400");
      }
    }
label_12:
    return (num, textFormatter.Finalize());
  }

  public static bool ShouldLibVectorBeDisplayed(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (country1.zoneType == Country.ZoneType.SovietZone || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.COMECON)
      return false;
    if (country1.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
      return true;
    if (country1.economyAlliance == Country.EconomyAllianceType.COMECON)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && country1.puppetType > Country.PuppetType.EqualState)
        return country1.zoneType < Country.ZoneType.SouthEastAsia;
    }
    return false;
  }

  public static bool ShouldRelationsBeDisplayed(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    return country1.needRelations && !country1.isCoupAvailable;
  }

  public static (string header, string text) GetStabilityDescription(
    GameState gameState,
    Countries country)
  {
    Country country1 = gameState.countries[country];
    float num1 = 0.0f;
    if (gameState.gameStateHistory.lastSocStabilityValuesChangesSources.ContainsKey(country))
    {
      foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastSocStabilityValuesChangesSources[country])
        num1 += (float) Math.Round((double) keyValuePair.Value, 2);
    }
    float num2 = (float) Math.Round((double) num1, 2);
    float num3 = 0.0f;
    if (gameState.gameStateHistory.lastEconomStabilityValuesChangesSources.ContainsKey(country))
    {
      foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastEconomStabilityValuesChangesSources[country])
        num3 += (float) Math.Round((double) keyValuePair.Value, 2);
    }
    float num4 = (float) Math.Round((double) num3, 2);
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["map_left_panel_ui", "soc_stability"]}:</b> {gameState.countries[country].SocPolStability:0.##} ({num2:+0.##;-0.##})");
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["map_left_panel_ui", "econ_stability"]}:</b>  {gameState.countries[country].EconomicStability:0.##} ({num4:+0.##;-0.##})");
    Countries[] countriesArray = new Countries[5]
    {
      Countries.USSR,
      Countries.USA,
      Countries.China,
      Countries.France,
      Countries.Britain
    };
    foreach (Countries countries in countriesArray)
    {
      Country country2 = gameState.countries[country];
      if (country2.activeInGame || countries == gameState.playerCountry)
      {
        string str = countries == gameState.playerCountry ? string.Format(LanguageManager.inst["thirdWorld_texts", "playerPoints"], (object) CountryUtils.GetCountryName(gameState, countries, true)) : LanguageManager.inst["thirdWorld_texts", $"{countries}Points"];
        stringBuilder.AppendLine($"<b>{str}:</b> {(int) country2.pointOfInfluence[countries]}");
      }
    }
    return (LanguageManager.inst["map_left_panel_ui", "stability"], stringBuilder.ToString());
  }

  public static bool ShouldStabilityBeDisplated(GameState gameState, Countries country)
  {
    return gameState.countries[country].isCoupAvailable;
  }

  public static void TickSubjectsLeader(GameState gameState, Countries country, int add = 0)
  {
    Country country1 = gameState.countries[country];
    float tick = (float) CountryUtils.CalculateInitialTick(gameState, country) + (float) CountryUtils.CalculateRelationshipTick(country1.RelationshipWithPlayer) + (float) CountryUtils.CalculateForeignPolicyTick(country1.ForeignPolicyVector) + (float) CountryUtils.CalculatePuppetTypeTick(country1.puppetType) + CountryUtils.CalculateRegionalTick(gameState, country) + (float) CountryUtils.CalculateRadicalsTick(gameState.RadicalsPower) + (float) CountryUtils.CalculateUnityTick(gameState.UnityLevel) + (float) CountryUtils.CalculatePoliticianTick(gameState, country) + (float) add;
    CountryUtils.UpdateLeaderType(gameState, country1, tick, country);
  }

  private static int CalculateInitialTick(GameState gameState, Countries country)
  {
    int initialTick = 0;
    ModificatorState modificatorState;
    if (gameState.activeModificators.TryGetValue(93, out modificatorState))
    {
      switch (modificatorState.level)
      {
        case 1:
          --initialTick;
          break;
        case 2:
          if (country == Countries.Russia)
          {
            initialTick += 2;
            break;
          }
          break;
      }
    }
    return initialTick;
  }

  private static int CalculateRelationshipTick(float relationship)
  {
    return (double) relationship < 50.0 ? ((double) relationship <= 35.0 ? -2 : -1) : ((double) relationship >= 75.0 ? 1 : 0);
  }

  private static int CalculateForeignPolicyTick(float foreignPolicy)
  {
    return (double) foreignPolicy < 50.0 ? ((double) foreignPolicy <= 35.0 ? -2 : -1) : ((double) foreignPolicy >= 75.0 ? 1 : 0);
  }

  private static int CalculatePuppetTypeTick(Country.PuppetType puppetType)
  {
    int puppetTypeTick;
    switch (puppetType)
    {
      case Country.PuppetType.Autonomy:
        puppetTypeTick = 1;
        break;
      case Country.PuppetType.InnerState:
        puppetTypeTick = 0;
        break;
      default:
        puppetTypeTick = -2;
        break;
    }
    return puppetTypeTick;
  }

  private static float CalculateRegionalTick(GameState gameState, Countries country)
  {
    if (gameState.activeModificators.ContainsKey(97))
      return 3f;
    Dictionary<string, List<Countries>> source = new Dictionary<string, List<Countries>>();
    source.Add("Baltia", new List<Countries>()
    {
      Countries.Estonia,
      Countries.Latvia,
      Countries.Litva
    });
    source.Add("Slavic", new List<Countries>()
    {
      Countries.Moldavia,
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia
    });
    source.Add("Caucasus", new List<Countries>()
    {
      Countries.Azerbaijan,
      Countries.Armenia,
      Countries.Georgia
    });
    source.Add("CentralAsia", new List<Countries>()
    {
      Countries.Tajikistan,
      Countries.Turkmenia,
      Countries.Kazakhstan,
      Countries.Uzbekistan,
      Countries.Kyrgizia
    });
    int playerCountry = (int) gameState.playerCountry;
    DoctrineState doctrineState;
    int num1 = !gameState.doctrines.TryGetValue(DoctrineType.StateStructure, out doctrineState) ? 0 : (doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 1 : 0);
    float num2 = 0.0f;
    List<Countries> allCoutnries = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    List<KeyValuePair<string, List<Countries>>> list = source.Where<KeyValuePair<string, List<Countries>>>((Func<KeyValuePair<string, List<Countries>>, bool>) (r => r.Value.Contains(country))).ToList<KeyValuePair<string, List<Countries>>>();
    int num3 = list.Sum<KeyValuePair<string, List<Countries>>>((Func<KeyValuePair<string, List<Countries>>, int>) (region => region.Value.Count<Countries>((Func<Countries, bool>) (c => c != country && gameState.countries[c].leaderType == Country.LeaderType.Separatist && allCoutnries.Contains(c)))));
    int num4 = list.Sum<KeyValuePair<string, List<Countries>>>((Func<KeyValuePair<string, List<Countries>>, int>) (region => region.Value.Count<Countries>((Func<Countries, bool>) (c => allCoutnries.Contains(c) && c != country))));
    int num5 = list.Sum<KeyValuePair<string, List<Countries>>>((Func<KeyValuePair<string, List<Countries>>, int>) (region => region.Value.Count<Countries>((Func<Countries, bool>) (c => !allCoutnries.Contains(c) && c != country))));
    return num2 - (float) num3 * 0.5f - (float) num5 + (float) num4 * 0.5f;
  }

  private static int CalculateRegionsCountTick(GameState gameState, Countries playerCountry)
  {
    if (gameState.activeModificators.ContainsKey(97))
      return 4;
    int count = CountryUtils.GetRegionsOfCountry(gameState, playerCountry).Count;
    return playerCountry != Countries.USSR ? 0 : CountryUtils.CalculateCountTickForUSSR(count);
  }

  private static int CalculateCountTickForUSSR(int count)
  {
    return count <= 45 ? (count > 35 ? -2 : -3) : (count > 60 ? 2 : (count > 50 ? 1 : -1));
  }

  private static int CalculateRadicalsTick(float radicalsPower)
  {
    return (double) radicalsPower <= 50.0 ? ((double) radicalsPower < 25.0 ? 1 : 0) : ((double) radicalsPower > 90.0 ? -3 : ((double) radicalsPower > 75.0 ? -2 : -1));
  }

  private static int CalculateUnityTick(float unityLevel)
  {
    return (double) unityLevel <= 50.0 ? ((double) unityLevel < 25.0 ? -2 : 0) : ((double) unityLevel > 90.0 ? 1 : ((double) unityLevel > 75.0 ? 0 : -1));
  }

  private static int CalculatePoliticianTick(GameState gameState, Countries country)
  {
    int politicianTick = 0;
    List<Characters> powerfulPoliticians = PoliticUtils.GetPowerfulPoliticians(gameState, 25);
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.homeLand == country && p.Value.traits.Contains(Traits.Chauvinist))))
    {
      if (powerfulPoliticians.Contains(keyValuePair.Key))
        politicianTick += gameState.politicPositions[keyValuePair.Key].HasValue ? -2 : -1;
    }
    return politicianTick;
  }

  private static void UpdateLeaderType(
    GameState gameState,
    Country countryInfo,
    float tick,
    Countries country)
  {
    if (countryInfo.puppetType < Country.PuppetType.PuppetOtherState)
    {
      if ((double) tick >= 0.0)
      {
        countryInfo.leaderType = Country.LeaderType.Loyal;
      }
      else
      {
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
        if (gameState.acceptedDiplomacyButtons.TryGetValue(18, out dictionary) && dictionary.ContainsKey(country))
        {
          if (countryInfo.leaderType != Country.LeaderType.Separatist)
            return;
          countryInfo.leaderType = Country.LeaderType.Moderate;
        }
        else if ((double) tick < -7.0 && countryInfo.puppetType != Country.PuppetType.Autonomy)
          countryInfo.leaderType = Country.LeaderType.Separatist;
        else
          countryInfo.leaderType = Country.LeaderType.Moderate;
      }
    }
    else
    {
      if (countryInfo.leaderType != Country.LeaderType.Loyal)
        return;
      Countries? puppetOf = countryInfo.puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) || (double) countryInfo.ForeignPolicyVector >= 50.0)
        return;
      countryInfo.puppetType = Country.PuppetType.None;
      countryInfo.puppetOf = new Countries?();
    }
  }

  private static void TickDiplomacyIcons(GameState gameState)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
    {
      foreach (int Id in DiplomacyIconsManager.inst.GetActiveIconsForCountry(gameState, keyValuePair.Key))
        DiplomacyIconsManager.inst.TickIcon(gameState, keyValuePair.Key, Id);
    }
  }

  public static void TickCountries(GameRules gameRules, GameState gameState)
  {
    VariablesInfluenceUtils.ChangeTooRadicalValuesOfDiplomacyVariable(gameState);
    VariablesInfluenceUtils.SetInfluenceFromDefcon(gameState);
    foreach (KeyValuePair<int, Dictionary<Countries, DiplomacyButtonState>> keyValuePair1 in gameState.activeDiplomacyButtons.ToList<KeyValuePair<int, Dictionary<Countries, DiplomacyButtonState>>>())
    {
      foreach (KeyValuePair<Countries, DiplomacyButtonState> keyValuePair2 in keyValuePair1.Value.ToList<KeyValuePair<Countries, DiplomacyButtonState>>())
        DiplomacyButtonsManager.inst.TickButton(gameState, keyValuePair2.Key, keyValuePair1.Key);
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      GovernmentTypesManager.inst.TickGovernmentType(keyValuePair.Key, gameState);
    CountryUtils.FillPlayersCountryInfo(gameState);
    if (gameState.playerCountry == Countries.USSR)
      CountryUtils.RealizeSEVAI(gameState);
    CountryUtils.TickDiplomacyIcons(gameState);
    CountryUtils.DisableButtonsTimeOut(gameState);
    List<KeyValuePair<Countries, Country>> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)).ToList<KeyValuePair<Countries, Country>>();
    int fraCountries = list.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.France;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int chiCountries = list.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.China;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int briCountries = list.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.Britain;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int sovCountries = list.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int usaCountries = list.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int proNATOcount = usaCountries + briCountries;
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.Egypt,
      Countries.Lebanon,
      Countries.Qatar,
      Countries.Kuwait,
      Countries.SaudiArabia,
      Countries.UAE,
      Countries.Jordan,
      Countries.Oman,
      Countries.Chile,
      Countries.Brazil,
      Countries.Argentina,
      Countries.Mexica
    };
    foreach (KeyValuePair<Countries, Country> keyValuePair in list)
    {
      if (gameState.playerCountry == Countries.USSR)
      {
        Countries? puppetOf = keyValuePair.Value.puppetOf;
        Countries countries = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && keyValuePair.Value.puppetType < Country.PuppetType.PuppetOtherState)
          goto label_23;
      }
      if (gameState.countries[keyValuePair.Key].economyAlliance != Country.EconomyAllianceType.TiesDisruption)
        goto label_24;
label_23:
      CountryUtils.TickSubjectsLeader(gameState, keyValuePair.Key);
label_24:
      if (keyValuePair.Value.isCoupAvailable)
        CountryUtils.RealizeCoupAI(gameState, keyValuePair.Key, keyValuePair.Value, (float) fraCountries, (float) chiCountries, (float) briCountries, (float) sovCountries, (float) usaCountries);
      List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
      if (CountryUtils.IsBotCountryMultyParty(keyValuePair.Value) && keyValuePair.Key != Countries.USA && keyValuePair.Key != Countries.California && keyValuePair.Key != Countries.NeoUSA && keyValuePair.Key != Countries.China && keyValuePair.Key != Countries.USSR && !republicsOfPlayerKeys.Contains(keyValuePair.Key) && keyValuePair.Key != Countries.India && keyValuePair.Key != Countries.Japan && keyValuePair.Key != Countries.SouthKorea)
        CountryUtils.RealizeElectionsAI(gameRules, gameState, keyValuePair.Key, keyValuePair.Value, (float) proNATOcount, (float) sovCountries);
      if (keyValuePair.Key != Countries.USA && keyValuePair.Key != Countries.USSR && keyValuePair.Key != gameState.playerCountry)
        CountryUtils.ChangeAmericanBase(gameRules, gameState, keyValuePair.Value.rulingPartyName, keyValuePair.Value);
      Dictionary<Countries, DiplomacyButtonState> dictionary;
      if (countriesSet.Contains(keyValuePair.Key) && (double) keyValuePair.Value.ForeignPolicyVector > 50.0 && (!gameState.activeDiplomacyButtons.TryGetValue(123, out dictionary) || !dictionary.ContainsKey(keyValuePair.Key)))
        keyValuePair.Value.ForeignPolicyVector -= 2.5f;
    }
    CountryUtils.EffectsFromMajorEuropeCountries(gameRules, gameState);
    CountryUtils.RealizeFederalStatesAI(gameState);
    CountryUtils.TickLeavePlayerAlliance(gameState);
    if (gameState.playerCountry != Countries.USA && gameState.countries[Countries.USA].activeInGame && (gameState.americanPresident == AmericanPresident.Trump || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS))
      CountryUtils.RealizeUSAI(gameState);
    EventUtils.UpdateCountryBoundaries(gameState);
  }

  private static int MakeLowerThresholdRelationsForCountry(GameState gameState, Countries country)
  {
    int num = CountryUtils.GetLowerThreshold(CountryUtils.HandleStandartLowerThresholdForRelations(gameState, country), CountryUtils.HandleLowerThresholdForRelationsByCountry(gameState, country)).Item1;
    return num < 0 ? -1 : num;
  }

  public static bool IsBotCountryMultyParty(Country country)
  {
    return new List<Country.GovernmentType>()
    {
      Country.GovernmentType.DemocraticSocialism,
      Country.GovernmentType.SocialDemocracy,
      Country.GovernmentType.Centrism,
      Country.GovernmentType.LiberalConservative,
      Country.GovernmentType.LiberalProgressive,
      Country.GovernmentType.PopulistConservative,
      Country.GovernmentType.ClassicalLiberalism,
      Country.GovernmentType.LiberalCorporativism
    }.Contains(country.governmentType.Value);
  }

  private static int MakeUpperThresholdRelationsForCountry(GameState gameState, Countries country)
  {
    int num = CountryUtils.GetUpperThreshold(CountryUtils.HandleStandartUpperThresholdForRelations(gameState, country), CountryUtils.HandleUpperThresholdForRelationsByCountry(gameState, country)).Item1;
    return num < 0 ? -1 : num;
  }

  private static int MakeLowerThresholdLiberalizationForCountry(
    GameState gameState,
    Countries country)
  {
    int num = CountryUtils.HandleLowerThresholdForLiberalizationByCountry(gameState, country).Item1;
    return num < 0 ? -1 : num;
  }

  private static int MakeUpperThresholdLiberalizationForCountry(
    GameState gameState,
    Countries country)
  {
    int num = CountryUtils.HandleUpperThresholdForLiberalizationByCountry(gameState, country).Item1;
    return num < 0 ? -1 : num;
  }

  private static int MakeUpperThresholdDipVectorForCountry(GameState gameState, Countries country)
  {
    int num = CountryUtils.GetUpperThreshold(CountryUtils.HandleUpperThresholdForDipVectorByUSPresident(gameState, country), CountryUtils.HandleStandartUpperThresholdForDipVector(gameState, country), CountryUtils.HandleUpperThresholdForDipVectorByCountry(gameState, country)).Item1;
    return num < 0 ? -1 : num;
  }

  private static int MakeLowerThresholdDipVectorForCountry(GameState gameState, Countries country)
  {
    int num = CountryUtils.GetLowerThreshold(CountryUtils.HandleStandartLowerThresholdForDipVector(gameState, country), CountryUtils.HandleLowerThresholdForDipVectorByCountry(gameState, country)).Item1;
    return num < 0 ? -1 : num;
  }

  public static void MakeBoundaryForCountry(GameState gameState)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame)))
    {
      Countries countries;
      Country country1;
      keyValuePair.Deconstruct(ref countries, ref country1);
      Countries country2 = countries;
      CountryUtils.MakeBoundaryForCountry(gameState, country2);
    }
  }

  public static void MakeBoundaryForCountry(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    float a1 = country1.RelationshipWithPlayer;
    float a2 = country1.ForeignPolicyVector;
    float a3 = country1.LiberalizationVector;
    int b1 = CountryUtils.MakeLowerThresholdDipVectorForCountry(gameState, country);
    int b2 = CountryUtils.MakeUpperThresholdDipVectorForCountry(gameState, country);
    int num1 = CountryUtils.MakeLowerThresholdLiberalizationForCountry(gameState, country);
    int num2 = CountryUtils.MakeUpperThresholdLiberalizationForCountry(gameState, country);
    int b3 = CountryUtils.MakeLowerThresholdRelationsForCountry(gameState, country);
    int b4 = CountryUtils.MakeUpperThresholdRelationsForCountry(gameState, country);
    if (b1 >= 0)
      a2 = Mathf.Max(a2, (float) b1);
    if (b2 >= 0)
      a2 = Mathf.Min(a2, (float) b2);
    if (num1 >= 0)
      a3 = Mathf.Max(a3, (float) CountryUtils.MakeLowerThresholdLiberalizationForCountry(gameState, country));
    if (num2 >= 0)
      a3 = Mathf.Min(a3, (float) CountryUtils.MakeUpperThresholdLiberalizationForCountry(gameState, country));
    if (b3 >= 0)
      a1 = Mathf.Max(a1, (float) b3);
    if (b4 >= 0)
      a1 = Mathf.Min(a1, (float) b4);
    country1.LiberalizationVector = a3;
    country1.RelationshipWithPlayer = a1;
    country1.ForeignPolicyVector = a2;
  }

  private static void ChangeRulingPartyNameForPlayerSubjects(GameState gameState)
  {
    Country country = gameState.countries[gameState.playerCountry];
    Factions key = gameState.factionsStates.FirstOrDefault<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (f => gameState.partyStates[f.Key].playersAlly)).Key;
    int partyNameForFaction = (int) CountryUtils.GetPartyNameForFaction(gameState, key);
    country.rulingPartyName = (Country.PartyName) partyNameForFaction;
  }

  private static Country.PartyName GetPartyNameForFaction(GameState gameState, Factions faction)
  {
    if (gameState.partyStates[faction].nameType == 3)
      return Country.PartyName.CommunistParty;
    switch (faction)
    {
      case Factions.SocialPatriot:
        return Country.PartyName.LeftNationalismParty;
      case Factions.NeoTrotskyist:
        return Country.PartyName.SocialistParty;
      case Factions.NeoStalinist:
        return Country.PartyName.CommunistParty;
      case Factions.Conservative:
        return Country.PartyName.CommunistParty;
      case Factions.Moderate:
        return Country.PartyName.SocialistParty;
      case Factions.Reformist:
        return Country.PartyName.SocialDemocracyParty;
      case Factions.LiberalDemocracy:
        return Country.PartyName.LiberalProgressiveParty;
      case Factions.NationalLiberal:
        return Country.PartyName.PopulistConservativeParty;
      default:
        throw new ArgumentException($"Unknown faction: {faction}");
    }
  }

  public static void RealizeFederalStatesAI(GameState gameState)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    Country country1 = gameState.countries[gameState.playerCountry];
    GameRules gameRules = GameStateManager.inst.GameRules;
    CountryUtils.ChangeRulingPartyNameForPlayerSubjects(gameState);
    Dictionary<string, List<Country.GovernmentType>> govTypeLists = new Dictionary<string, List<Country.GovernmentType>>()
    {
      ["authoritarian_left"] = gameRules.authoritarian_left.ToList<Country.GovernmentType>(),
      ["authoritarian_right"] = gameRules.authoritarian_right.ToList<Country.GovernmentType>(),
      ["liberal_left"] = gameRules.liberal_left.ToList<Country.GovernmentType>(),
      ["liberal_right"] = gameRules.liberal_right.ToList<Country.GovernmentType>()
    };
    foreach (Countries key in republicsOfPlayerKeys)
    {
      Country country2 = gameState.countries[key];
      if (country2.puppetType < Country.PuppetType.EqualState)
        CountryUtils.ApplyPuppetGovernment(country2, gameState);
      else
        CountryUtils.ProcessEqualStateGovernment(country2, country1, govTypeLists);
      if (country2.stateOfEmergency > 0)
        ++country2.stateOfEmergency;
    }
  }

  private static void ApplyPuppetGovernment(Country state, GameState gameState)
  {
    Country country = gameState.countries[state.puppetOf.Value];
    state.governmentType = country.governmentType;
    state.rulingPartyName = country.rulingPartyName;
  }

  private static void ProcessEqualStateGovernment(
    Country state,
    Country playerCountry,
    Dictionary<string, List<Country.GovernmentType>> govTypeLists)
  {
    switch (state.leaderType)
    {
      case Country.LeaderType.Loyal:
        state.governmentType = playerCountry.governmentType;
        state.rulingPartyName = playerCountry.rulingPartyName;
        break;
      case Country.LeaderType.Moderate:
        CountryUtils.ApplyModerateGovernment(state, playerCountry, govTypeLists);
        break;
      case Country.LeaderType.Separatist:
        CountryUtils.ApplySeparatistGovernment(state, playerCountry, govTypeLists);
        break;
    }
  }

  private static void ApplyModerateGovernment(
    Country state,
    Country playerCountry,
    Dictionary<string, List<Country.GovernmentType>> govTypeLists)
  {
    Country.GovernmentType governmentType = playerCountry.governmentType.Value;
    string key = (string) null;
    foreach (KeyValuePair<string, List<Country.GovernmentType>> govTypeList in govTypeLists)
    {
      if (govTypeList.Value.Contains(governmentType))
      {
        key = govTypeList.Key;
        break;
      }
    }
    if (key == null)
      return;
    List<Country.GovernmentType> govTypeList1 = govTypeLists[key];
    govTypeList1.Remove(governmentType);
    if (govTypeList1.Count <= 0)
      return;
    state.governmentType = new Country.GovernmentType?(govTypeList1[UnityEngine.Random.Range(0, govTypeList1.Count)]);
    state.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(state.governmentType.Value);
  }

  private static void ApplySeparatistGovernment(
    Country state,
    Country playerCountry,
    Dictionary<string, List<Country.GovernmentType>> govTypeLists)
  {
    Country.GovernmentType governmentType = playerCountry.governmentType.Value;
    bool flag1 = govTypeLists["authoritarian_left"].Contains(governmentType) || govTypeLists["liberal_left"].Contains(governmentType);
    bool flag2 = govTypeLists["authoritarian_left"].Contains(state.governmentType.Value) || govTypeLists["liberal_left"].Contains(state.governmentType.Value);
    Debug.Log((object) "привет!");
    if (flag1 != flag2)
      return;
    Debug.Log((object) "привет! 2");
    string key = flag1 ? "liberal_right" : "liberal_left";
    List<Country.GovernmentType> govTypeList = govTypeLists[key];
    if (govTypeList.Count <= 0)
      return;
    state.governmentType = new Country.GovernmentType?(govTypeList[UnityEngine.Random.Range(0, govTypeList.Count)]);
    state.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(state.governmentType.Value);
  }

  private static void RealizeSEVAI(GameState gameState)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    HashSet<Country.GovernmentType> democratic = gameRules.liberal_left.Union<Country.GovernmentType>((IEnumerable<Country.GovernmentType>) gameRules.liberal_right).ToHashSet<Country.GovernmentType>();
    democratic.Add(Country.GovernmentType.LiberalConservative);
    HashSet<Country.PartyName> partyDemocratic = new HashSet<Country.PartyName>()
    {
      Country.PartyName.CentristParty,
      Country.PartyName.ClassicalLiberalismParty,
      Country.PartyName.LiberalConservativeParty,
      Country.PartyName.LiberalProgressiveParty,
      Country.PartyName.CentristParty,
      Country.PartyName.SocialDemocracyParty
    };
    bool flag1 = democratic.Contains(gameState.countries[gameState.playerCountry].governmentType.Value);
    float val1 = 0.2f * (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (!cou.Value.activeInGame || !CountryUtils.ShouldLibVectorBeDisplayed(gameState, cou.Key) || cou.Key == gameState.playerCountry)
        return false;
      return partyDemocratic.Contains(cou.Value.rulingPartyName) || democratic.Contains(cou.Value.governmentType.Value);
    }));
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && CountryUtils.ShouldLibVectorBeDisplayed(gameState, cou.Key) && cou.Key != gameState.playerCountry)))
    {
      bool flag2 = !democratic.Contains(keyValuePair.Value.governmentType.Value);
      if (flag2)
      {
        keyValuePair.Value.LiberalizationVector += Math.Min(val1, 3f);
        if (flag1)
          keyValuePair.Value.LiberalizationVector += 0.25f;
      }
      else if (!flag2)
      {
        keyValuePair.Value.LiberalizationVector -= 2f;
        if (flag1)
          --keyValuePair.Value.LiberalizationVector;
      }
    }
  }

  private static void SetPuppetState(
    Country country,
    Countries? puppetOf,
    Country.PuppetType puppetType)
  {
    country.puppetOf = puppetOf;
    country.puppetType = puppetType;
  }

  public static float GetInternationalDepartmentEffectForDiplomacyVector(
    GameState gameState,
    int doctrineNumber = -1,
    AbstractDoctrine.DoctrineBranchType doctrineBranch = AbstractDoctrine.DoctrineBranchType.TopRight)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.InternationalDepartment];
    int num = doctrineNumber >= 0 ? doctrineNumber : doctrine.number;
    AbstractDoctrine.DoctrineBranchType doctrineBranchType = doctrineBranch != AbstractDoctrine.DoctrineBranchType.TopRight ? doctrineBranch : doctrine.branch;
    if (doctrineBranchType == AbstractDoctrine.DoctrineBranchType.Top)
      return (float) (0.20000000298023224 * (double) (num + 1) + 0.20000000298023224);
    if (doctrineBranchType == AbstractDoctrine.DoctrineBranchType.Central || doctrineBranchType == AbstractDoctrine.DoctrineBranchType.BottomLeft && num == 0)
      return 0.2f;
    return doctrineBranchType == AbstractDoctrine.DoctrineBranchType.BottomLeft && num == 1 ? 0.5f : 0.0f;
  }

  public static float GetInternationalDepartmentEffectForEconomicalStability(
    GameState gameState,
    int doctrineNumber = -1,
    AbstractDoctrine.DoctrineBranchType doctrineBranch = AbstractDoctrine.DoctrineBranchType.TopRight)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.InternationalDepartment];
    int num = doctrineNumber >= 0 ? doctrineNumber : doctrine.number;
    switch (doctrineBranch != AbstractDoctrine.DoctrineBranchType.TopRight ? doctrineBranch : doctrine.branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        return 0.5f;
      case AbstractDoctrine.DoctrineBranchType.Top:
        return (float) (0.5 * (double) (num + 1) + 0.5);
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        return -0.5f * (float) (num + 1);
      default:
        return 0.0f;
    }
  }

  public static float GetInternationalDepartmentEffectForSocialStability(
    GameState gameState,
    int doctrineNumber = -1,
    AbstractDoctrine.DoctrineBranchType doctrineBranch = AbstractDoctrine.DoctrineBranchType.TopRight)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.InternationalDepartment];
    int num = doctrineNumber >= 0 ? doctrineNumber : doctrine.number;
    switch (doctrineBranch != AbstractDoctrine.DoctrineBranchType.TopRight ? doctrineBranch : doctrine.branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        return 0.5f;
      case AbstractDoctrine.DoctrineBranchType.Top:
        return (float) (0.5 * (double) (num + 1) + 0.5);
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        return -0.5f * (float) (num + 1);
      default:
        return 0.0f;
    }
  }

  public static float GetDiplomacyLineEffectForSocialStability(
    GameState gameState,
    int doctrineNumber = -1,
    AbstractDoctrine.DoctrineBranchType doctrineBranch = AbstractDoctrine.DoctrineBranchType.TopRight)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.DiplomacyLine];
    int num = doctrineNumber >= 0 ? doctrineNumber : doctrine.number;
    switch (doctrineBranch != AbstractDoctrine.DoctrineBranchType.TopRight ? doctrineBranch : doctrine.branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        return 0.0f;
      case AbstractDoctrine.DoctrineBranchType.Top:
        return (float) (num + 1) * 0.5f;
      default:
        return (float) (num + 1) * -0.5f;
    }
  }

  public static void UpdateThirdWorldGovernmentType(
    Country country,
    Country.GovernmentType currentGovType)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    List<Country.GovernmentType> list1 = gameRules.authoritarian_left.ToList<Country.GovernmentType>();
    List<Country.GovernmentType> list2 = gameRules.authoritarian_right.ToList<Country.GovernmentType>();
    List<Country.GovernmentType> list3 = gameRules.liberal_left.ToList<Country.GovernmentType>();
    List<Country.GovernmentType> list4 = gameRules.liberal_right.ToList<Country.GovernmentType>();
    list3.Remove(Country.GovernmentType.ConstructingCommunism);
    if (list1.Contains(currentGovType))
    {
      list1.Remove(currentGovType);
      country.governmentType = new Country.GovernmentType?(list1[UnityEngine.Random.Range(0, list1.Count)]);
    }
    else if (list2.Contains(currentGovType))
    {
      list2.Remove(currentGovType);
      country.governmentType = new Country.GovernmentType?(list2[UnityEngine.Random.Range(0, list2.Count)]);
    }
    else if (list3.Contains(currentGovType))
    {
      list3.Remove(currentGovType);
      list3.Remove(Country.GovernmentType.ConstructingCommunism);
      country.governmentType = new Country.GovernmentType?(list3[UnityEngine.Random.Range(0, list3.Count)]);
    }
    else
    {
      list4.Remove(currentGovType);
      country.governmentType = new Country.GovernmentType?(list4[UnityEngine.Random.Range(0, list4.Count)]);
    }
    country.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country.governmentType.Value);
  }

  public static void ChangeAmericanBase(
    GameRules gameRules,
    GameState gameState,
    Country.PartyName newRulingParty,
    Country countryValue)
  {
    List<Country.PartyName> partyNameList1 = new List<Country.PartyName>()
    {
      Country.PartyName.CommunistParty,
      Country.PartyName.SocialistParty,
      Country.PartyName.LeftNationalismParty,
      Country.PartyName.LeftPragmatismParty,
      Country.PartyName.PopulistConservativeParty,
      Country.PartyName.RightPopulismParty
    };
    List<Country.PartyName> partyNameList2 = new List<Country.PartyName>()
    {
      Country.PartyName.LiberalConservativeParty,
      Country.PartyName.CentristParty,
      Country.PartyName.MarketAuthoritarianParty,
      Country.PartyName.ReactonaryAuthoritarianParty,
      Country.PartyName.LiberalCorporativismParty,
      Country.PartyName.ClassicalLiberalismParty
    };
    if (countryValue.militaryAlliance == Country.MilitaryAllianceType.NATO || countryValue.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)
    {
      if (partyNameList1.Contains(newRulingParty) && countryValue.hasBase == Country.BasesType.American || gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO)
        countryValue.hasBase = Country.BasesType.None;
      else if (partyNameList2.Contains(newRulingParty) && countryValue.hasBase != Country.BasesType.American)
        countryValue.hasBase = Country.BasesType.American;
      if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
        return;
      List<Country.PartyName> partyNameList3 = new List<Country.PartyName>();
      partyNameList3.Add(Country.PartyName.CommunistParty);
      partyNameList3.Add(Country.PartyName.SocialistParty);
      partyNameList3.Add(Country.PartyName.LeftNationalismParty);
      partyNameList3.Add(Country.PartyName.LeftPragmatismParty);
      List<Country.PartyName> partyNameList4 = new List<Country.PartyName>()
      {
        Country.PartyName.PopulistConservativeParty,
        Country.PartyName.RightPopulismParty,
        Country.PartyName.ReactonaryAuthoritarianParty
      };
      if (partyNameList3.Contains(newRulingParty) && (gameRules.authoritarian_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || gameRules.liberal_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value)))
      {
        countryValue.militaryAlliance = Country.MilitaryAllianceType.None;
      }
      else
      {
        if (!partyNameList4.Contains(newRulingParty) || !gameRules.authoritarian_right.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) && !gameRules.liberal_right.Contains(gameState.countries[gameState.playerCountry].governmentType.Value))
          return;
        countryValue.militaryAlliance = Country.MilitaryAllianceType.None;
      }
    }
    else
    {
      if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.AACS || countryValue.isCoupAvailable || countryValue.economyAlliance == Country.EconomyAllianceType.COMECON || countryValue.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || countryValue.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
        return;
      if (countryValue.puppetOf.HasValue)
      {
        Countries? puppetOf = gameState.countries[countryValue.puppetOf.Value].puppetOf;
        Countries countries = Countries.USA;
        if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
          return;
      }
      if ((double) countryValue.ForeignPolicyVector < 25.0)
      {
        countryValue.puppetOf = new Countries?(Countries.USA);
        if ((double) countryValue.ForeignPolicyVector < 5.0)
          countryValue.puppetType = Country.PuppetType.PuppetOtherState;
        else
          countryValue.puppetType = Country.PuppetType.UnderInfluence;
      }
      else
      {
        if (!partyNameList1.Contains(countryValue.rulingPartyName) || (double) countryValue.ForeignPolicyVector <= 50.0)
          return;
        countryValue.puppetOf = new Countries?();
        countryValue.puppetType = Country.PuppetType.None;
      }
    }
  }

  public static Country.GovernmentType ChangeStateSystemByElectedParty(
    Country.PartyName newRulingParty)
  {
    Country.GovernmentType governmentType;
    switch (newRulingParty)
    {
      case Country.PartyName.CommunistParty:
        governmentType = Country.GovernmentType.SocialistReformism;
        break;
      case Country.PartyName.SocialistParty:
        governmentType = Country.GovernmentType.DemocraticSocialism;
        break;
      case Country.PartyName.LeftNationalismParty:
        governmentType = Country.GovernmentType.SocialismNationalSpecific;
        break;
      case Country.PartyName.LeftPragmatismParty:
        governmentType = Country.GovernmentType.LeftPragmatism;
        break;
      case Country.PartyName.SocialDemocracyParty:
        governmentType = Country.GovernmentType.SocialDemocracy;
        break;
      case Country.PartyName.CentristParty:
        governmentType = Country.GovernmentType.Centrism;
        break;
      case Country.PartyName.LiberalConservativeParty:
        governmentType = Country.GovernmentType.LiberalConservative;
        break;
      case Country.PartyName.LiberalProgressiveParty:
        governmentType = Country.GovernmentType.LiberalProgressive;
        break;
      case Country.PartyName.PopulistConservativeParty:
        governmentType = Country.GovernmentType.PopulistConservative;
        break;
      case Country.PartyName.RightPopulismParty:
        governmentType = Country.GovernmentType.RightPopulism;
        break;
      case Country.PartyName.MarketAuthoritarianParty:
        governmentType = Country.GovernmentType.LiberalCorporativism;
        break;
      case Country.PartyName.ReactonaryAuthoritarianParty:
        governmentType = Country.GovernmentType.ReactonaryAuthoritarian;
        break;
      case Country.PartyName.ClassicalLiberalismParty:
        governmentType = Country.GovernmentType.ClassicalLiberalism;
        break;
      default:
        governmentType = Country.GovernmentType.LiberalCorporativism;
        break;
    }
    return governmentType;
  }

  public static List<Countries> GetCountriesParticipatingInElections(GameState gameState)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)).Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.zoneType == Country.ZoneType.WestEurope && c.Value.puppetType >= Country.PuppetType.EqualState)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
  }

  public static int GetProNatoCount(GameState gameState)
  {
    IEnumerable<KeyValuePair<Countries, Country>> source = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame));
    int num = source.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.Britain;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    return source.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })) + num;
  }

  public static int GetSovCount(GameState gameState)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)).Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
  }

  public static Dictionary<Country.PartyName, float> ElectionsAICounter(
    GameRules gameRules,
    GameState gameState,
    Countries Key,
    Country Value,
    float proNATOcount,
    float sovCountries)
  {
    Dictionary<Country.PartyName, float> dictionary1 = new Dictionary<Country.PartyName, float>()
    {
      {
        Country.PartyName.CommunistParty,
        0.0f
      },
      {
        Country.PartyName.SocialistParty,
        0.0f
      },
      {
        Country.PartyName.LeftNationalismParty,
        0.0f
      },
      {
        Country.PartyName.LeftPragmatismParty,
        0.0f
      },
      {
        Country.PartyName.SocialDemocracyParty,
        0.0f
      },
      {
        Country.PartyName.CentristParty,
        0.0f
      },
      {
        Country.PartyName.LiberalConservativeParty,
        0.0f
      },
      {
        Country.PartyName.LiberalProgressiveParty,
        0.0f
      },
      {
        Country.PartyName.PopulistConservativeParty,
        0.0f
      },
      {
        Country.PartyName.RightPopulismParty,
        0.0f
      },
      {
        Country.PartyName.MarketAuthoritarianParty,
        0.0f
      },
      {
        Country.PartyName.ReactonaryAuthoritarianParty,
        0.0f
      },
      {
        Country.PartyName.ClassicalLiberalismParty,
        0.0f
      },
      {
        Country.PartyName.LiberalCorporativismParty,
        0.0f
      },
      {
        Country.PartyName.None,
        0.0f
      }
    };
    if ((double) proNATOcount <= 0.0)
      proNATOcount = 1f;
    if ((double) sovCountries <= 0.0)
      sovCountries = 1f;
    if ((double) Value.ForeignPolicyVector < 50.0)
    {
      Countries? puppetOf = Value.puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
      {
        if (Value.puppetOf.HasValue)
        {
          dictionary1[gameState.countries[Value.puppetOf.Value].rulingPartyName] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 50.0);
          if (gameState.countries[Value.puppetOf.Value].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
            dictionary1[gameState.countries[Value.puppetOf.Value].rulingPartyName + 1] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 100.0);
          if (gameState.countries[Value.puppetOf.Value].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
          {
            dictionary1[gameState.countries[Value.puppetOf.Value].rulingPartyName - 1] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 100.0);
            goto label_20;
          }
          goto label_20;
        }
        dictionary1[gameState.countries[Countries.USA].rulingPartyName] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 50.0);
        if (gameState.countries[Countries.USA].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
          dictionary1[gameState.countries[Countries.USA].rulingPartyName + 1] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 100.0);
        if (gameState.countries[Countries.USA].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
        {
          dictionary1[gameState.countries[Countries.USA].rulingPartyName - 1] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 100.0);
          goto label_20;
        }
        goto label_20;
      }
    }
    if ((double) Value.ForeignPolicyVector > 50.0)
    {
      dictionary1[gameState.countries[Countries.USSR].rulingPartyName] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 50.0);
      if (gameState.countries[Countries.USSR].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
        dictionary1[gameState.countries[Countries.USSR].rulingPartyName + 1] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 100.0);
      if (gameState.countries[Countries.USSR].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
        dictionary1[gameState.countries[Countries.USSR].rulingPartyName - 1] += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 100.0);
    }
label_20:
    if (Value.puppetOf.HasValue)
    {
      dictionary1[gameState.countries[Value.puppetOf.Value].rulingPartyName] += 3f;
      if (gameState.countries[Value.puppetOf.Value].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
        dictionary1[gameState.countries[Value.puppetOf.Value].rulingPartyName + 1]++;
      if (gameState.countries[Value.puppetOf.Value].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
        dictionary1[gameState.countries[Value.puppetOf.Value].rulingPartyName - 1]++;
    }
    foreach (Country country in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.zoneType == Value.zoneType)).Select<KeyValuePair<Countries, Country>, Country>((Func<KeyValuePair<Countries, Country>, Country>) (c => c.Value)).ToList<Country>())
    {
      if (country.rulingPartyName != Country.PartyName.None)
        dictionary1[country.rulingPartyName]++;
    }
    if ((double) proNATOcount > (double) sovCountries)
    {
      float num = proNATOcount / sovCountries;
      dictionary1[gameState.countries[Countries.USA].rulingPartyName] += num;
      if (gameState.countries[Countries.USA].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
        dictionary1[gameState.countries[Countries.USA].rulingPartyName + 1] += num / 2f;
      if (gameState.countries[Countries.USA].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
        dictionary1[gameState.countries[Countries.USA].rulingPartyName - 1] += num / 2f;
    }
    else
    {
      float num = sovCountries / proNATOcount;
      dictionary1[gameState.countries[Countries.USSR].rulingPartyName] += num;
      if (gameState.countries[Countries.USSR].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
        dictionary1[gameState.countries[Countries.USSR].rulingPartyName + 1] += num / 2f;
      if (gameState.countries[Countries.USSR].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
        dictionary1[gameState.countries[Countries.USSR].rulingPartyName - 1] += num / 2f;
    }
    if (Value.militaryAlliance == Country.MilitaryAllianceType.NATO || Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || Value.militaryAlliance == Country.MilitaryAllianceType.AACS || Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].militaryAlliance == Country.MilitaryAllianceType.NATO || Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].militaryAlliance == Country.MilitaryAllianceType.AACS)
    {
      dictionary1[Country.PartyName.SocialDemocracyParty] += 2f;
      dictionary1[Country.PartyName.CentristParty] += 2f;
      ++dictionary1[Country.PartyName.LiberalConservativeParty];
      dictionary1[Country.PartyName.LiberalProgressiveParty] += 2f;
      ++dictionary1[Country.PartyName.ClassicalLiberalismParty];
      if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS)
      {
        dictionary1[Country.PartyName.LiberalConservativeParty] += 2f;
        ++dictionary1[Country.PartyName.PopulistConservativeParty];
        ++dictionary1[Country.PartyName.RightPopulismParty];
        ++dictionary1[Country.PartyName.MarketAuthoritarianParty];
        ++dictionary1[Country.PartyName.ReactonaryAuthoritarianParty];
        ++dictionary1[Country.PartyName.LiberalCorporativismParty];
      }
    }
    else if (Value.economyAlliance == Country.EconomyAllianceType.COMECON || Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].economyAlliance == Country.EconomyAllianceType.COMECON || Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
    {
      dictionary1[gameState.countries[Countries.USSR].rulingPartyName] += 2f;
      if (gameState.countries[Countries.USSR].rulingPartyName + 1 < (Country.PartyName) dictionary1.Count)
        dictionary1[gameState.countries[Countries.USSR].rulingPartyName + 1]++;
      if (gameState.countries[Countries.USSR].rulingPartyName - 1 > ~Country.PartyName.CommunistParty)
        dictionary1[gameState.countries[Countries.USSR].rulingPartyName - 1]++;
    }
    if (Value.economyAlliance == Country.EconomyAllianceType.EU || Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].economyAlliance == Country.EconomyAllianceType.EU)
    {
      ++dictionary1[Country.PartyName.SocialDemocracyParty];
      ++dictionary1[Country.PartyName.CentristParty];
      ++dictionary1[Country.PartyName.LiberalConservativeParty];
      ++dictionary1[Country.PartyName.LiberalProgressiveParty];
      ++dictionary1[Country.PartyName.ClassicalLiberalismParty];
    }
    if (Value.zoneType == Country.ZoneType.WestEurope || Value.zoneType == Country.ZoneType.EastEurope)
    {
      if (Key != Countries.Britain)
        dictionary1[gameState.countries[Countries.Britain].rulingPartyName]++;
      if (Key != Countries.France)
        dictionary1[gameState.countries[Countries.France].rulingPartyName]++;
      if (Key != Countries.Italy)
        dictionary1[gameState.countries[Countries.Italy].rulingPartyName]++;
      if (Key != Countries.FRG && gameState.countries.ContainsKey(Countries.FRG) && gameState.countries[Countries.FRG].activeInGame)
        dictionary1[gameState.countries[Countries.FRG].rulingPartyName]++;
      if (Key != Countries.UnitedGermany && Key != Countries.UnitedGermanyAustria)
      {
        if (gameState.countries.ContainsKey(Countries.UnitedGermany) && gameState.countries[Countries.UnitedGermany].activeInGame)
          dictionary1[gameState.countries[Countries.UnitedGermany].rulingPartyName]++;
        if (gameState.countries.ContainsKey(Countries.UnitedGermanyAustria) && gameState.countries[Countries.UnitedGermanyAustria].activeInGame)
          dictionary1[gameState.countries[Countries.UnitedGermanyAustria].rulingPartyName]++;
      }
    }
    CountryUtils.AddWeightForMajors(gameRules, gameState, dictionary1, Key, Value);
    dictionary1[Country.PartyName.None] = 0.0f;
    if (gameState?.acceptedDiplomacyButtons != null)
    {
      Country.PartyName key = dictionary1.OrderByDescending<KeyValuePair<Country.PartyName, float>, float>((Func<KeyValuePair<Country.PartyName, float>, float>) (x => x.Value)).FirstOrDefault<KeyValuePair<Country.PartyName, float>>().Key;
      Country.PartyName? nullable1 = new Country.PartyName?();
      Country.PartyName rulingPartyName = gameState.countries[Key].rulingPartyName;
      int fromGovernmentType = (int) CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[gameState.playerCountry].governmentType.Value);
      if (CountryUtils.GetSupportedParty(gameState, Key).HasValue)
      {
        Country.PartyName? supportedParty = CountryUtils.GetSupportedParty(gameState, Key);
        double num1 = (double) dictionary1[supportedParty.Value];
        float num2 = dictionary1[rulingPartyName];
        float num3 = dictionary1[key];
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary2;
        Country.PartyName? nullable2;
        if (gameState.acceptedDiplomacyButtons.TryGetValue(109, out dictionary2) && dictionary2.ContainsKey(Key))
        {
          dictionary1[supportedParty.Value]++;
          nullable2 = supportedParty;
          Country.PartyName partyName = key;
          if (!(nullable2.GetValueOrDefault() == partyName & nullable2.HasValue))
            dictionary1[key] -= num3 * 0.25f;
        }
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary3;
        if (gameState.acceptedDiplomacyButtons.TryGetValue(110, out dictionary3) && dictionary3.ContainsKey(Key))
        {
          dictionary1[supportedParty.Value]++;
          nullable2 = supportedParty;
          Country.PartyName partyName = rulingPartyName;
          if (!(nullable2.GetValueOrDefault() == partyName & nullable2.HasValue))
            dictionary1[rulingPartyName] -= num2 * 0.25f;
        }
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary4;
        if (gameState.acceptedDiplomacyButtons.TryGetValue(111, out dictionary4) && dictionary4.ContainsKey(Key))
        {
          dictionary1[supportedParty.Value]++;
          nullable2 = supportedParty;
          Country.PartyName partyName = key;
          if (!(nullable2.GetValueOrDefault() == partyName & nullable2.HasValue))
            dictionary1[key] -= num3 * 0.25f;
        }
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary5;
        if (gameState.acceptedDiplomacyButtons.TryGetValue(108, out dictionary5) && dictionary5.ContainsKey(Key))
        {
          dictionary1[supportedParty.Value]++;
          dictionary1[supportedParty.Value] += dictionary1[supportedParty.Value] * 0.25f;
        }
      }
    }
    return CountryUtils.DetermineDominantParties(Key, dictionary1);
  }

  public static Country.PartyName? GetSupportedParty(GameState gameState, Countries country)
  {
    List<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>> list = gameState.acceptedDiplomacyButtons.Where<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>((Func<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>, bool>) (b =>
    {
      if (b.Key <= 111 || b.Key >= 123)
        return false;
      Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary = b.Value;
      // ISSUE: explicit non-virtual call
      return dictionary != null && __nonvirtual (dictionary.ContainsKey(country));
    })).ToList<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>();
    if (list.Any<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>())
    {
      if (!new HashSet<Countries>()
      {
        Countries.UnitedGermany,
        Countries.FRG,
        Countries.Italy,
        Countries.France,
        Countries.Britain
      }.Contains(country))
        return new Country.PartyName?(CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[gameState.playerCountry].governmentType.Value));
      DiplomacyAcceptedButtonState acceptedButtonState;
      if (list.First<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>().Value.TryGetValue(country, out acceptedButtonState) && acceptedButtonState != null)
        return new Country.PartyName?((Country.PartyName) acceptedButtonState.level);
    }
    return new Country.PartyName?();
  }

  public static bool IsElectionsAIDate(
    Countries Key,
    Country Value,
    int currentYear,
    int currentMonth)
  {
    (int year, int month) = CountryUtils.GetElectionsAIDate(Key, Value, currentYear, currentMonth);
    return year == currentYear && month == currentMonth;
  }

  public static (int year, int month) GetElectionsAIDate(
    Countries Key,
    Country Value,
    int currentYear,
    int currentMonth)
  {
    int num1 = (int) Key % 12 == 0 ? 12 : (int) Key % 12;
    int num2 = 0;
    int num3 = num1;
    for (int index = currentYear; index < currentYear + 10; ++index)
    {
      if (Key != Countries.Britain && Key != Countries.France && Key != Countries.Italy && Key != Countries.FRG)
        num2 = index == currentYear || (int) (index - Key) % 4 != 0 ? ((int) (index - Key) % 4 != 0 || currentMonth > num3 ? 0 : index) : index;
      else if (Key != Countries.France)
        num2 = index == currentYear || (index - 1983) % 4 != 0 ? ((index - 1983) % 4 != 0 || currentMonth > num3 ? 0 : index) : index;
      else if (Key == Countries.France)
        num2 = index == currentYear || (index - 1984) % 2 != 0 ? ((index - 1984) % 2 != 0 || currentMonth > num3 ? 0 : index) : index;
      if (num2 != 0)
        break;
    }
    return (num2, num3);
  }

  public static void RealizeElectionsAI(
    GameRules gameRules,
    GameState gameState,
    Countries Key,
    Country Value,
    float proNATOcount,
    float sovCountries,
    int currentYear = 0,
    int currentMonth = 0)
  {
    if (currentYear == 0 || currentMonth == 0)
    {
      currentYear = gameState.date.Year;
      currentMonth = gameState.date.Month;
    }
    if (!CountryUtils.IsElectionsAIDate(Key, Value, currentYear, currentMonth))
      return;
    Dictionary<Country.PartyName, float> source = CountryUtils.ElectionsAICounter(gameRules, gameState, Key, Value, proNATOcount, sovCountries);
    if (source.Count > 0)
    {
      Country.PartyName key = source.FirstOrDefault<KeyValuePair<Country.PartyName, float>>().Key;
      Value.rulingPartyName = key;
      Value.governmentType = new Country.GovernmentType?(CountryUtils.ChangeStateSystemByElectedParty(key));
      Country.PartyName? supportedParty = CountryUtils.GetSupportedParty(gameState, Key);
      if (supportedParty.HasValue)
      {
        int num = (int) key;
        supportedParty = CountryUtils.GetSupportedParty(gameState, Key);
        int valueOrDefault = (int) supportedParty.GetValueOrDefault();
        if (num == valueOrDefault & supportedParty.HasValue)
          Value.RelationshipWithPlayer += 5f;
      }
    }
    for (int index = 108; index < 123; ++index)
    {
      Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
      if (gameState.acceptedDiplomacyButtons.TryGetValue(index, out dictionary) && dictionary.ContainsKey(Key))
        CountryUtils.RemoveCountryAcceptedDiplomacyButton(gameState, index, Key);
    }
  }

  public static bool RemoveCountryAcceptedDiplomacyButton(
    GameState gameState,
    int buttonKey,
    Countries countryKey)
  {
    Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
    if (gameState?.acceptedDiplomacyButtons == null || !gameState.acceptedDiplomacyButtons.TryGetValue(buttonKey, out dictionary) || dictionary == null)
      return false;
    int num = dictionary.Remove(countryKey) ? 1 : 0;
    if (num == 0)
      return num != 0;
    if (dictionary.Count != 0)
      return num != 0;
    gameState.acceptedDiplomacyButtons.Remove(buttonKey);
    return num != 0;
  }

  private static void AddWeightForMajors(
    GameRules gameRules,
    GameState gameState,
    Dictionary<Country.PartyName, float> parties,
    Countries Key,
    Country Value)
  {
    bool flag1 = gameRules.authoritarian_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || gameRules.authoritarian_right.Contains(gameState.countries[gameState.playerCountry].governmentType.Value);
    bool flag2 = gameRules.authoritarian_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) || gameRules.liberal_left.Contains(gameState.countries[gameState.playerCountry].governmentType.Value);
    bool flag3 = gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS;
    switch (Key)
    {
      case Countries.France:
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.PopulistConservativeParty] + parties[Country.PartyName.RightPopulismParty] + parties[Country.PartyName.ReactonaryAuthoritarianParty];
          parties[Country.PartyName.PopulistConservativeParty] = parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
        }
        parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.MarketAuthoritarianParty] + (!flag3 || gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.WarsawPact ? 0.0f : (float) ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
        parties[Country.PartyName.MarketAuthoritarianParty] = 0.0f;
        parties[Country.PartyName.CentristParty] += (float) ((double) parties[Country.PartyName.LiberalProgressiveParty] + (double) parties[Country.PartyName.ClassicalLiberalismParty] + (double) parties[Country.PartyName.LiberalCorporativismParty] + (flag2 || gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.WarsawPact ? 0.0 : (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
        parties[Country.PartyName.LiberalProgressiveParty] = parties[Country.PartyName.ClassicalLiberalismParty] = parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.SocialDemocracyParty] += parties[Country.PartyName.LeftPragmatismParty];
          parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
        }
        parties[Country.PartyName.SocialDemocracyParty] += gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact ? (float) ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0) : 0.0f;
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
          break;
        parties[Country.PartyName.SocialistParty] += (float) ((double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.LeftNationalismParty] + (double) parties[Country.PartyName.LeftPragmatismParty] + (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0);
        parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.LeftNationalismParty] = parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
        parties[Country.PartyName.PopulistConservativeParty] += (float) ((double) parties[Country.PartyName.RightPopulismParty] + (double) parties[Country.PartyName.ReactonaryAuthoritarianParty] + (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0);
        parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
        break;
      case Countries.FRG:
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.LiberalCorporativismParty] += parties[Country.PartyName.ClassicalLiberalismParty];
          parties[Country.PartyName.ClassicalLiberalismParty] = 0.0f;
          parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.RightPopulismParty];
          parties[Country.PartyName.RightPopulismParty] = 0.0f;
        }
        else
          parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
        parties[Country.PartyName.SocialDemocracyParty] += (float) ((double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.SocialistParty] + (double) parties[Country.PartyName.LeftNationalismParty] + (double) parties[Country.PartyName.LeftPragmatismParty] + (flag2 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
        parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.SocialistParty] = parties[Country.PartyName.LeftNationalismParty] = parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          ModificatorState modificatorState;
          parties[Country.PartyName.PopulistConservativeParty] += (float) ((double) parties[Country.PartyName.MarketAuthoritarianParty] + (double) parties[Country.PartyName.ReactonaryAuthoritarianParty] + (!flag2 || gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
          parties[Country.PartyName.MarketAuthoritarianParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
        }
        else if (!flag2 & flag1)
        {
          ModificatorState modificatorState;
          parties[Country.PartyName.PopulistConservativeParty] += (float) ((double) parties[Country.PartyName.RightPopulismParty] + (double) parties[Country.PartyName.MarketAuthoritarianParty] + (double) parties[Country.PartyName.ReactonaryAuthoritarianParty] + (double) parties[Country.PartyName.ClassicalLiberalismParty] + (double) parties[Country.PartyName.LiberalCorporativismParty] + (!flag2 || gameState.activeModificators.TryGetValue(68, out modificatorState) && modificatorState.level == 1 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
          parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.MarketAuthoritarianParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = parties[Country.PartyName.ClassicalLiberalismParty] = parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
        }
        else
        {
          parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.PopulistConservativeParty];
          parties[Country.PartyName.PopulistConservativeParty] = 0.0f;
        }
        if (!flag3 || Value.militaryAlliance != Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.LiberalProgressiveParty] += parties[Country.PartyName.ClassicalLiberalismParty];
          parties[Country.PartyName.ClassicalLiberalismParty] = 0.0f;
        }
        parties[Country.PartyName.LiberalProgressiveParty] += parties[Country.PartyName.CentristParty] + (!flag1 ? (float) ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0) : 0.0f);
        parties[Country.PartyName.CentristParty] = 0.0f;
        break;
      case Countries.Britain:
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.PopulistConservativeParty] + parties[Country.PartyName.RightPopulismParty] + parties[Country.PartyName.ReactonaryAuthoritarianParty];
          parties[Country.PartyName.PopulistConservativeParty] = parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
        }
        parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.MarketAuthoritarianParty] + parties[Country.PartyName.ClassicalLiberalismParty] + parties[Country.PartyName.LiberalCorporativismParty];
        parties[Country.PartyName.MarketAuthoritarianParty] = parties[Country.PartyName.ClassicalLiberalismParty] = parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
        parties[Country.PartyName.CentristParty] += parties[Country.PartyName.SocialDemocracyParty];
        parties[Country.PartyName.SocialDemocracyParty] = 0.0f;
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.LiberalProgressiveParty] += parties[Country.PartyName.CommunistParty] + parties[Country.PartyName.SocialistParty] + parties[Country.PartyName.LeftPragmatismParty];
          parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.LeftPragmatismParty] = parties[Country.PartyName.SocialistParty] = 0.0f;
        }
        else
        {
          parties[Country.PartyName.CentristParty] += parties[Country.PartyName.LiberalProgressiveParty] + (!flag2 ? (float) ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0) : 0.0f);
          parties[Country.PartyName.LiberalProgressiveParty] = 0.0f;
        }
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
          break;
        parties[Country.PartyName.SocialistParty] += parties[Country.PartyName.LeftNationalismParty] + (!flag1 ? (float) ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0) : 0.0f);
        parties[Country.PartyName.LeftNationalismParty] = 0.0f;
        parties[Country.PartyName.LeftPragmatismParty] += (float) ((double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.CommunistParty] + (flag2 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
        parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.CommunistParty] = 0.0f;
        ModificatorState modificatorState1;
        parties[Country.PartyName.PopulistConservativeParty] += (float) ((double) parties[Country.PartyName.RightPopulismParty] + (double) parties[Country.PartyName.ReactonaryAuthoritarianParty] + (!gameState.activeModificators.TryGetValue(68, out modificatorState1) || modificatorState1.level != 1 ? 0.0 : (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
        parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
        break;
      case Countries.Italy:
        if (!gameState.eventsDone.ContainsKey(317) && !gameState.activeDiplomacyButtons.ContainsKey(48 /*0x30*/))
        {
          if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            parties[Country.PartyName.SocialDemocracyParty] += parties[Country.PartyName.CommunistParty] + parties[Country.PartyName.SocialistParty] + parties[Country.PartyName.LeftNationalismParty] + parties[Country.PartyName.LeftPragmatismParty];
            parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.SocialistParty] = parties[Country.PartyName.LeftNationalismParty] = parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
          }
          if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            parties[Country.PartyName.LiberalProgressiveParty] += parties[Country.PartyName.PopulistConservativeParty] + parties[Country.PartyName.RightPopulismParty] + parties[Country.PartyName.MarketAuthoritarianParty] + parties[Country.PartyName.ReactonaryAuthoritarianParty];
            parties[Country.PartyName.PopulistConservativeParty] = parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.MarketAuthoritarianParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
          }
          parties[Country.PartyName.LiberalProgressiveParty] += parties[Country.PartyName.CentristParty] + parties[Country.PartyName.ClassicalLiberalismParty] + parties[Country.PartyName.LiberalCorporativismParty];
          parties[Country.PartyName.CentristParty] = parties[Country.PartyName.ClassicalLiberalismParty] = parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
          parties[Country.PartyName.CentristParty] = 0.0f;
          parties[Country.PartyName.LiberalConservativeParty] = 0.0f;
        }
        else
        {
          parties[Country.PartyName.CentristParty] += (float) ((double) parties[Country.PartyName.SocialDemocracyParty] + (double) parties[Country.PartyName.LiberalProgressiveParty] + (!flag2 & flag1 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
          parties[Country.PartyName.SocialDemocracyParty] = parties[Country.PartyName.LiberalProgressiveParty] = 0.0f;
          if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.PopulistConservativeParty] + parties[Country.PartyName.RightPopulismParty] + parties[Country.PartyName.MarketAuthoritarianParty] + parties[Country.PartyName.ReactonaryAuthoritarianParty];
            parties[Country.PartyName.PopulistConservativeParty] = parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.MarketAuthoritarianParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
          }
          parties[Country.PartyName.LiberalConservativeParty] += (float) ((double) parties[Country.PartyName.ClassicalLiberalismParty] + (double) parties[Country.PartyName.LiberalCorporativismParty] + (!flag2 & flag1 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
          parties[Country.PartyName.ClassicalLiberalismParty] = parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
          parties[Country.PartyName.SocialDemocracyParty] = 0.0f;
          parties[Country.PartyName.LiberalProgressiveParty] = 0.0f;
        }
        if (gameState.eventsDone.ContainsKey(317) || gameState.activeDiplomacyButtons.ContainsKey(48 /*0x30*/) || !flag3 || Value.militaryAlliance != Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.SocialistParty] += (float) ((double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.LeftNationalismParty] + (double) parties[Country.PartyName.LeftPragmatismParty] + (!flag2 || flag1 ? 0.0 : (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
          parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.LeftNationalismParty] = parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
          ModificatorState modificatorState2;
          parties[Country.PartyName.PopulistConservativeParty] += (float) ((double) parties[Country.PartyName.RightPopulismParty] + (double) parties[Country.PartyName.MarketAuthoritarianParty] + (double) parties[Country.PartyName.ReactonaryAuthoritarianParty] + (!flag2 || gameState.activeModificators.TryGetValue(68, out modificatorState2) && modificatorState2.level == 1 ? (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0 : 0.0));
          parties[Country.PartyName.RightPopulismParty] = parties[Country.PartyName.MarketAuthoritarianParty] = parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
          break;
        }
        parties[Country.PartyName.SocialistParty] = 0.0f;
        parties[Country.PartyName.PopulistConservativeParty] = 0.0f;
        break;
      case Countries.UnitedGermany:
      case Countries.UnitedGermanyAustria:
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.LiberalCorporativismParty] += parties[Country.PartyName.ClassicalLiberalismParty];
          parties[Country.PartyName.ClassicalLiberalismParty] = 0.0f;
          parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.PopulistConservativeParty];
          parties[Country.PartyName.PopulistConservativeParty] = 0.0f;
        }
        else
          parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
        parties[Country.PartyName.CentristParty] += (float) ((double) parties[Country.PartyName.SocialDemocracyParty] + (double) parties[Country.PartyName.LiberalProgressiveParty] + (flag2 || flag1 ? 0.0 : (double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
        parties[Country.PartyName.SocialDemocracyParty] = parties[Country.PartyName.LiberalProgressiveParty] = 0.0f;
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.SocialistParty] += (float) ((double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.LeftNationalismParty] + (double) parties[Country.PartyName.LeftPragmatismParty] + ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
          parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.LeftNationalismParty] = parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
        }
        else
        {
          parties[Country.PartyName.LeftNationalismParty] += (float) ((double) parties[Country.PartyName.CommunistParty] + (double) parties[Country.PartyName.SocialistParty] + (double) parties[Country.PartyName.LeftNationalismParty] + (double) parties[Country.PartyName.LeftPragmatismParty] + ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0));
          parties[Country.PartyName.CommunistParty] = parties[Country.PartyName.SocialistParty] = parties[Country.PartyName.LeftNationalismParty] = parties[Country.PartyName.LeftPragmatismParty] = 0.0f;
        }
        if (flag3 && Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.MarketAuthoritarianParty] += parties[Country.PartyName.ReactonaryAuthoritarianParty];
          parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
        }
        else if (!flag3 || Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        {
          parties[Country.PartyName.MarketAuthoritarianParty] += parties[Country.PartyName.ClassicalLiberalismParty] + parties[Country.PartyName.LiberalCorporativismParty];
          parties[Country.PartyName.ClassicalLiberalismParty] = parties[Country.PartyName.LiberalCorporativismParty] = 0.0f;
        }
        if (Value.militaryAlliance != Country.MilitaryAllianceType.NATO || !flag2 & flag1)
        {
          if (!flag3)
          {
            parties[Country.PartyName.RightPopulismParty] += parties[Country.PartyName.ReactonaryAuthoritarianParty];
            parties[Country.PartyName.ReactonaryAuthoritarianParty] = 0.0f;
          }
          ModificatorState modificatorState3;
          parties[Country.PartyName.RightPopulismParty] += parties[Country.PartyName.PopulistConservativeParty] + (!flag2 || gameState.activeModificators.TryGetValue(68, out modificatorState3) && modificatorState3.level == 1 ? (float) ((double) Value.ForeignPolicyVector / 50.0 + (double) Value.RelationshipWithPlayer / 50.0) : 0.0f);
          parties[Country.PartyName.PopulistConservativeParty] = 0.0f;
          break;
        }
        parties[Country.PartyName.LiberalConservativeParty] += parties[Country.PartyName.RightPopulismParty];
        parties[Country.PartyName.RightPopulismParty] = 0.0f;
        break;
    }
  }

  public static Dictionary<Country.PartyName, float> DetermineDominantParties(
    Countries key,
    Dictionary<Country.PartyName, float> parties)
  {
    HashSet<Country.PartyName> groupRadLeft1 = new HashSet<Country.PartyName>()
    {
      Country.PartyName.CommunistParty,
      Country.PartyName.SocialistParty,
      Country.PartyName.LeftNationalismParty
    };
    HashSet<Country.PartyName> groupCenterL1 = new HashSet<Country.PartyName>()
    {
      Country.PartyName.LeftPragmatismParty,
      Country.PartyName.SocialDemocracyParty,
      Country.PartyName.CentristParty,
      Country.PartyName.LiberalProgressiveParty
    };
    HashSet<Country.PartyName> groupCenterR1 = new HashSet<Country.PartyName>()
    {
      Country.PartyName.LiberalConservativeParty,
      Country.PartyName.LiberalCorporativismParty,
      Country.PartyName.MarketAuthoritarianParty,
      Country.PartyName.ClassicalLiberalismParty
    };
    HashSet<Country.PartyName> groupRight = new HashSet<Country.PartyName>()
    {
      Country.PartyName.PopulistConservativeParty,
      Country.PartyName.RightPopulismParty,
      Country.PartyName.ReactonaryAuthoritarianParty
    };
    Dictionary<Country.PartyName, float> dictionary = parties.OrderByDescending<KeyValuePair<Country.PartyName, float>, float>((Func<KeyValuePair<Country.PartyName, float>, float>) (p => p.Value)).Take<KeyValuePair<Country.PartyName, float>>(3).ToDictionary<KeyValuePair<Country.PartyName, float>, Country.PartyName, float>((Func<KeyValuePair<Country.PartyName, float>, Country.PartyName>) (p => p.Key), (Func<KeyValuePair<Country.PartyName, float>, float>) (p => p.Value));
    Dictionary<Country.PartyName, float> source = new Dictionary<Country.PartyName, float>((IDictionary<Country.PartyName, float>) dictionary);
    foreach (Country.PartyName key1 in dictionary.Keys)
    {
      foreach (KeyValuePair<Country.PartyName, float> party in parties)
      {
        if (!dictionary.ContainsKey(party.Key) && IsNeighbor(party.Key, key1))
          source[key1] += party.Value;
      }
    }
    foreach (KeyValuePair<Country.PartyName, float> party in parties)
    {
      KeyValuePair<Country.PartyName, float> kv = party;
      if (!dictionary.ContainsKey(kv.Key) && !dictionary.Keys.Any<Country.PartyName>((Func<Country.PartyName, bool>) (t => IsNeighbor(kv.Key, t))))
      {
        if (groupRadLeft.Contains(kv.Key) && !dictionary.Keys.Any<Country.PartyName>((Func<Country.PartyName, bool>) (t => groupRadLeft1.Contains(t))) && dictionary.Keys.Any<Country.PartyName>((Func<Country.PartyName, bool>) (t => groupCenterR1.Contains(t) || groupRight.Contains(t))))
        {
          int key2 = (int) dictionary.Keys.OrderBy<Country.PartyName, int>((Func<Country.PartyName, int>) (t => Math.Abs(t - kv.Key))).First<Country.PartyName>();
          source[(Country.PartyName) key2] += kv.Value;
        }
        else if (groupRight.Contains(kv.Key) && !dictionary.Keys.Any<Country.PartyName>((Func<Country.PartyName, bool>) (t => groupRight.Contains(t))) && dictionary.Keys.Any<Country.PartyName>((Func<Country.PartyName, bool>) (t => groupCenterL1.Contains(t) || groupRadLeft1.Contains(t))))
        {
          int key3 = (int) dictionary.Keys.OrderBy<Country.PartyName, int>((Func<Country.PartyName, int>) (t => Math.Abs(t - kv.Key))).First<Country.PartyName>();
          source[(Country.PartyName) key3] += kv.Value;
        }
        else
        {
          List<Country.PartyName> list = dictionary.Keys.Where<Country.PartyName>((Func<Country.PartyName, bool>) (t => GroupOf(t) == GroupOf(kv.Key))).ToList<Country.PartyName>();
          if (list.Count != 0)
          {
            int key4 = list.Count == 1 ? (int) list[0] : (int) list.OrderBy<Country.PartyName, int>((Func<Country.PartyName, int>) (t => Math.Abs(t - kv.Key))).First<Country.PartyName>();
            source[(Country.PartyName) key4] += kv.Value;
          }
        }
      }
    }
    return source.OrderByDescending<KeyValuePair<Country.PartyName, float>, float>((Func<KeyValuePair<Country.PartyName, float>, float>) (p => p.Value)).Take<KeyValuePair<Country.PartyName, float>>(3).ToDictionary<KeyValuePair<Country.PartyName, float>, Country.PartyName, float>((Func<KeyValuePair<Country.PartyName, float>, Country.PartyName>) (p => p.Key), (Func<KeyValuePair<Country.PartyName, float>, float>) (p => p.Value));

    static bool IsNeighbor(Country.PartyName cand, Country.PartyName top)
    {
      return Math.Abs(cand - top) == 1;
    }
    HashSet<Country.PartyName> groupRadLeft2;
    HashSet<Country.PartyName> groupCenterL2;
    HashSet<Country.PartyName> groupCenterR2;

    int GroupOf(Country.PartyName p)
    {
      if (groupRadLeft2.Contains(p))
        return 0;
      if (groupCenterL2.Contains(p))
        return 1;
      return !groupCenterR2.Contains(p) ? 3 : 2;
    }
  }

  public static AmericanPresident GetUSleader(GameState gameState, params AmericanPresident[] pres)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    List<KeyValuePair<Countries, Country>> list1 = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)).ToList<KeyValuePair<Countries, Country>>();
    int num4 = list1.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.France;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    list1.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.China;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int num5 = list1.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.Britain;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int num6 = list1.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    int num7 = list1.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })) + num5;
    if ((double) gameState.AmericanEconomyLevel < 10.0 && (double) gameState.AmericanPopularHappiness < 10.0)
    {
      if (num6 <= 50)
      {
        if (gameState.countries[Countries.USA].rulingPartyName != Country.PartyName.LiberalConservativeParty && gameState.countries[Countries.USA].rulingPartyName != Country.PartyName.LiberalProgressiveParty)
        {
          num2 += 2;
          num1 += 2;
        }
        else if (gameState.countries[Countries.USA].rulingPartyName == Country.PartyName.LiberalConservativeParty)
        {
          ++num2;
          ++num3;
        }
        else if (gameState.countries[Countries.USA].rulingPartyName == Country.PartyName.LiberalProgressiveParty)
        {
          ++num1;
          ++num3;
        }
      }
      else if (gameState.countries[Countries.USA].rulingPartyName != Country.PartyName.LiberalConservativeParty && gameState.countries[Countries.USA].rulingPartyName != Country.PartyName.LiberalProgressiveParty)
      {
        ++num2;
        ++num1;
      }
      else
        ++num3;
    }
    if ((double) gameState.AmericanEconomyLevel < 10.0)
    {
      ++num1;
      ++num3;
    }
    if ((double) gameState.AmericanPopularHappiness < 10.0)
    {
      ++num2;
      ++num3;
    }
    if (DoctrineUtils.IsPlayerAnEnemyForTheUS(gameState))
    {
      ++num1;
    }
    else
    {
      ++num2;
      num3 += 2;
    }
    if (DoctrineUtils.IsPlayerReformed(gameState).interal)
    {
      ++num2;
      num3 += 2;
    }
    else
      ++num1;
    if (!DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsTransisitionalEconomy(gameState))
      ++num1;
    else
      ++num2;
    if (gameState.Defcon >= 5)
    {
      ++num2;
      ++num3;
    }
    else if (gameState.Defcon <= 3)
    {
      ++num1;
      num3 -= 3;
    }
    if (!list1.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)))
      num2 += 2;
    if (num7 + num4 > num6)
      ++num2;
    else
      ++num1;
    List<AmericanPresident> list2 = ((IEnumerable<AmericanPresident>) pres).ToList<AmericanPresident>();
    (bool econ, bool foreign, bool interal) tuple = DoctrineUtils.IsPlayerReformed(gameState);
    if (list2.Contains(AmericanPresident.Bush))
    {
      if ((double) gameState.AmericanEconomyLevel > 70.0 && (double) gameState.AmericanArmyLevel > 70.0)
        ++num1;
      if ((double) gameState.AmericanEconomyLevel < 70.0 && (double) gameState.AmericanPopularHappiness < 70.0 && (double) gameState.AmericanArmyLevel > 70.0)
        ++num1;
      if (tuple.foreign)
        ++num1;
      if (tuple.interal && tuple.econ)
        ++num1;
      WarEndingInfo warEndingInfo;
      if (gameState.endedWars.TryGetValue(Wars.IranIraqWar, out warEndingInfo) && warEndingInfo.warResultStatus == WarInfo.WarResultStatus.FirstSideWin)
        ++num1;
    }
    if (list2.Contains(AmericanPresident.Dole))
      num1 += gameState.currentWars.Count<KeyValuePair<Wars, WarInfo>>() / 2;
    if (list2.Contains(AmericanPresident.Buchanan))
    {
      if ((double) gameState.AmericanEconomyLevel < 70.0 && (double) gameState.AmericanArmyLevel > 70.0)
        ++num1;
      if ((double) gameState.AmericanPopularHappiness < 70.0)
        ++num1;
      if (tuple.foreign && gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() > 6)
        ++num1;
    }
    if (list2.Contains(AmericanPresident.Clinton))
    {
      if (tuple.foreign && tuple.interal && tuple.econ)
        ++num2;
      if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() <= 0)
        ++num2;
      if ((double) gameState.AmericanEconomyLevel > 70.0 && (double) gameState.AmericanArmyLevel > 70.0)
        ++num2;
      if ((double) gameState.AmericanPopularHappiness > 70.0)
        ++num2;
    }
    if (list2.Contains(AmericanPresident.Ducacis))
    {
      if ((double) gameState.AmericanEconomyLevel < 50.0)
        ++num2;
      if ((double) gameState.AmericanArmyLevel < 50.0)
        ++num2;
      if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() >= 15)
        ++num2;
      if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)).Count<KeyValuePair<Countries, Country>>() >= 10)
        ++num2;
      if (gameState.Defcon < 3)
        ++num2;
      if (DoctrineUtils.IsPlayerAnEnemyForTheUS(gameState))
        ++num2;
    }
    if (list2.Contains(AmericanPresident.Sanders))
    {
      if ((double) gameState.AmericanEconomyLevel < 50.0 && (double) gameState.AmericanEconomyLevel > 70.0)
        num2 += 3;
      if ((double) gameState.AmericanPopularHappiness < 50.0 && (double) gameState.AmericanEconomyLevel > 70.0)
        num2 += 3;
      if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.EU && GameStateManager.inst.GameRules.liberal_left.Contains(gameState.countries[Countries.USSR].governmentType.Value))
        num3 += 3;
    }
    if (list2.Contains(AmericanPresident.Gore))
    {
      if (tuple.foreign && tuple.interal && tuple.econ)
        ++num2;
      if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() <= 0)
        ++num2;
      if ((double) gameState.AmericanEconomyLevel > 70.0 && (double) gameState.AmericanArmyLevel > 70.0)
        ++num2;
      if ((double) gameState.AmericanPopularHappiness > 70.0)
        ++num2;
    }
    if (list2.Contains(AmericanPresident.Perro))
    {
      if (tuple.foreign && gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() > 6)
        ++num3;
      if (tuple.interal && tuple.econ && gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>() > 8)
        ++num3;
      if (gameState.Defcon == 5)
        ++num3;
      if ((double) gameState.AmericanEconomyLevel < 50.0 && (double) gameState.AmericanPopularHappiness < 50.0)
        ++num3;
      if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.EU)
        num3 += 3;
      if ((double) gameState.FreedomLevel >= 90.0)
        ++num3;
    }
    List<AmericanPresident> Republican = new List<AmericanPresident>()
    {
      AmericanPresident.Bush,
      AmericanPresident.Dole,
      AmericanPresident.Buchanan
    };
    List<AmericanPresident> Democratic = new List<AmericanPresident>()
    {
      AmericanPresident.Clinton,
      AmericanPresident.Ducacis,
      AmericanPresident.Sanders,
      AmericanPresident.Gore
    };
    List<AmericanPresident> Independent = new List<AmericanPresident>()
    {
      AmericanPresident.Perro
    };
    if (!list2.Any<AmericanPresident>((Func<AmericanPresident, bool>) (x => Independent.Contains(x))))
      num3 = 0;
    return num1 < num2 || num1 < num3 ? (num2 < num1 || num2 < num3 ? list2.FirstOrDefault<AmericanPresident>((Func<AmericanPresident, bool>) (x => Independent.Contains(x))) : list2.FirstOrDefault<AmericanPresident>((Func<AmericanPresident, bool>) (x => Democratic.Contains(x)))) : list2.FirstOrDefault<AmericanPresident>((Func<AmericanPresident, bool>) (x => Republican.Contains(x)));
  }

  public static void RealizeCoupAI(
    GameState gameState,
    Countries Key,
    Country Value,
    float fraCountries,
    float chiCountries,
    float briCountries,
    float sovCountries,
    float usaCountries)
  {
    if (((double) Value.SocPolStability + (double) Value.EconomicStability) * 0.5 < 25.0)
    {
      IEnumerable<KeyValuePair<Countries, float>> source = Value.pointOfInfluence.OrderByDescending<KeyValuePair<Countries, float>, float>((Func<KeyValuePair<Countries, float>, float>) (p => p.Value)).Take<KeyValuePair<Countries, float>>(2);
      double num = (double) Mathf.Abs(source.FirstOrDefault<KeyValuePair<Countries, float>>().Value - source.LastOrDefault<KeyValuePair<Countries, float>>().Value);
      Country country = gameState.countries[source.FirstOrDefault<KeyValuePair<Countries, float>>().Key];
      if (num <= 5.0)
      {
        Value.puppetOf = new Countries?();
        Value.puppetType = Country.PuppetType.None;
        Value.SocPolStability = 70f;
        Value.EconomicStability = 50f;
        Value.governmentType = new Country.GovernmentType?((Country.GovernmentType) UnityEngine.Random.Range(7, 15));
        Value.rulingPartyName = (Country.PartyName) UnityEngine.Random.Range(2, 14);
      }
      else
      {
        GameRules gameRules = GameStateManager.inst.GameRules;
        Value.puppetOf = new Countries?(source.FirstOrDefault<KeyValuePair<Countries, float>>().Key);
        Value.puppetType = Country.PuppetType.UnderInfluence;
        Value.SocPolStability = 90f;
        Value.EconomicStability = 50f;
        CountryUtils.UpdateThirdWorldGovernmentType(Value, gameState.countries[source.FirstOrDefault<KeyValuePair<Countries, float>>().Key].governmentType.Value);
      }
      foreach (Countries key in Value.pointOfInfluence.Keys.ToList<Countries>())
        Value.pointOfInfluence[key] = 0.0f;
    }
    Countries? puppetOf;
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO && (double) Value.ForeignPolicyVector > 10.0 && (double) gameState.AmericanArmyLevel > 30.0)
    {
      puppetOf = Value.puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
      {
        Value.ForeignPolicyVector -= Value.ForeignPolicyVector / 60f;
        gameState.AmericanArmyLevel -= 0.1f;
      }
      else if (!Value.puppetOf.HasValue)
      {
        Value.ForeignPolicyVector -= Value.ForeignPolicyVector / 90f;
        gameState.AmericanArmyLevel -= 0.1f;
      }
    }
    if (gameState.countries[Countries.France].economyAlliance != Country.EconomyAllianceType.COMECON)
    {
      puppetOf = Value.puppetOf;
      Countries countries = Countries.France;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
        Value.ForeignPolicyVector += (float) ((50.0 - (double) Value.ForeignPolicyVector) / 60.0);
    }
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
    {
      puppetOf = Value.puppetOf;
      Countries countries1 = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue))
      {
        puppetOf = Value.puppetOf;
        Countries countries2 = Countries.China;
        if (!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue) && Value.puppetOf.HasValue)
        {
          puppetOf = Value.puppetOf;
          Countries countries3 = Countries.USA;
          if (puppetOf.GetValueOrDefault() == countries3 & puppetOf.HasValue && (double) Value.pointOfInfluence.Max<KeyValuePair<Countries, float>>((Func<KeyValuePair<Countries, float>, float>) (c => c.Value)) > (double) Value.pointOfInfluence[Countries.USA])
          {
            Value.pointOfInfluence[Countries.USA] += gameState.AmericanArmyLevel / 50f;
            goto label_24;
          }
          goto label_24;
        }
      }
      Value.pointOfInfluence[Countries.USA] += gameState.AmericanArmyLevel / 50f;
    }
label_24:
    if (gameState.countries[Countries.France].economyAlliance != Country.EconomyAllianceType.COMECON)
    {
      if (Value.puppetOf.HasValue)
      {
        puppetOf = Value.puppetOf;
        Countries countries = Countries.France;
        if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) || (double) Value.pointOfInfluence.Max<KeyValuePair<Countries, float>>((Func<KeyValuePair<Countries, float>, float>) (c => c.Value)) <= (double) Value.pointOfInfluence[Countries.France])
          goto label_29;
      }
      Value.pointOfInfluence[Countries.France] += (float) (0.30000001192092896 + (double) fraCountries / 10.0);
      Value.pointOfInfluence[Countries.France] += (float) gameState.FraLoan / 100f;
      if (gameState.countries[Countries.France].rulingPartyName == Country.PartyName.SocialDemocracyParty || gameState.countries[Countries.France].rulingPartyName == Country.PartyName.CentristParty || gameState.countries[Countries.France].rulingPartyName == Country.PartyName.LiberalConservativeParty || gameState.countries[Countries.France].rulingPartyName == Country.PartyName.LiberalProgressiveParty)
        Value.pointOfInfluence[Countries.France] += 0.1f;
    }
label_29:
    if (gameState.countries[Countries.China].activeInGame && gameState.countries[Countries.China].militaryAlliance != Country.MilitaryAllianceType.WarsawPact && !gameState.currentWars.ContainsKey(Wars.ChineseWar))
    {
      if (Value.puppetOf.HasValue)
      {
        puppetOf = Value.puppetOf;
        Countries countries = Countries.China;
        if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) || (double) Value.pointOfInfluence.Max<KeyValuePair<Countries, float>>((Func<KeyValuePair<Countries, float>, float>) (c => c.Value)) <= (double) Value.pointOfInfluence[Countries.China])
          goto label_33;
      }
      Value.pointOfInfluence[Countries.China] += (float) (0.10000000149011612 + (!gameState.countries[Countries.USA].activeInGame ? 0.800000011920929 : 0.0) + (gameState.countries[Countries.France].militaryAlliance != Country.MilitaryAllianceType.NATO ? 0.30000001192092896 : 0.0) + (gameState.countries[Countries.Britain].militaryAlliance != Country.MilitaryAllianceType.NATO ? 0.30000001192092896 : 0.0) + (double) chiCountries / 5.0);
    }
label_33:
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries[Countries.Britain].economyAlliance != Country.EconomyAllianceType.COMECON)
    {
      puppetOf = Value.puppetOf;
      Countries countries = Countries.Britain;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
      {
        Value.pointOfInfluence[Countries.Britain] += (float) (0.30000001192092896 + (double) briCountries / 5.0);
        if (gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.SocialDemocracyParty || gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.CentristParty || gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.LiberalConservativeParty || gameState.countries[Countries.Britain].rulingPartyName == Country.PartyName.LiberalProgressiveParty)
          Value.pointOfInfluence[Countries.Britain] += 0.1f;
      }
    }
    if (Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].militaryAlliance == Country.MilitaryAllianceType.NATO)
      ++Value.SocPolStability;
    Value.SocPolStability += (float) (((double) Value.EconomicStability - 50.0) / 20.0 - (double) Value.SocPolStability / 10.0);
    puppetOf = Value.puppetOf;
    Countries countries4 = Countries.USA;
    if (!(puppetOf.GetValueOrDefault() == countries4 & puppetOf.HasValue))
    {
      puppetOf = Value.puppetOf;
      Countries countries5 = Countries.Britain;
      if (!(puppetOf.GetValueOrDefault() == countries5 & puppetOf.HasValue))
      {
        puppetOf = Value.puppetOf;
        Countries countries6 = Countries.France;
        if (puppetOf.GetValueOrDefault() == countries6 & puppetOf.HasValue)
        {
          Value.SocPolStability -= (float) ((double) sovCountries / 10.0 + (double) chiCountries / 10.0);
          Value.SocPolStability += fraCountries / 5f;
          Value.SocPolStability += 5f;
          goto label_48;
        }
        puppetOf = Value.puppetOf;
        Countries countries7 = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries7 & puppetOf.HasValue)
        {
          Value.SocPolStability += (float) ((double) briCountries / 10.0 + (double) usaCountries / 10.0 + (double) chiCountries / 10.0);
          Value.SocPolStability += sovCountries / 10f;
          goto label_48;
        }
        puppetOf = Value.puppetOf;
        Countries countries8 = Countries.China;
        if (puppetOf.GetValueOrDefault() == countries8 & puppetOf.HasValue)
        {
          Value.SocPolStability -= (float) ((double) briCountries / 10.0 + (double) usaCountries / 10.0 + (double) sovCountries / 10.0 + (double) fraCountries / 10.0);
          Value.SocPolStability += chiCountries / 10f;
          ++Value.SocPolStability;
          goto label_48;
        }
        goto label_48;
      }
    }
    Value.SocPolStability -= (float) ((double) sovCountries / 10.0 + (double) chiCountries / 10.0);
    Value.SocPolStability += (float) ((double) briCountries / 10.0 + (double) usaCountries / 10.0);
    Country country1 = Value;
    double socPolStability = (double) country1.SocPolStability;
    double num1 = ((double) gameState.AmericanArmyLevel - 50.0) / 20.0;
    puppetOf = Value.puppetOf;
    Countries countries9 = Countries.Britain;
    double num2 = puppetOf.GetValueOrDefault() == countries9 & puppetOf.HasValue ? 0.5 : 0.0;
    double num3 = num1 + num2;
    country1.SocPolStability = (float) (socPolStability + num3);
label_48:
    if (Value.militaryAlliance != Country.MilitaryAllianceType.None)
      ++Value.SocPolStability;
    if (Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].economyAlliance == Country.EconomyAllianceType.EU)
      ++Value.EconomicStability;
    else if (Value.puppetOf.HasValue && gameState.countries[Value.puppetOf.Value].economyAlliance == Country.EconomyAllianceType.COMECON)
      Value.EconomicStability += 2f;
    Value.EconomicStability += (float) (((double) Value.SocPolStability - 50.0) / 20.0 + (double) CountryUtils.GetTradeValue(gameState, Key) / 9.0 - (double) Value.EconomicStability / 10.0);
    puppetOf = Value.puppetOf;
    Countries countries10 = Countries.USA;
    if (!(puppetOf.GetValueOrDefault() == countries10 & puppetOf.HasValue))
    {
      puppetOf = Value.puppetOf;
      Countries countries11 = Countries.Britain;
      if (!(puppetOf.GetValueOrDefault() == countries11 & puppetOf.HasValue))
      {
        puppetOf = Value.puppetOf;
        Countries countries12 = Countries.France;
        if (puppetOf.GetValueOrDefault() == countries12 & puppetOf.HasValue)
        {
          Value.EconomicStability -= (float) ((double) sovCountries / 10.0 + (double) chiCountries / 10.0);
          Value.EconomicStability += fraCountries / 5f;
          Value.EconomicStability += 5f;
          goto label_63;
        }
        puppetOf = Value.puppetOf;
        Countries countries13 = Countries.USSR;
        if (puppetOf.GetValueOrDefault() == countries13 & puppetOf.HasValue)
        {
          Value.EconomicStability += (float) ((double) briCountries / 10.0 + (double) usaCountries / 10.0 + (double) chiCountries / 10.0);
          Value.EconomicStability += sovCountries / 10f;
          goto label_63;
        }
        puppetOf = Value.puppetOf;
        Countries countries14 = Countries.China;
        if (puppetOf.GetValueOrDefault() == countries14 & puppetOf.HasValue)
        {
          Value.EconomicStability -= (float) ((double) briCountries / 10.0 + (double) usaCountries / 10.0 + (double) sovCountries / 10.0 + (double) fraCountries / 10.0);
          Value.EconomicStability += chiCountries / 10f;
          ++Value.EconomicStability;
          goto label_63;
        }
        goto label_63;
      }
    }
    Value.EconomicStability -= (float) ((double) sovCountries / 10.0 + (double) chiCountries / 10.0);
    Value.EconomicStability += (float) ((double) briCountries / 10.0 + (double) usaCountries / 10.0);
    Country country2 = Value;
    double economicStability = (double) country2.EconomicStability;
    double num4 = ((double) gameState.AmericanEconomyLevel - 50.0) / 20.0;
    puppetOf = Value.puppetOf;
    Countries countries15 = Countries.Britain;
    double num5 = puppetOf.GetValueOrDefault() == countries15 & puppetOf.HasValue ? 0.5 : 0.0;
    double num6 = num4 + num5;
    country2.EconomicStability = (float) (economicStability + num6);
label_63:
    if (Value.economyAlliance == Country.EconomyAllianceType.None)
      return;
    ++Value.EconomicStability;
  }

  public static bool? HasPieceOfAmerica(GameState gameState, Countries country)
  {
    List<Countries> countriesList1 = new List<Countries>()
    {
      Countries.Chicago,
      Countries.Texas,
      Countries.CSA,
      Countries.NewEngland,
      Countries.NorthWestImperative
    };
    if (!countriesList1.Any<Countries>((Func<Countries, bool>) (c => gameState.countries[c].activeInGame)) && gameState.countries[Countries.California].economyAlliance == Country.EconomyAllianceType.COMECON)
      return new bool?();
    List<Countries> countriesList2 = new List<Countries>((IEnumerable<Countries>) countriesList1);
    countriesList2.RemoveAll((Predicate<Countries>) (cou => gameState.countries.ContainsKey(cou) && gameState.countries[cou].activeInGame));
    if (!countriesList2.Contains(country))
      return new bool?();
    Country.GovernmentType governmentType = gameState.countries[country == Countries.Texas ? Countries.Mexica : Countries.USSR].governmentType.Value;
    bool flag1 = false;
    List<Country.GovernmentType> governmentTypeList = new List<Country.GovernmentType>();
    switch (country)
    {
      case Countries.NorthWestImperative:
        governmentTypeList.AddRange((IEnumerable<Country.GovernmentType>) new Country.GovernmentType[3]
        {
          Country.GovernmentType.RightPopulism,
          Country.GovernmentType.MarketAuthoritarian,
          Country.GovernmentType.ReactonaryAuthoritarian
        });
        flag1 = gameState.countries[Countries.Chicago].activeInGame || gameState.countries[Countries.Texas].activeInGame || gameState.countries[Countries.CSA].activeInGame;
        break;
      case Countries.Chicago:
        governmentTypeList.AddRange((IEnumerable<Country.GovernmentType>) new Country.GovernmentType[7]
        {
          Country.GovernmentType.ConstructingCommunism,
          Country.GovernmentType.ConservativeSocialism,
          Country.GovernmentType.SocialistReformism,
          Country.GovernmentType.SocialismNationalSpecific,
          Country.GovernmentType.LeftNationalism,
          Country.GovernmentType.DemocraticSocialism,
          Country.GovernmentType.LeftPragmatism
        });
        flag1 = gameState.countries[Countries.CSA].activeInGame || gameState.countries[Countries.NorthWestImperative].activeInGame;
        break;
      case Countries.Texas:
        governmentTypeList.AddRange((IEnumerable<Country.GovernmentType>) new Country.GovernmentType[8]
        {
          Country.GovernmentType.ConstructingCommunism,
          Country.GovernmentType.ConservativeSocialism,
          Country.GovernmentType.SocialistReformism,
          Country.GovernmentType.SocialismNationalSpecific,
          Country.GovernmentType.LeftNationalism,
          Country.GovernmentType.DemocraticSocialism,
          Country.GovernmentType.RightPopulism,
          Country.GovernmentType.ReactonaryAuthoritarian
        });
        flag1 = (governmentTypeList.Contains(governmentType) || gameState.countries[Countries.Mexica].economyAlliance == Country.EconomyAllianceType.COMECON) && gameState.countries[Countries.CSA].activeInGame;
        break;
      case Countries.CSA:
        governmentTypeList.AddRange((IEnumerable<Country.GovernmentType>) new Country.GovernmentType[4]
        {
          Country.GovernmentType.LiberalConservative,
          Country.GovernmentType.PopulistConservative,
          Country.GovernmentType.ClassicalLiberalism,
          Country.GovernmentType.LiberalCorporativism
        });
        flag1 = gameState.countries[Countries.Chicago].activeInGame || gameState.countries[Countries.NorthWestImperative].activeInGame;
        break;
      case Countries.NewEngland:
        flag1 = gameState.countries[Countries.CSA].activeInGame && (gameState.countries[Countries.NorthWestImperative].activeInGame || gameState.countries[Countries.Chicago].activeInGame);
        break;
    }
    if (((country == Countries.NewEngland ? 1 : (country == Countries.Texas ? 1 : 0)) & (flag1 ? 1 : 0)) != 0)
      return new bool?(false);
    bool flag2 = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.isCoupAvailable)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).Count<Countries>((Func<Countries, bool>) (c =>
    {
      Country country1;
      if (!gameState.countries.TryGetValue(c, out country1) || !country1.activeInGame)
        return false;
      Countries? puppetOf = country1.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })) > (int) ((double) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.isCoupAvailable)) * 0.6600000262260437);
    bool flag3 = gameState.countries[Countries.USSR].economyAlliance != Country.EconomyAllianceType.None && gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance)) > 15;
    if (((country == Countries.NewEngland ? 0 : (country != Countries.Texas ? 1 : 0)) & (flag3 ? 1 : 0) & (flag2 ? 1 : 0)) != 0 && governmentTypeList.Contains(governmentType))
      return new bool?(true);
    return flag1 ? new bool?(false) : new bool?();
  }

  public static void RealizeUSAI(GameState gameState)
  {
    gameState.PoliticalPower -= (float) ((4 - gameState.Defcon) * 5);
    gameState.PoliticalPower -= (float) (int) ((double) gameState.AmericanArmyLevel / 10.0);
    gameState.PoliticalPower -= (float) (int) ((double) gameState.AmericanEconomyLevel / 10.0);
    gameState.countries[Countries.USA].RelationshipWithPlayer += (float) ((5 - gameState.Defcon) * 2);
    HashSet<Country.PartyName> antiUS = new HashSet<Country.PartyName>()
    {
      Country.PartyName.CommunistParty,
      Country.PartyName.LeftNationalismParty,
      Country.PartyName.LeftPragmatismParty,
      Country.PartyName.PopulistConservativeParty,
      Country.PartyName.ReactonaryAuthoritarianParty,
      Country.PartyName.RightPopulismParty
    };
    HashSet<Country.GovernmentType> capitalists = new HashSet<Country.GovernmentType>()
    {
      Country.GovernmentType.Centrism,
      Country.GovernmentType.SocialDemocracy,
      Country.GovernmentType.LiberalProgressive,
      Country.GovernmentType.LiberalConservative,
      Country.GovernmentType.MarketAuthoritarian,
      Country.GovernmentType.ClassicalLiberalism,
      Country.GovernmentType.LiberalCorporativism
    };
    HashSet<Country.GovernmentType> proOpenTrade = new HashSet<Country.GovernmentType>()
    {
      Country.GovernmentType.SocialistReformism,
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.LeftPragmatism,
      Country.GovernmentType.DemocraticSocialism,
      Country.GovernmentType.PopulistConservative,
      Country.GovernmentType.RightPopulism
    };
    HashSet<Country.GovernmentType> governmentTypeSet = new HashSet<Country.GovernmentType>()
    {
      Country.GovernmentType.ConstructingCommunism,
      Country.GovernmentType.ConservativeSocialism,
      Country.GovernmentType.LeftNationalism,
      Country.GovernmentType.ReactonaryAuthoritarian
    };
    float num1 = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame)).Select<KeyValuePair<Countries, Country>, (Countries, float)>((Func<KeyValuePair<Countries, Country>, (Countries, float)>) (cou =>
    {
      int key = (int) cou.Key;
      double num2;
      if (cou.Value.militaryAlliance != Country.MilitaryAllianceType.NATO || antiUS.Contains(cou.Value.rulingPartyName))
      {
        Countries? puppetOf1 = cou.Value.puppetOf;
        Countries countries = Countries.USA;
        if (!(puppetOf1.GetValueOrDefault() == countries & puppetOf1.HasValue) || cou.Value.puppetType >= Country.PuppetType.None)
        {
          if (cou.Value.militaryAlliance != Country.MilitaryAllianceType.AACS)
          {
            if (cou.Value.militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
            {
              if (!cou.Value.puppetOf.HasValue || gameState.countries[cou.Value.puppetOf.Value].militaryAlliance != Country.MilitaryAllianceType.NATO)
              {
                if (!cou.Value.puppetOf.HasValue || gameState.countries[cou.Value.puppetOf.Value].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
                {
                  if (!cou.Value.puppetOf.HasValue || gameState.countries[cou.Value.puppetOf.Value].militaryAlliance != Country.MilitaryAllianceType.AACS)
                  {
                    Countries? puppetOf2 = cou.Value.puppetOf;
                    Countries playerCountry1 = gameState.playerCountry;
                    if (!(puppetOf2.GetValueOrDefault() == playerCountry1 & puppetOf2.HasValue) || !DoctrineUtils.IsMarketEconomy(gameState) || cou.Value.puppetType > Country.PuppetType.EqualState)
                    {
                      puppetOf2 = cou.Value.puppetOf;
                      Countries playerCountry2 = gameState.playerCountry;
                      num2 = !(puppetOf2.GetValueOrDefault() == playerCountry2 & puppetOf2.HasValue) || !DoctrineUtils.IsTransisitionalEconomy(gameState) || cou.Value.puppetType > Country.PuppetType.EqualState ? (cou.Value.puppetOf.HasValue || cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON && gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.COMECON].number == 2 || cou.Value.zoneType != Country.ZoneType.EastEurope && cou.Value.zoneType != Country.ZoneType.SovietZone || !capitalists.Contains(cou.Value.governmentType.Value) ? (cou.Value.puppetOf.HasValue || cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON && gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.COMECON].number == 2 || cou.Value.zoneType != Country.ZoneType.EastEurope && cou.Value.zoneType != Country.ZoneType.SovietZone || !proOpenTrade.Contains(cou.Value.governmentType.Value) ? 0.0 : (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 3.0) : (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 1.0) : (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 2.0;
                    }
                    else
                      num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 1.0;
                  }
                  else
                    num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 1.0;
                }
                else
                  num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 2.0;
              }
              else
                num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 1.0;
            }
            else
              num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 1.0;
          }
          else
            num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) / 1.0;
        }
        else
          num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) * 2.0;
      }
      else
        num2 = (double) CountryUtils.GetTradeValue(gameState, cou.Key) * 2.0;
      return ((Countries) key, (float) num2);
    })).Sum<(Countries, float)>((Func<(Countries, float), float>) (cou => cou.Point));
    float num3 = num1;
    if (gameState.eventsDone.ContainsKey(357))
      num1 += num3 / 3f;
    if (gameState.eventsDone.ContainsKey(355))
      num1 += num3 / 3f;
    gameState.AmericanEconomyLevelNotClamped += (float) gameState.USLoan / 400f;
    if (gameState.date.Year < 1987 || gameState.date.Year == 1987 && gameState.date.Month < 10)
    {
      gameState.AmericanEconomyLevelNotClamped += (float) ((100.0 - (double) gameState.AmericanEconomyLevelNotClamped) / 15.0);
    }
    else
    {
      float num4 = 60f;
      if ((gameState.countries[Countries.China].economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None) && !gameState.currentWars.ContainsKey(Wars.ChineseWar))
        num4 -= 15f;
      if ((gameState.countries[Countries.SaudiArabia].economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None) && !gameState.currentWars.ContainsKey(Wars.YemeniteWar))
        num4 -= 15f;
      if (gameState.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.NATO)
        num4 -= 15f;
      gameState.AmericanEconomyLevelNotClamped += (100f - gameState.AmericanEconomyLevelNotClamped) / num4;
    }
    gameState.AmericanEconomyLevelNotClamped -= (float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c => CountryUtils.GetTradeValue(gameState, c.Key))) / 30f;
    float num5 = (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact));
    if ((double) gameState.AmericanArmyLevelNotClamped >= (double) num5 * 0.800000011920929)
    {
      gameState.AmericanArmyLevel -= num5 * 0.8f;
    }
    else
    {
      float num6 = num5 * 0.8f - gameState.AmericanArmyLevelNotClamped;
      gameState.AmericanArmyLevelNotClamped = 0.0f;
      gameState.AmericanEconomyLevelNotClamped -= num6 / 10f;
    }
    gameState.AmericanPopularHappinessNotClamped -= (float) ((80.0 - (double) gameState.AmericanEconomyLevelNotClamped) / 25.0);
    gameState.AmericanPopularHappinessNotClamped -= (float) ((80.0 - (double) gameState.AmericanArmyLevelNotClamped) / 25.0);
    gameState.AmericanEconomyLevelNotClamped += (float) ((100.0 - (double) gameState.CompetitivenessLevel) / 25.0);
    if ((double) gameState.CompetitivenessLevel > 30.0)
      gameState.CompetitivenessLevel -= (float) (((double) gameState.AmericanEconomyLevel - 30.0) / 25.0);
    if ((double) gameState.Export > 25.0)
      gameState.Export -= (float) (((double) gameState.AmericanEconomyLevel - 25.0) / 25.0);
    if (gameState.countries[gameState.playerCountry].militaryAlliance != gameState.countries[Countries.USA].militaryAlliance)
      gameState.AmericanEconomyLevelNotClamped -= gameState.Export / 25f;
    int count = 10;
    int num7 = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame && cou.Value.isCoupAvailable)).Count<KeyValuePair<Countries, Country>>();
    if (gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (!cou.Value.activeInGame || !cou.Value.isCoupAvailable)
        return false;
      Countries? puppetOf = cou.Value.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).Count<KeyValuePair<Countries, Country>>() > num7 / 2)
      count += 5;
    IEnumerable<KeyValuePair<Countries, Country>> source = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (cou.Value.activeInGame && cou.Value.isCoupAvailable)
      {
        Countries? puppetOf3 = cou.Value.puppetOf;
        Countries countries1 = Countries.France;
        if (!(puppetOf3.GetValueOrDefault() == countries1 & puppetOf3.HasValue))
        {
          if ((double) cou.Value.ForeignPolicyVector < 50.0 && (double) cou.Value.ForeignPolicyVector > 20.0)
          {
            Countries? puppetOf4 = cou.Value.puppetOf;
            Countries countries2 = Countries.USA;
            if (puppetOf4.GetValueOrDefault() == countries2 & puppetOf4.HasValue)
              goto label_8;
          }
          if ((double) cou.Value.ForeignPolicyVector >= 75.0 || cou.Value.puppetOf.HasValue)
          {
            if ((double) cou.Value.ForeignPolicyVector >= 75.0)
              return false;
            Countries? puppetOf5 = cou.Value.puppetOf;
            Countries countries3 = Countries.USSR;
            return puppetOf5.GetValueOrDefault() == countries3 & puppetOf5.HasValue;
          }
label_8:
          return true;
        }
      }
      return false;
    }));
    Dictionary<Countries, Country> dictionary = source.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      Countries? puppetOf = cou.Value.puppetOf;
      Countries countries = Countries.USA;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).OrderByDescending<KeyValuePair<Countries, Country>, float>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.ForeignPolicyVector)).ToDictionary<KeyValuePair<Countries, Country>, Countries, Country>((Func<KeyValuePair<Countries, Country>, Countries>) (x => x.Key), (Func<KeyValuePair<Countries, Country>, Country>) (x => x.Value));
    if (dictionary.Count<KeyValuePair<Countries, Country>>() < count)
      dictionary = dictionary.Union<KeyValuePair<Countries, Country>>((IEnumerable<KeyValuePair<Countries, Country>>) source.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => !cou.Value.puppetOf.HasValue)).OrderBy<KeyValuePair<Countries, Country>, float>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.ForeignPolicyVector))).ToDictionary<KeyValuePair<Countries, Country>, Countries, Country>((Func<KeyValuePair<Countries, Country>, Countries>) (x => x.Key), (Func<KeyValuePair<Countries, Country>, Country>) (x => x.Value));
    if (dictionary.Count<KeyValuePair<Countries, Country>>() < count)
      dictionary = dictionary.Union<KeyValuePair<Countries, Country>>((IEnumerable<KeyValuePair<Countries, Country>>) source.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
      {
        Countries? puppetOf = cou.Value.puppetOf;
        Countries countries = Countries.USSR;
        return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
      })).OrderBy<KeyValuePair<Countries, Country>, float>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.ForeignPolicyVector))).ToDictionary<KeyValuePair<Countries, Country>, Countries, Country>((Func<KeyValuePair<Countries, Country>, Countries>) (x => x.Key), (Func<KeyValuePair<Countries, Country>, Country>) (x => x.Value));
    if (dictionary.Count<KeyValuePair<Countries, Country>>() > count)
      dictionary = dictionary.Take<KeyValuePair<Countries, Country>>(count).ToDictionary<KeyValuePair<Countries, Country>, Countries, Country>((Func<KeyValuePair<Countries, Country>, Countries>) (x => x.Key), (Func<KeyValuePair<Countries, Country>, Country>) (x => x.Value));
    while ((double) gameState.AmericanArmyLevelNotClamped > 25.0 && (double) gameState.AmericanPopularHappinessNotClamped > 25.0 && dictionary.Count<KeyValuePair<Countries, Country>>() > 0)
    {
      if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS)
      {
        KeyValuePair<Countries, Country> keyValuePair = dictionary.FirstOrDefault<KeyValuePair<Countries, Country>>();
        Countries? puppetOf = keyValuePair.Value.puppetOf;
        Countries countries4 = Countries.USA;
        if (puppetOf.GetValueOrDefault() == countries4 & puppetOf.HasValue)
        {
          gameState.AmericanArmyLevelNotClamped -= 0.2f;
          gameState.AmericanPopularHappinessNotClamped -= 0.2f;
          Dictionary<Countries, Country> countries5 = gameState.countries;
          keyValuePair = dictionary.FirstOrDefault<KeyValuePair<Countries, Country>>();
          int key1 = (int) keyValuePair.Key;
          countries5[(Countries) key1].SocPolStability += 0.25f;
          Dictionary<Countries, Country> countries6 = gameState.countries;
          keyValuePair = dictionary.FirstOrDefault<KeyValuePair<Countries, Country>>();
          int key2 = (int) keyValuePair.Key;
          countries6[(Countries) key2].EconomicStability += 0.25f;
        }
        else
        {
          gameState.AmericanArmyLevelNotClamped -= 0.4f;
          gameState.AmericanPopularHappinessNotClamped -= 0.25f;
          Dictionary<Countries, Country> countries7 = gameState.countries;
          keyValuePair = dictionary.FirstOrDefault<KeyValuePair<Countries, Country>>();
          int key3 = (int) keyValuePair.Key;
          countries7[(Countries) key3].SocPolStability -= 0.25f;
          Dictionary<Countries, Country> countries8 = gameState.countries;
          keyValuePair = dictionary.FirstOrDefault<KeyValuePair<Countries, Country>>();
          int key4 = (int) keyValuePair.Key;
          countries8[(Countries) key4].EconomicStability -= 0.25f;
        }
        Dictionary<Countries, Country> countries9 = gameState.countries;
        keyValuePair = dictionary.FirstOrDefault<KeyValuePair<Countries, Country>>();
        int key = (int) keyValuePair.Key;
        --countries9[(Countries) key].ForeignPolicyVector;
      }
      dictionary.Remove(dictionary.Keys.First<Countries>());
    }
    if ((double) gameState.AmericanEconomyLevelNotClamped < 75.0 && (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS))
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in (IEnumerable<KeyValuePair<Countries, Country>>) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
      {
        if (!cou.Value.activeInGame || !cou.Value.isCoupAvailable)
          return false;
        Countries? puppetOf = cou.Value.puppetOf;
        Countries countries = Countries.USA;
        return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
      })).OrderByDescending<KeyValuePair<Countries, Country>, float>((Func<KeyValuePair<Countries, Country>, float>) (c => c.Value.SocPolStability + c.Value.EconomicStability)))
      {
        gameState.AmericanEconomyLevelNotClamped += (float) CountryUtils.GetTradeValue(gameState, keyValuePair.Key) / 9f;
        if ((double) gameState.AmericanEconomyLevelNotClamped >= 75.0)
          break;
      }
    }
    if ((double) gameState.AmericanArmyLevelNotClamped > 85.0)
    {
      float num8 = (float) (((double) gameState.AmericanArmyLevelNotClamped - 85.0) * 0.10000000149011612);
      num1 += num8 * 100f;
      gameState.AmericanArmyLevelNotClamped -= num8;
    }
    if ((double) gameState.AmericanEconomyLevelNotClamped > 80.0)
    {
      float num9 = (float) (((double) gameState.AmericanEconomyLevelNotClamped - 80.0) * 0.10000000149011612);
      num1 += num9 * 100f;
      gameState.AmericanEconomyLevelNotClamped -= num9;
    }
    if ((double) gameState.AmericanPopularHappinessNotClamped > 55.0)
    {
      float num10 = (float) (((double) gameState.AmericanPopularHappinessNotClamped - 55.0) * 0.20000000298023224);
      num1 += num10 * 100f;
      gameState.AmericanPopularHappinessNotClamped -= num10;
    }
    if ((double) gameState.AmericanEconomyLevelNotClamped < 80.0)
    {
      for (float num11 = (float) (((double) gameState.AmericanEconomyLevelNotClamped - (double) gameState.gameStateHistory.lastValuesChange["AmericanEconomyLevel"]) * -1.0); (double) num11 > 0.0 && (double) gameState.AmericanEconomyLevelNotClamped < 80.0 && (double) num1 >= 100.0; --num11)
      {
        ++gameState.AmericanEconomyLevelNotClamped;
        num1 -= 50f;
      }
      if ((double) gameState.AmericanEconomyLevelNotClamped < 80.0 && (double) gameState.AmericanPopularHappinessNotClamped > 5.0)
      {
        ++gameState.AmericanEconomyLevelNotClamped;
        --gameState.AmericanPopularHappinessNotClamped;
      }
      for (int index = (int) gameState.AmericanArmyLevelNotClamped / 20; (double) gameState.AmericanEconomyLevelNotClamped < 80.0 && (double) gameState.AmericanArmyLevelNotClamped > 25.0 && index > 0; --index)
      {
        ++gameState.AmericanEconomyLevelNotClamped;
        --gameState.AmericanArmyLevelNotClamped;
      }
      if ((double) gameState.AmericanEconomyLevelNotClamped < 25.0)
      {
        for (int index = (int) (25.0 - (double) gameState.AmericanEconomyLevelNotClamped); (double) num1 > 100.0 && index > 0; --index)
        {
          ++gameState.AmericanEconomyLevelNotClamped;
          num1 -= 50f;
        }
      }
    }
    if ((double) gameState.AmericanArmyLevelNotClamped < 85.0)
    {
      for (float num12 = (float) (((double) gameState.AmericanArmyLevelNotClamped - (double) gameState.gameStateHistory.lastValuesChange["AmericanArmyLevel"]) * -1.0); (double) num12 > 0.0 && (double) gameState.AmericanArmyLevelNotClamped < 85.0 && (double) num1 >= 100.0; --num12)
      {
        num1 -= 50f;
        ++gameState.AmericanArmyLevelNotClamped;
      }
      if ((double) gameState.AmericanArmyLevelNotClamped < 75.0 && (double) gameState.AmericanPopularHappinessNotClamped > 5.0)
      {
        ++gameState.AmericanArmyLevelNotClamped;
        --gameState.AmericanPopularHappinessNotClamped;
      }
      for (int index = (int) ((double) gameState.AmericanEconomyLevelNotClamped - (double) gameState.AmericanArmyLevelNotClamped); (double) gameState.AmericanArmyLevelNotClamped < 75.0 && (double) gameState.AmericanEconomyLevelNotClamped > (double) gameState.AmericanArmyLevelNotClamped && index > 0; --index)
      {
        ++gameState.AmericanArmyLevelNotClamped;
        --gameState.AmericanEconomyLevelNotClamped;
      }
      for (; (double) num1 > 100.0 && (double) gameState.AmericanArmyLevelNotClamped < 25.0; num1 -= 50f)
        ++gameState.AmericanArmyLevelNotClamped;
    }
    if ((double) gameState.AmericanPopularHappinessNotClamped < 75.0)
    {
      if ((double) num1 > 100.0)
      {
        ++gameState.AmericanPopularHappinessNotClamped;
        num1 -= 50f;
      }
      for (; (double) num1 > 100.0 && (double) gameState.AmericanPopularHappinessNotClamped < 15.0; num1 -= 50f)
        ++gameState.AmericanPopularHappinessNotClamped;
    }
    float num13 = num1 * 1.9f * (float) (1.0 - (double) (gameState.expenses[ExpenseType.SpecialServices] - 100) / 40000.0);
    if ((double) num13 <= 0.0 || gameState.technologies[ScienceTree.American][9].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.American][4].state == TechnologyStatus.TechnologyState.Completed)
      return;
    int num14 = 0;
    int num15 = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact));
    int num16 = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON));
    EventCompletionState eventCompletionState1;
    if (gameState.eventsDone.TryGetValue(137, out eventCompletionState1) && eventCompletionState1.choice == 0)
      num14 -= 10;
    if (num15 > 6)
      num14 += num15 - 6;
    if (num16 > 7)
      num14 += (num16 - 8) / 2;
    if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top)
      num14 += gameState.doctrines[DoctrineType.DiplomacyLine].number + 1;
    else if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      num14 -= gameState.doctrines[DoctrineType.DiplomacyLine].number + 1;
    if (gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Top)
      num14 += gameState.doctrines[DoctrineType.InternationalTreaties].number;
    else if (gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      num14 -= gameState.doctrines[DoctrineType.InternationalTreaties].number + 1;
    if (gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.Top)
      num14 += gameState.doctrines[DoctrineType.InternationalDepartment].number + 1;
    else if (gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.Central)
      num14 -= gameState.doctrines[DoctrineType.InternationalDepartment].number + 1;
    int num17 = gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top ? (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Central ? num14 - 2 : num14 - 1) : num14 + (gameState.doctrines[DoctrineType.TradePolicy].number + 1);
    int num18 = gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Top ? (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Central ? num17 - gameState.doctrines[DoctrineType.TypeOfEconomy].number : num17 + 1) : num17 + (gameState.doctrines[DoctrineType.TypeOfEconomy].number + 1);
    int index1 = 0;
    int num19 = 0;
    if (num18 < 8 && gameState.technologies[ScienceTree.American][9].state != TechnologyStatus.TechnologyState.Completed || gameState.technologies[ScienceTree.American][4].state == TechnologyStatus.TechnologyState.Completed)
      num19 = 5;
    for (int index2 = num19; index2 < gameState.technologies[ScienceTree.American].Length; ++index2)
    {
      EventCompletionState eventCompletionState2;
      if ((gameState.technologies[ScienceTree.American][index2].state == TechnologyStatus.TechnologyState.NotStarted || gameState.technologies[ScienceTree.American][index2].state == TechnologyStatus.TechnologyState.InProgess) && (index2 < 8 || !gameState.eventsDone.TryGetValue(250, out eventCompletionState2) || eventCompletionState2.choice != 3))
      {
        index1 = index2;
        break;
      }
    }
    if (gameState.technologies[ScienceTree.American][index1].state != TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.American][index1].state != TechnologyStatus.TechnologyState.InProgess)
    {
      gameState.technologies[ScienceTree.American][index1].state = TechnologyStatus.TechnologyState.InProgess;
    }
    else
    {
      if (gameState.technologies[ScienceTree.American][index1].state != TechnologyStatus.TechnologyState.InProgess)
        return;
      EventCompletionState eventCompletionState3;
      if (index1 < 8 || !gameState.eventsDone.TryGetValue(250, out eventCompletionState3) || eventCompletionState3.choice != 3)
      {
        int num20 = (int) ((double) num13 / 15.0);
        if (gameState.technologies[ScienceTree.American][index1].investedCost.physicPoints + num20 < TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).physicPoints)
          gameState.technologies[ScienceTree.American][index1].investedCost.physicPoints += num20;
        else
          gameState.technologies[ScienceTree.American][index1].investedCost.physicPoints = TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).physicPoints;
        if (gameState.technologies[ScienceTree.American][index1].investedCost.civilPoints + num20 < TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).civilPoints)
          gameState.technologies[ScienceTree.American][index1].investedCost.civilPoints += num20;
        else
          gameState.technologies[ScienceTree.American][index1].investedCost.civilPoints = TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).civilPoints;
        if (gameState.technologies[ScienceTree.American][index1].investedCost.cyberneticPoints + num20 < TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).cyberneticPoints)
          gameState.technologies[ScienceTree.American][index1].investedCost.cyberneticPoints += num20;
        else
          gameState.technologies[ScienceTree.American][index1].investedCost.cyberneticPoints = TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).cyberneticPoints;
        if (gameState.technologies[ScienceTree.American][index1].investedCost.militaryPoints + num20 < TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).militaryPoints)
          gameState.technologies[ScienceTree.American][index1].investedCost.militaryPoints += num20;
        else
          gameState.technologies[ScienceTree.American][index1].investedCost.militaryPoints = TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState).militaryPoints;
        if (!(gameState.technologies[ScienceTree.American][index1].investedCost == TechnologiesManager.inst.GetTechnology(ScienceTree.American).GetTechnologyCostWithEffects(index1, gameState)))
          return;
        TechnologiesManager.inst.GetTechnology(ScienceTree.American).CompleteTechnology(index1, gameState);
        CountryUtils.GetAmericanScienceResults(gameState, index1);
      }
      else
        TechnologiesManager.inst.GetTechnology(ScienceTree.American).CancelResearch(index1, gameState);
    }
  }

  private static void GetAmericanScienceResults(GameState gameState, int num)
  {
    switch (num)
    {
      case 0:
        if (!gameState.activeModificators.ContainsKey(87))
        {
          gameState.activeModificators.Add(87, new ModificatorState()
          {
            level = 1
          });
          break;
        }
        ++gameState.activeModificators[87].level;
        break;
      case 1:
        if (!gameState.activeModificators.ContainsKey(87))
        {
          gameState.activeModificators.Add(87, new ModificatorState()
          {
            level = 1
          });
          break;
        }
        ++gameState.activeModificators[87].level;
        break;
      case 3:
        if (!gameState.activeModificators.ContainsKey(87))
          gameState.activeModificators.Add(87, new ModificatorState()
          {
            level = 1
          });
        gameState.activeModificators[87].level += gameState.technologies[ScienceTree.SpaceProgram][8].state == TechnologyStatus.TechnologyState.Completed ? 1 : 3;
        break;
      case 4:
        if (!gameState.activeModificators.ContainsKey(87))
          gameState.activeModificators.Add(87, new ModificatorState()
          {
            level = 1
          });
        gameState.activeModificators[87].level += gameState.technologies[ScienceTree.SpaceProgram][9].state == TechnologyStatus.TechnologyState.Completed ? 1 : 3;
        break;
      case 5:
        if (!gameState.activeModificators.ContainsKey(61))
          gameState.activeModificators.Add(61, new ModificatorState()
          {
            level = 1
          });
        ++gameState.activeModificators[61].level;
        break;
      case 6:
        if (!gameState.activeModificators.ContainsKey(57))
        {
          gameState.activeModificators.Add(57, new ModificatorState()
          {
            level = 1,
            progressToNextLevel = 100f,
            lastProgressToNextLevel = 100f
          });
          break;
        }
        ++gameState.activeModificators[57].level;
        gameState.activeModificators[57].progressToNextLevel += 100f;
        gameState.activeModificators[57].lastProgressToNextLevel += 100f;
        break;
      case 7:
        if (!gameState.activeModificators.ContainsKey(61))
          gameState.activeModificators.Add(61, new ModificatorState()
          {
            level = 1
          });
        gameState.activeModificators[61].level += gameState.technologies[ScienceTree.Computers][2].state == TechnologyStatus.TechnologyState.Completed ? 1 : 3;
        break;
      case 8:
        if (!gameState.activeModificators.ContainsKey(61))
          gameState.activeModificators.Add(61, new ModificatorState()
          {
            level = 1
          });
        gameState.activeModificators[61].level += gameState.technologies[ScienceTree.Agriculture][8].state == TechnologyStatus.TechnologyState.Completed ? 1 : 3;
        break;
    }
  }

  private static void FillPlayersCountryInfo(GameState gameState)
  {
    gameState.countries[gameState.playerCountry].governmentType = new Country.GovernmentType?(CountryUtils.GetPlayerCountryGovernmentType(gameState));
    gameState.countries[Countries.USA].RelationshipWithPlayer += (float) (5 - gameState.Defcon) * 10f;
    gameState.countries[Countries.France].RelationshipWithPlayer += (float) ((100.0 - (double) gameState.countries[Countries.France].RelationshipWithPlayer) / 5.0);
    gameState.countries[Countries.China].RelationshipWithPlayer += (double) gameState.countries[Countries.China].RelationshipWithPlayer < 70.0 || gameState.countries[Countries.China].economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && (double) gameState.countries[Countries.China].RelationshipWithPlayer < 85.0 || gameState.countries[Countries.China].militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance ? (float) ((100.0 - (double) gameState.countries[Countries.China].RelationshipWithPlayer) / 25.0) : (float) (-(double) gameState.countries[Countries.China].RelationshipWithPlayer / 10.0);
  }

  public static List<Countries> GetCountriesOfEconomyAllianceKeys(
    GameState gameState,
    Country.EconomyAllianceType econType,
    bool addPlayerCountry = false)
  {
    return addPlayerCountry ? gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == econType)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>() : gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == econType && c.Key != gameState.playerCountry)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>();
  }

  public static List<Countries> GetCountriesOfMilitaryAllianceKeys(
    GameState gameState,
    Country.MilitaryAllianceType milType,
    bool addPlayerCountry = false)
  {
    return addPlayerCountry ? gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == milType)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>() : gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == milType && c.Key != gameState.playerCountry)).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>();
  }

  public static HashSet<Regions> GetRegionsOfCountry(GameState gameState, Countries country)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    return republicsOfPlayerKeys.Any<Countries>() && republicsOfPlayerKeys.Any<Countries>((Func<Countries, bool>) (rep => gameState.regionsStorage[rep].Any<Regions>())) ? CountryUtils.GetRepublicsOfPlayerKeys(gameState).Select<Countries, IReadOnlyCollection<Regions>>((Func<Countries, IReadOnlyCollection<Regions>>) (c => gameState.regionsStorage[c])).Where<IReadOnlyCollection<Regions>>((Func<IReadOnlyCollection<Regions>, bool>) (regions => regions != null)).SelectMany<IReadOnlyCollection<Regions>, Regions>((Func<IReadOnlyCollection<Regions>, IEnumerable<Regions>>) (regions => (IEnumerable<Regions>) regions)).ToHashSet<Regions>() : gameState.regionsStorage[country].ToHashSet<Regions>();
  }

  public static List<Countries> GetRepublicsOfPlayerKeys(GameState gameState)
  {
    return CountryUtils.GetRepublicsOfPlayer(gameState).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>();
  }

  public static Dictionary<Countries, Country> GetRepublicsOfPlayer(GameState gameState)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => CountryUtils.IsItPlayeresCountry(gameState, cou.Value))).ToDictionary<KeyValuePair<Countries, Country>, Countries, Country>((Func<KeyValuePair<Countries, Country>, Countries>) (k => k.Key), (Func<KeyValuePair<Countries, Country>, Country>) (k => k.Value));
  }

  public static List<Country> GetRepublicsOfPlayerValues(GameState gameState)
  {
    return CountryUtils.GetRepublicsOfPlayer(gameState).Select<KeyValuePair<Countries, Country>, Country>((Func<KeyValuePair<Countries, Country>, Country>) (cou => cou.Value)).ToList<Country>();
  }

  public static void AddLoyaltyToRepublicsOfPlayer(GameState gameState, float loyalty)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => CountryUtils.IsItPlayeresCountry(gameState, cou.Value))))
      keyValuePair.Value.RelationshipWithPlayer += loyalty;
  }

  public static bool IsItPlayeresCountry(GameState gameState, Country cou)
  {
    Countries? puppetOf = cou.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && cou.puppetType < Country.PuppetType.PuppetOtherState;
  }

  public static int GetNumberOfRepublicsOfPlayer(GameState gameState)
  {
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => CountryUtils.IsItPlayeresCountry(gameState, cou.Value)));
  }

  public static int GetNumberOfCountriesInMilitaryAlliance(
    GameState gameState,
    Country.MilitaryAllianceType militaryAlliance = Country.MilitaryAllianceType.None)
  {
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.militaryAlliance == militaryAlliance));
  }

  public static int GetNumberOfCountriesInEconomicAlliance(
    GameState gameState,
    Country.EconomyAllianceType economyAlliance = Country.EconomyAllianceType.None)
  {
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == economyAlliance));
  }

  public static float GetAverageLoyalty(GameState gameState)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => CountryUtils.IsItPlayeresCountry(gameState, cou.Value))).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.RelationshipWithPlayer));
  }

  public static float GetSumOfTradeValues(GameState gameState)
  {
    return (float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (cou.Value.trade || cou.Value.underOurSanctions || cou.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance)
        return true;
      return gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON && cou.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON;
    })).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (cou =>
    {
      if (cou.Value.trade)
        return CountryUtils.GetTradeValue(gameState, cou.Key);
      return !cou.Value.underOurSanctions ? CountryUtils.GetAllianceTradeValue(gameState, cou.Key) : -CountryUtils.GetTradeValue(gameState, cou.Key);
    }));
  }

  public static int GetAllianceTradeValue(GameState gameState, Countries cou)
  {
    Country country1 = gameState.countries[cou];
    Country country2 = gameState.countries[gameState.playerCountry];
    float allianceTradeValue = (float) CountryUtils.GetTradeValue(gameState, cou);
    if (country2.economyAlliance != Country.EconomyAllianceType.None && (country1.economyAlliance == country2.economyAlliance || country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && country2.economyAlliance == Country.EconomyAllianceType.COMECON))
    {
      float num1 = allianceTradeValue;
      int branch = (int) gameState.doctrines[DoctrineType.COMECON].branch;
      int number = gameState.doctrines[DoctrineType.COMECON].number;
      float num2;
      if (branch == 2)
      {
        switch (number)
        {
          case 1:
            num2 = country1.economyAlliance == Country.EconomyAllianceType.COMECON || country1.economyAlliance == Country.EconomyAllianceType.EU ? 4f : (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 3f : 1f);
            goto label_6;
          case 2:
            num2 = country1.economyAlliance == Country.EconomyAllianceType.COMECON || country1.economyAlliance == Country.EconomyAllianceType.EU ? 8f : (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 6f : 1f);
            goto label_6;
        }
      }
      num2 = country1.economyAlliance == Country.EconomyAllianceType.COMECON || country1.economyAlliance == Country.EconomyAllianceType.EU ? 2f : (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 1.5f : 1f);
label_6:
      allianceTradeValue = num1 * num2;
    }
    return (int) allianceTradeValue;
  }

  public static float GetTradeLimit(GameState gameState)
  {
    return (float) ((double) StatisticUtils.GetGDP(GameStateManager.inst.GameRules, gameState) / 5.0 * (double) StatisticUtils.GetIPI(gameState) / 2.5);
  }

  public static int GetTradeValue(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    int tradeValue = country1.TradeValue;
    if (country == Countries.California || country == Countries.SecondYugoslavia || country == Countries.China || country == Countries.Iran || country == Countries.Poland)
      tradeValue = gameState.regionsStorage[country].Count / 2 * 3;
    ModificatorState modificatorState;
    if (gameState.activeModificators.TryGetValue(4, out modificatorState) && modificatorState.level == 2)
      tradeValue += tradeValue * 2;
    Dictionary<Countries, DiplomacyButtonState> dictionary;
    if (gameState.activeDiplomacyButtons.TryGetValue(59, out dictionary) && dictionary.ContainsKey(country))
      tradeValue += tradeValue * 2;
    if (country1.underOurSanctions)
      tradeValue -= (int) ((double) tradeValue / 3.0);
    return tradeValue;
  }

  public static string GetStringElectionDate(GameState gameState, Countries country)
  {
    (int year, int month) electionsAiDate = CountryUtils.GetElectionsAIDate(country, gameState.countries[country], gameState.date.Year, gameState.date.Month);
    return new DateTime(electionsAiDate.year, electionsAiDate.month, 1).ToString("MM.yyyy");
  }

  public static int GetTradeValueOfEconomyAlliance(
    GameState gameState,
    Country.EconomyAllianceType economyAllianceType)
  {
    if (economyAllianceType == Country.EconomyAllianceType.AssociativeCOMECON)
      economyAllianceType = Country.EconomyAllianceType.AssociativeCOMECON;
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && (c.Value.economyAlliance == economyAllianceType || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON || c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON) && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key) && c.Key != gameState.playerCountry)).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c => CountryUtils.GetAllianceTradeValue(gameState, c.Key)));
  }

  public static void DisableButtonsTimeOut(GameState gameState)
  {
    if (gameState?.acceptedDiplomacyButtons == null)
      return;
    foreach (KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>> keyValuePair in gameState.acceptedDiplomacyButtons.ToList<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>())
    {
      int key1 = keyValuePair.Key;
      Dictionary<Countries, DiplomacyAcceptedButtonState> source = keyValuePair.Value;
      if (source == null)
      {
        gameState.acceptedDiplomacyButtons.Remove(key1);
      }
      else
      {
        foreach (Countries key2 in source.Where<KeyValuePair<Countries, DiplomacyAcceptedButtonState>>((Func<KeyValuePair<Countries, DiplomacyAcceptedButtonState>, bool>) (kvp => kvp.Value.endingDate.HasValue && kvp.Value.endingDate.Value.Date <= gameState.date.Date)).Select<KeyValuePair<Countries, DiplomacyAcceptedButtonState>, Countries>((Func<KeyValuePair<Countries, DiplomacyAcceptedButtonState>, Countries>) (kvp => kvp.Key)).ToList<Countries>())
          source.Remove(key2);
        if (source.Count == 0)
          gameState.acceptedDiplomacyButtons.Remove(key1);
      }
    }
  }

  public static string GetButtonEndDate(GameState gameState, Countries country, int Id, bool date = false)
  {
    if (gameState.acceptedDiplomacyButtons[Id] == null)
      return (string) null;
    string str = LanguageManager.inst["decisions_window", $"month{gameState.acceptedDiplomacyButtons[Id][country].endingDate.Value.Month}"] ?? "";
    return date ? $"{gameState.acceptedDiplomacyButtons[Id][country].endingDate.Value.Day} {str} {gameState.acceptedDiplomacyButtons[Id][country].endingDate.Value.Year}" : $"{LanguageManager.inst["decisions_window", "add_decision_until3"]}: 1 {str} {gameState.acceptedDiplomacyButtons[Id][country].endingDate.Value.Year}";
  }

  public static void ChangeZoneRelations(GameState gameState, float num, Country.ZoneType zone = Country.ZoneType.WestEurope)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.zoneType == zone)))
      keyValuePair.Value.RelationshipWithPlayer += num;
  }

  public static void ChangeZoneForeignPolicyVector(
    GameState gameState,
    float num,
    Country.ZoneType zone = Country.ZoneType.WestEurope)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.zoneType == zone)))
      keyValuePair.Value.ForeignPolicyVector += num;
  }

  public static void ChangeLiberalizationVector(GameState gameState, float num, bool change = false)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (cou.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
        return true;
      Countries? puppetOf = cou.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && cou.Value.puppetType > Country.PuppetType.EqualState;
    })))
      keyValuePair.Value.LiberalizationVector += num;
  }

  public static bool IsCountryInEnemyMilitaryAlliance(
    GameState gameState,
    Country countryInfo,
    bool includeNeutrality = false)
  {
    Country country = gameState.countries[gameState.playerCountry];
    return country.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || country.economyAlliance == Country.EconomyAllianceType.COMECON ? countryInfo.militaryAlliance == Country.MilitaryAllianceType.NATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.AACS || includeNeutrality && countryInfo.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality : (country.militaryAlliance == Country.MilitaryAllianceType.NATO || country.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || country.militaryAlliance == Country.MilitaryAllianceType.AACS || country.economyAlliance == Country.EconomyAllianceType.WAFT ? countryInfo.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || includeNeutrality && countryInfo.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality : includeNeutrality && country.militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality && countryInfo.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality);
  }

  public static bool IsCountryInEnemyEconomicAlliance(GameState gameState, Country countryInfo)
  {
    Country country = gameState.countries[gameState.playerCountry];
    return country.economyAlliance == Country.EconomyAllianceType.COMECON || country.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? countryInfo.economyAlliance == Country.EconomyAllianceType.EU || countryInfo.economyAlliance == Country.EconomyAllianceType.WAFT : (country.militaryAlliance == Country.MilitaryAllianceType.AACS || country.economyAlliance == Country.EconomyAllianceType.EU || country.economyAlliance == Country.EconomyAllianceType.WAFT) && (countryInfo.economyAlliance == Country.EconomyAllianceType.COMECON || countryInfo.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON);
  }

  public static bool IsCountryInFriendlyMilitaryAlliance(GameState gameState, Country countryInfo)
  {
    Country country = gameState.countries[gameState.playerCountry];
    return country.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && countryInfo.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || (country.militaryAlliance == Country.MilitaryAllianceType.NATO || country.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || country.militaryAlliance == Country.MilitaryAllianceType.AACS) && (countryInfo.militaryAlliance == Country.MilitaryAllianceType.NATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.AACS) || country.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality && countryInfo.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality;
  }

  public static bool IsCountriesTheSameMilitaryAlliance(Country countryInfo, Country countryInfo2)
  {
    if (countryInfo.militaryAlliance == Country.MilitaryAllianceType.NATO && countryInfo2.militaryAlliance == Country.MilitaryAllianceType.NATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO && countryInfo2.militaryAlliance == Country.MilitaryAllianceType.NATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.NATO && countryInfo2.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || countryInfo.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && countryInfo2.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
      return true;
    return countryInfo.militaryAlliance == Country.MilitaryAllianceType.AACS && countryInfo2.militaryAlliance == Country.MilitaryAllianceType.AACS;
  }

  public static bool IsCountriesTheSameEconAlliance(Country countryInfo, Country countryInfo2)
  {
    if (countryInfo.economyAlliance == Country.EconomyAllianceType.COMECON && countryInfo2.economyAlliance == Country.EconomyAllianceType.COMECON || countryInfo.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && countryInfo2.economyAlliance == Country.EconomyAllianceType.COMECON || countryInfo.economyAlliance == Country.EconomyAllianceType.COMECON && countryInfo2.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || countryInfo.economyAlliance == Country.EconomyAllianceType.EU && countryInfo2.economyAlliance == Country.EconomyAllianceType.EU)
      return true;
    return countryInfo.economyAlliance == Country.EconomyAllianceType.WAFT && countryInfo2.economyAlliance == Country.EconomyAllianceType.WAFT;
  }

  public static bool IsCountryInFriendlyEconomicAlliance(GameState gameState, Country countryInfo)
  {
    Country country = gameState.countries[gameState.playerCountry];
    return (country.economyAlliance == Country.EconomyAllianceType.COMECON || country.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON) && (countryInfo.economyAlliance == Country.EconomyAllianceType.COMECON || countryInfo.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON) || (country.economyAlliance == Country.EconomyAllianceType.EU || country.economyAlliance == Country.EconomyAllianceType.WAFT) && (countryInfo.economyAlliance == Country.EconomyAllianceType.EU || countryInfo.economyAlliance == Country.EconomyAllianceType.WAFT);
  }

  public static string GetStringFriendlyAlliances(GameState gameState)
  {
    List<string> list = Enum.GetValues(typeof (Country.EconomyAllianceType)).Cast<Country.EconomyAllianceType>().Where<Country.EconomyAllianceType>((Func<Country.EconomyAllianceType, bool>) (e => e < Country.EconomyAllianceType.Trade && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == e && CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, gameState.countries[c.Key]))))).Select<Country.EconomyAllianceType, string>((Func<Country.EconomyAllianceType, string>) (e => CountryUtils.GetEconomicAllianceName(gameState, e))).Concat<string>(Enum.GetValues(typeof (Country.MilitaryAllianceType)).Cast<Country.MilitaryAllianceType>().Where<Country.MilitaryAllianceType>((Func<Country.MilitaryAllianceType, bool>) (m => m != Country.MilitaryAllianceType.None && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == m && CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, gameState.countries[c.Key]))))).Select<Country.MilitaryAllianceType, string>((Func<Country.MilitaryAllianceType, string>) (m => CountryUtils.GetMilitaryAllianceName(gameState, m)))).ToList<string>();
    return list.Count <= 0 ? (string) null : string.Join(", ", (IEnumerable<string>) list);
  }

  public static string GetStringEnemiesAlliances(GameState gameState)
  {
    List<string> list = Enum.GetValues(typeof (Country.EconomyAllianceType)).Cast<Country.EconomyAllianceType>().Where<Country.EconomyAllianceType>((Func<Country.EconomyAllianceType, bool>) (e => gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == e && CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, gameState.countries[c.Key]))))).Select<Country.EconomyAllianceType, string>((Func<Country.EconomyAllianceType, string>) (e => CountryUtils.GetEconomicAllianceName(gameState, e))).Concat<string>(Enum.GetValues(typeof (Country.MilitaryAllianceType)).Cast<Country.MilitaryAllianceType>().Where<Country.MilitaryAllianceType>((Func<Country.MilitaryAllianceType, bool>) (m => gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == m && CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, gameState.countries[c.Key]))))).Select<Country.MilitaryAllianceType, string>((Func<Country.MilitaryAllianceType, string>) (m => CountryUtils.GetMilitaryAllianceName(gameState, m)))).ToList<string>();
    return list.Count <= 0 ? (string) null : string.Join(", ", (IEnumerable<string>) list);
  }

  public static void SecessionFromPlayer(
    GameState gameState,
    Countries country,
    Country.PuppetType puppetType = Country.PuppetType.None,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None,
    Country.EconomyAllianceType ecType = Country.EconomyAllianceType.None,
    Country.LeaderType leader = Country.LeaderType.None)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    GameRules gameRules = GameStateManager.inst.GameRules;
    List<Country.GovernmentType> list1 = gameRules.authoritarian_left.ToList<Country.GovernmentType>();
    List<Country.GovernmentType> list2 = gameRules.authoritarian_right.ToList<Country.GovernmentType>();
    List<Country.GovernmentType> list3 = gameRules.liberal_left.ToList<Country.GovernmentType>();
    List<Country.GovernmentType> list4 = gameRules.liberal_right.ToList<Country.GovernmentType>();
    list3.Remove(Country.GovernmentType.ConstructingCommunism);
    if (list1.Contains(country2.governmentType.Value) || list3.Contains(country2.governmentType.Value))
      country1.governmentType = new Country.GovernmentType?(list4[UnityEngine.Random.Range(0, list4.Count)]);
    else if (list2.Contains(country2.governmentType.Value) || list4.Contains(country2.governmentType.Value))
      country1.governmentType = new Country.GovernmentType?(list3[UnityEngine.Random.Range(0, list3.Count)]);
    country1.leaderType = leader;
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country1.governmentType.Value);
    country1.puppetType = puppetType;
    if (puppetType == Country.PuppetType.None)
      country1.puppetOf = new Countries?();
    country1.militaryAlliance = milTyupe;
    country1.economyAlliance = ecType;
    country1.activeInGame = true;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status == CharacterInfo.PoliticStatus.Dead || pol.Key == gameState.gameCharacter || pol.Value.homeLand != country)
        return false;
      PoliticPosition? politicPosition1 = gameState.politicPositions[pol.Key];
      PoliticPosition politicPosition2 = PoliticPosition.President;
      return !(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue);
    })))
      PoliticUtils.ImmgirateFromCountry(gameState, keyValuePair.Key);
  }

  public static List<Countries> PuppetList(
    GameState gameState,
    Countries country,
    Country.PuppetType pupType)
  {
    return gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (cou.Value.puppetType != pupType)
        return false;
      Countries? puppetOf = cou.Value.puppetOf;
      Countries countries = country;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (cou => cou.Key)).ToList<Countries>();
  }

  public static List<Country.GovernmentType> PlayerFactionsGovernmentTypeList(Factions faction)
  {
    return GameStateManager.inst.GameRules.supportedStateSys[faction].ToList<Country.GovernmentType>();
  }

  public static Country.PartyName GetPartyNameFromGovernmentType(Country.GovernmentType type)
  {
    Country.PartyName fromGovernmentType;
    switch (type)
    {
      case Country.GovernmentType.ConstructingCommunism:
      case Country.GovernmentType.ConservativeSocialism:
      case Country.GovernmentType.SocialismNationalSpecific:
        fromGovernmentType = Country.PartyName.CommunistParty;
        break;
      case Country.GovernmentType.SocialistReformism:
      case Country.GovernmentType.DemocraticSocialism:
        fromGovernmentType = Country.PartyName.SocialistParty;
        break;
      case Country.GovernmentType.LeftNationalism:
        fromGovernmentType = Country.PartyName.LeftNationalismParty;
        break;
      case Country.GovernmentType.LeftPragmatism:
        fromGovernmentType = Country.PartyName.LeftPragmatismParty;
        break;
      case Country.GovernmentType.SocialDemocracy:
        fromGovernmentType = Country.PartyName.SocialDemocracyParty;
        break;
      case Country.GovernmentType.Centrism:
        fromGovernmentType = Country.PartyName.CentristParty;
        break;
      case Country.GovernmentType.LiberalProgressive:
      case Country.GovernmentType.ClassicalLiberalism:
      case Country.GovernmentType.LiberalCorporativism:
        fromGovernmentType = Country.PartyName.LiberalProgressiveParty;
        break;
      case Country.GovernmentType.LiberalConservative:
        fromGovernmentType = Country.PartyName.LiberalConservativeParty;
        break;
      case Country.GovernmentType.PopulistConservative:
        fromGovernmentType = Country.PartyName.PopulistConservativeParty;
        break;
      case Country.GovernmentType.RightPopulism:
        fromGovernmentType = Country.PartyName.RightPopulismParty;
        break;
      case Country.GovernmentType.MarketAuthoritarian:
        fromGovernmentType = Country.PartyName.MarketAuthoritarianParty;
        break;
      case Country.GovernmentType.ReactonaryAuthoritarian:
        fromGovernmentType = Country.PartyName.ReactonaryAuthoritarianParty;
        break;
      default:
        fromGovernmentType = Country.PartyName.None;
        break;
    }
    return fromGovernmentType;
  }

  public static int GetPlayersLeftism(GameState gameState, GameRules gameRules)
  {
    return gameState.doctrines.Sum<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, int>) (d => gameRules.leftismOfDoctrines[DoctrinesManager.inst.GetDoctrine(d.Key).Variants[d.Value.branch][d.Value.number]]));
  }

  public static int GetPlayersAuthism(GameState gameState, GameRules gameRules)
  {
    return gameState.doctrines.Sum<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, int>) (d => gameRules.authismOfDoctrines[DoctrinesManager.inst.GetDoctrine(d.Key).Variants[d.Value.branch][d.Value.number]]));
  }

  public static float GetNormalizedLeftism(float absLeft)
  {
    return (float) ((((double) absLeft - -90.0) / 169.0 * 2.0 - 1.0) * -1.0);
  }

  public static float GetNormalizedAuthism(float absAuth)
  {
    return (float) (((double) absAuth - -96.0) / 233.0 * 2.0 - 1.0);
  }

  public static string GetFormattedPoliticalPositionDescription(int leftism, int authoritarianism)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (leftism > 0)
      stringBuilder.AppendLine($"<color=red>{LanguageManager.inst["coordinates_system", "Leftism"]}: {leftism}</color>");
    else if (leftism < 0)
      stringBuilder.AppendLine($"<color=#006400>{LanguageManager.inst["coordinates_system", "Rightism"]}: {-leftism}</color>");
    if (authoritarianism > 0)
      stringBuilder.AppendLine($"<color=purple>{LanguageManager.inst["coordinates_system", "Authoritarianism"]}: {authoritarianism}</color>");
    else if (authoritarianism < 0)
      stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["coordinates_system", "Democracy"]}: {-authoritarianism}</color>");
    return stringBuilder.ToString();
  }

  public static Country.GovernmentType GetPlayerCountryGovernmentType(GameState gameState)
  {
    int leftism = CountryUtils.GetPlayersLeftism(gameState, GameStateManager.inst.GameRules);
    int autorism = CountryUtils.GetPlayersAuthism(gameState, GameStateManager.inst.GameRules);
    Country.GovernmentType countryGovernmentType;
    if (gameState.eventsDone.ContainsKey(66))
    {
      countryGovernmentType = Country.GovernmentType.ConstructingCommunism;
    }
    else
    {
      IEnumerable<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>> source = GameStateManager.inst.GameRules.governmentTypeArea.Where<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>>((Func<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>, bool>) (s => (double) leftism <= (double) s.Value.topX && (double) leftism >= (double) s.Value.bottomX && (double) autorism <= (double) s.Value.topY && (double) autorism >= (double) s.Value.bottomY));
      countryGovernmentType = !source.Any<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>>() ? Country.GovernmentType.LiberalCorporativism : source.First<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>>().Key;
    }
    return countryGovernmentType;
  }

  public static void DeleteCountry(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    country1.activeInGame = false;
    country1.puppetOf = new Countries?();
    country1.puppetType = Country.PuppetType.None;
    country1.economyAlliance = Country.EconomyAllianceType.None;
    country1.militaryAlliance = Country.MilitaryAllianceType.None;
    country1.leaderType = Country.LeaderType.None;
    country1.hasBase = Country.BasesType.None;
    country1.trade = false;
    country1.underOurSanctions = false;
    country1.nuclearPower = false;
    country1.hasNuclearWeapon = false;
    country1.isNuclearWeaponActive = false;
    CountryUtils.ClearDiplomacyButtonsForCountry(gameState, country);
  }

  public static void ClearDiplomacyButtonsForCountry(GameState gameState, Countries country)
  {
    List<int> intList = new List<int>();
    foreach (int key in gameState.activeDiplomacyButtons.Keys)
    {
      if (gameState.activeDiplomacyButtons[key].ContainsKey(country))
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      gameState.activeDiplomacyButtons[key].Remove(country);
      if (gameState.activeDiplomacyButtons[key].Count == 0)
        gameState.activeDiplomacyButtons.Remove(key);
    }
  }

  public static (string, string) GetPartyName(
    GameState gameState,
    Countries country,
    Country.PartyName party)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    if (country == gameState.playerCountry)
      return republicsOfPlayerKeys.Contains(country) && gameState.activeModificators.ContainsKey(69) ? (LanguageManager.inst["foreign_party_names", "USSR_Yakovlev"], LanguageManager.inst["foreign_party_desc", "USSR_Yakovlev"]) : CountryUtils.GetPlayerPartyName(gameState);
    if (republicsOfPlayerKeys.Contains(country))
      return CountryUtils.GetPartyNameForSubject(gameState, country, gameState.countries[country].rulingPartyName);
    return LanguageManager.inst.CheckItemAvailabilityInCategory("foreign_party_names", $"{country}_{party}") ? (LanguageManager.inst["foreign_party_names", $"{country}_{party}"], LanguageManager.inst["foreign_party_desc", $"{country}_{party}"]) : (LanguageManager.inst["foreign_party_names", $"default_{party}"], LanguageManager.inst["foreign_party_desc", $"default_{party}"]);
  }

  public static (string, string) GetPartyNameForSubject(
    GameState gameState,
    Countries country,
    Country.PartyName party)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    int rulingPartyName = (int) gameState.countries[gameState.playerCountry].rulingPartyName;
    int key = (int) gameState.factionsStates.FirstOrDefault<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (faction => gameState.partyStates[faction.Key].playersAlly)).Key;
    if (gameState.activeModificators.ContainsKey(69))
      return (LanguageManager.inst["foreign_party_names", "USSR_Yakovlev"], LanguageManager.inst["foreign_party_desc", "USSR_Yakovlev"]);
    if (gameState.playerCountry == Countries.USSR && gameState.countries[country].puppetType == Country.PuppetType.Autonomy)
      return CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName);
    return LanguageManager.inst.CheckItemAvailabilityInCategory("foreign_party_names", $"{country}_{party}") ? (LanguageManager.inst["foreign_party_names", $"{country}_{party}"], LanguageManager.inst["foreign_party_desc", $"{country}_{party}"]) : (LanguageManager.inst["foreign_party_names", $"default_{party}"], LanguageManager.inst["foreign_party_desc", $"default_{party}"]);
  }

  private static (string, string) GetPlayerPartyName(GameState gameState)
  {
    KeyValuePair<Factions, MultiPartyClass> keyValuePair = gameState.partyStates.FirstOrDefault<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (fra => fra.Value.playersAlly));
    if (gameState.activeModificators.ContainsKey(69) && gameState.playerCountry == Countries.USSR)
      return (LanguageManager.inst["foreign_party_names", "USSR_Yakovlev"], LanguageManager.inst["foreign_party_desc", "USSR_Yakovlev"]);
    string str = $"{gameState.playerCountry}_party{(int) keyValuePair.Key}_{gameState.partyStates[keyValuePair.Key].nameType}";
    return (LanguageManager.inst["foreign_party_names", str], LanguageManager.inst["foreign_party_desc", str]);
  }

  private static string GetPlayerFirstWordName(GameState gameState, Countries country)
  {
    return country != Countries.USSR ? LanguageManager.inst["player_country_desc", country.ToString() ?? ""] : (gameState.doctrines[DoctrineType.ChambersOfParliament].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? LanguageManager.inst["player_country_desc", "union"] : LanguageManager.inst["player_country_desc", "сommonwealth"]);
  }

  private static string GetPlayerSecondWordName(GameState gameState, Countries country)
  {
    string playerSecondWordName = (string) null;
    if (country == Countries.USSR)
    {
      if (!gameState.acceptedDecisions.Contains(112 /*0x70*/))
        playerSecondWordName = LanguageManager.inst["player_country_desc", "soviet"];
      else if (gameState.doctrines[DoctrineType.ChambersOfParliament].branch == AbstractDoctrine.DoctrineBranchType.BottomRight)
        playerSecondWordName = LanguageManager.inst["player_country_desc", "federal"];
      else if ((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Bottom) && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
        playerSecondWordName = LanguageManager.inst["player_country_desc", "democratic"];
    }
    else if (!gameState.acceptedDecisions.Contains(112 /*0x70*/))
      playerSecondWordName = LanguageManager.inst["player_country_desc", "soviet_rep"];
    else if ((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Bottom) && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      playerSecondWordName = LanguageManager.inst["player_country_desc", "democratic_rep"];
    return playerSecondWordName;
  }

  private static string GetPlayerThirdWordName(GameState gameState, Countries country)
  {
    string playerThirdWordName = (string) null;
    if (country == Countries.USSR)
    {
      Country.GovernmentType? governmentType1 = gameState.countries[country].governmentType;
      Country.GovernmentType governmentType2 = Country.GovernmentType.ConstructingCommunism;
      if (governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue)
        playerThirdWordName = LanguageManager.inst["player_country_desc", "communist"];
      else if (!gameState.activeModificators.ContainsKey(89) && (gameState.countries[country].governmentType.Value > Country.GovernmentType.ConstructingCommunism && gameState.countries[country].governmentType.Value < Country.GovernmentType.SocialDemocracy || DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState)))
        playerThirdWordName = LanguageManager.inst["player_country_desc", "socialist"];
      else if (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
        playerThirdWordName = LanguageManager.inst["player_country_desc", "sovereign"];
    }
    else
    {
      Country.GovernmentType? governmentType3 = gameState.countries[country].governmentType;
      Country.GovernmentType governmentType4 = Country.GovernmentType.ConstructingCommunism;
      playerThirdWordName = !(governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue) ? (gameState.activeModificators.ContainsKey(89) || (gameState.countries[country].governmentType.Value <= Country.GovernmentType.ConstructingCommunism || gameState.countries[country].governmentType.Value >= Country.GovernmentType.SocialDemocracy) && !DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsTransisitionalEconomy(gameState) ? (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? LanguageManager.inst["player_country_desc", "sovereign_rep"] : LanguageManager.inst["player_country_desc", "people_rep"]) : LanguageManager.inst["player_country_desc", "socialist_rep"]) : LanguageManager.inst["player_country_desc", "communist_rep"];
    }
    return playerThirdWordName;
  }

  private static string GetPlayerFourWordName(GameState gameState, Countries country)
  {
    return country != Countries.USSR ? LanguageManager.inst["player_country_desc", "republic_rep"] : (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? LanguageManager.inst["player_country_desc", "republic"] : LanguageManager.inst["player_country_desc", "state"]);
  }

  private static string GetPlayerFiveWordName(GameState gameState, Countries country)
  {
    string playerFiveWordName = (string) null;
    if (country != Countries.USSR && gameState.countries[country].puppetType == Country.PuppetType.Autonomy)
      playerFiveWordName = LanguageManager.inst["player_country_desc", "autonomy_rep"];
    return playerFiveWordName;
  }

  private static string GetAbbreviation(GameState gameState, List<string> words, Countries country)
  {
    List<string> source = new List<string>();
    foreach (string word in words)
    {
      if (word.Contains('-'))
        source.AddRange((IEnumerable<string>) word.Split('-', StringSplitOptions.None));
      else
        source.Add(word);
    }
    List<string> list = source.Where<string>((Func<string, bool>) (word => !string.IsNullOrEmpty(word) && char.IsUpper(word[0]))).ToList<string>();
    if (list.Count == 0 || list.Any<string>((Func<string, bool>) (word => word.Length <= 3)) || ModsManager.inst.IsTranslationModLoaded)
      return string.Join(" ", (IEnumerable<string>) list);
    string str1 = list[0].Length > CountryUtils.GetCountryLetterCount(gameState, country) ? list[0].Substring(0, CountryUtils.GetCountryLetterCount(gameState, country)) : list[0];
    if (CountryUtils.AddExceptionCountryName(gameState, country).Item1 && LanguageManager.inst.CheckItemAvailabilityInCategory("country_names", $"{country}_Add0"))
      str1 = LanguageManager.inst["country_names", $"{country}_Add0"];
    string str2 = string.Concat(list.Skip<string>(1).Select<string, string>((Func<string, string>) (word => word.Substring(0, 1))));
    return str1 + str2;
  }

  private static (bool, Countries) AddExceptionCountryName(GameState gameState, Countries country)
  {
    bool flag = false;
    Country country1 = gameState.countries[country];
    if (country == Countries.Czechoslovakia)
      flag = new List<Country.GovernmentType>()
      {
        Country.GovernmentType.ConstructingCommunism,
        Country.GovernmentType.ConservativeSocialism,
        Country.GovernmentType.SocialistReformism,
        Country.GovernmentType.SocialismNationalSpecific,
        Country.GovernmentType.LeftPragmatism,
        Country.GovernmentType.DemocraticSocialism
      }.Contains(country1.governmentType.Value);
    return (flag, country);
  }

  private static int GetCountryLetterCount(GameState gameState, Countries country)
  {
    if (!CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country))
      return 1;
    switch (country)
    {
      case Countries.Moldavia:
      case Countries.Latvia:
      case Countries.Kyrgizia:
      case Countries.Tajikistan:
      case Countries.Georgia:
      case Countries.Mongolia:
      case Countries.Step:
      case Countries.Slavic:
        return 4;
      case Countries.Litva:
      case Countries.Kazakhstan:
      case Countries.Turkmenia:
      case Countries.Azerbaijan:
        return 5;
      case Countries.Estonia:
      case Countries.Uzbekistan:
      case Countries.Armenia:
      case Countries.Finland:
        return 3;
      default:
        return 1;
    }
  }

  public static string GetCountryAbbreviation(string countryName, int letterCount = 0)
  {
    if (string.IsNullOrWhiteSpace(countryName))
      return countryName;
    List<string> list = ((IEnumerable<string>) countryName.Split(new char[2]
    {
      ' ',
      '-'
    }, StringSplitOptions.RemoveEmptyEntries)).Select<string, string>((Func<string, string>) (word => word.Replace("'", ""))).Where<string>((Func<string, bool>) (word => word.Length > 0 && char.IsUpper(word[0]))).ToList<string>();
    if (list.Count == 0)
      return countryName;
    return list.Count == 1 && list[0].Length <= 3 ? list[0] : string.Concat<char>(list.Select<string, char>((Func<string, char>) (word => word[0])));
  }

  public static (string, string) GetCountryPlayerName(GameState gameState, Countries country)
  {
    List<string> stringList = new List<string>();
    ModificatorState modificatorState1;
    if (gameState.playerCountry == Countries.USSR && country == Countries.USSR && gameState.activeModificators.TryGetValue(97, out modificatorState1) && modificatorState1.level == 3 && !gameState.activeModificators.ContainsKey(53))
      country = Countries.Russia;
    if (gameState.activeModificators.ContainsKey(53) && gameState.countries[country].puppetType < Country.PuppetType.PuppetOtherState)
    {
      string countryName = LanguageManager.inst["player_country_desc", $"{country}_empire"];
      return (countryName, CountryUtils.GetCountryAbbreviation(countryName, CountryUtils.GetCountryLetterCount(gameState, country)));
    }
    if (gameState.activeModificators.ContainsKey(53) && gameState.playerCountry == country)
    {
      string countryName = LanguageManager.inst["country_names", $"USSR_monarchy_{gameState.activeModificators[53].level}"];
      return (countryName, CountryUtils.GetCountryAbbreviation(countryName));
    }
    switch (country)
    {
      case Countries.USSR:
        stringList.Add(CountryUtils.GetPlayerFirstWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerFiveWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerFiveWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerSecondWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerSecondWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerThirdWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerThirdWordName(gameState, country));
        if (country == Countries.USSR && gameState.doctrines[DoctrineType.StateStructure].number == 2)
          stringList.Add(LanguageManager.inst["player_country_desc", "autonomy"]);
        stringList.Add(CountryUtils.GetPlayerFourWordName(gameState, country));
        break;
      case Countries.Pridnestrovje:
        stringList.Add(CountryUtils.GetPlayerFirstWordName(gameState, country));
        stringList.Add(LanguageManager.inst["player_country_desc", "Moldavia"]);
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerFiveWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerFiveWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerSecondWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerSecondWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerThirdWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerThirdWordName(gameState, country));
        stringList.Add(CountryUtils.GetPlayerFourWordName(gameState, country));
        break;
      case Countries.Russia:
      case Countries.Transcaucasia:
      case Countries.Step:
      case Countries.Baltia:
      case Countries.Slavic:
        stringList.Add(CountryUtils.GetPlayerFirstWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerSecondWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerSecondWordName(gameState, country));
        stringList.Add(LanguageManager.inst["player_country_desc", "federal_rep"]);
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerThirdWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerThirdWordName(gameState, country));
        stringList.Add(CountryUtils.GetPlayerFourWordName(gameState, country));
        break;
      case Countries.Turkestan:
        stringList.Add(CountryUtils.GetPlayerFirstWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerSecondWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerSecondWordName(gameState, country));
        ModificatorState modificatorState2;
        if (gameState.activeModificators.TryGetValue(97, out modificatorState2) && modificatorState2.level == 6)
          stringList.Add(LanguageManager.inst["player_country_desc", "federal_rep"]);
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerThirdWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerThirdWordName(gameState, country));
        stringList.Add(CountryUtils.GetPlayerFourWordName(gameState, country));
        break;
      default:
        stringList.Add(CountryUtils.GetPlayerFirstWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerFiveWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerFiveWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerSecondWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerSecondWordName(gameState, country));
        if (!string.IsNullOrEmpty(CountryUtils.GetPlayerThirdWordName(gameState, country)))
          stringList.Add(CountryUtils.GetPlayerThirdWordName(gameState, country));
        stringList.Add(CountryUtils.GetPlayerFourWordName(gameState, country));
        break;
    }
    return (string.Join(" ", (IEnumerable<string>) stringList), CountryUtils.GetAbbreviation(gameState, stringList, country));
  }

  public static bool GetBooleanSliderForPlayerCountry(GameState gameState, Countries country)
  {
    ModificatorState modificatorState;
    return country == Countries.USSR && gameState.activeModificators.TryGetValue(97, out modificatorState) && modificatorState.level > 2 && modificatorState.level < 5;
  }

  public static bool CheckIfCountryHasRegion(GameState gameState, Countries country, Regions reg)
  {
    if (country == gameState.playerCountry)
    {
      ModificatorState modificatorState;
      if (gameState.activeModificators.TryGetValue(97, out modificatorState))
      {
        switch (modificatorState.level)
        {
          case 3:
          case 4:
            goto label_4;
        }
      }
      return CountryUtils.GetRepublicsOfPlayerKeys(gameState).Any<Countries>((Func<Countries, bool>) (cou => gameState.regionsStorage[reg] == cou));
    }
label_4:
    return gameState.regionsStorage[reg] == country;
  }

  public static string GetRegionName(GameState gameState, Regions reg)
  {
    return LanguageManager.inst["regions", $"{reg}"];
  }

  public static string GetCountryName(
    GameState gameState,
    Countries country,
    bool letters = false,
    bool addHyperText = false)
  {
    if (country != gameState.playerCountry)
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) || gameState.countries[country].puppetType >= Country.PuppetType.PuppetOtherState)
      {
        string str1 = gameState.countries[country].governmentType.ToString();
        string str2 = gameState.countries[country].specialName ? $"{country}_special" : $"{country}_{str1}";
        string countryName = !LanguageManager.inst.CheckItemAvailabilityInCategory("country_names", str2) ? LanguageManager.inst["country_names", $"{country}_default"] : LanguageManager.inst["country_names", str2];
        if (letters)
        {
          countryName = CountryUtils.GetAbbreviation(gameState, ((IEnumerable<string>) countryName.Split(' ', StringSplitOptions.None)).ToList<string>(), country);
          if (countryName.Length <= 1)
            countryName = CountryUtils.GetCountryName(gameState, country);
        }
        return countryName;
      }
    }
    (string, string) countryPlayerName = CountryUtils.GetCountryPlayerName(gameState, country);
    return letters ? countryPlayerName.Item2 : countryPlayerName.Item1;
  }

  public static string GetMilitaryAllianceNameForCountry(
    GameState gameState,
    Countries country,
    bool full_name = false,
    bool hypertext = false)
  {
    return CountryUtils.GetMilitaryAllianceName(gameState, gameState.countries[country].militaryAlliance, full_name, hypertext);
  }

  public static string GetMilitaryAllianceName(
    GameState gameState,
    Country.MilitaryAllianceType milType = Country.MilitaryAllianceType.None,
    bool full_name = false,
    bool hypertext = false)
  {
    string str1;
    switch (milType)
    {
      case Country.MilitaryAllianceType.NATO:
        str1 = "nato";
        break;
      case Country.MilitaryAllianceType.PartnershipNATO:
        str1 = "nato_partner";
        break;
      case Country.MilitaryAllianceType.WarsawPact:
        str1 = gameState.countries[Countries.Poland].militaryAlliance == Country.MilitaryAllianceType.WarsawPact || gameState.countries[Countries.Poland].puppetType < Country.PuppetType.PuppetOtherState || gameState.regionsStorage[Regions.MainPoland] == Countries.Russia ? "ovd" : "omd";
        break;
      case Country.MilitaryAllianceType.OfficialNeutrality:
        str1 = "neutral";
        break;
      case Country.MilitaryAllianceType.AACS:
        str1 = "adkb";
        break;
      default:
        str1 = "none";
        break;
    }
    string str2 = str1;
    string str3 = full_name ? str2 + "_full" : str2;
    return !hypertext ? LanguageManager.inst["diplomacy_country_icons", str3] : $"<link=militaryAlliance.{milType}><b>{LanguageManager.inst["diplomacy_country_icons", str3]}</b></link>";
  }

  public static string GetEconomicAllianceNameForCountry(
    GameState gameState,
    Countries country,
    bool full_name = false,
    bool hypertext = false)
  {
    return CountryUtils.GetEconomicAllianceName(gameState, gameState.countries[country].economyAlliance, full_name, hypertext);
  }

  private static string GetCOMECONKey(
    GameState gameState,
    Country.EconomyAllianceType economyAllianceType)
  {
    EventCompletionState eventCompletionState;
    bool flag = gameState.eventsDone.TryGetValue(301, out eventCompletionState) && eventCompletionState.choice == 1;
    return economyAllianceType != Country.EconomyAllianceType.COMECON ? (!flag ? "sev_partner" : "OMEC_partner") : (!flag ? "sev" : "OMEC");
  }

  public static string GetEconomicAllianceName(
    GameState gameState,
    Country.EconomyAllianceType ecType = Country.EconomyAllianceType.None,
    bool full_name = false,
    bool hypertext = false)
  {
    string str1;
    switch (ecType)
    {
      case Country.EconomyAllianceType.EU:
        str1 = "eu";
        break;
      case Country.EconomyAllianceType.COMECON:
        str1 = CountryUtils.GetCOMECONKey(gameState, ecType);
        break;
      case Country.EconomyAllianceType.AssociativeCOMECON:
        str1 = CountryUtils.GetCOMECONKey(gameState, ecType);
        break;
      case Country.EconomyAllianceType.WAFT:
        str1 = "free_trade";
        break;
      case Country.EconomyAllianceType.TiesDisruption:
        str1 = "ties_disruption";
        break;
      default:
        str1 = "none";
        break;
    }
    string str2 = str1;
    string str3 = full_name ? str2 + "_full" : str2;
    return !hypertext ? LanguageManager.inst["diplomacy_country_icons", str3] : $"<link=economyAlliance.{ecType}><b>{LanguageManager.inst["diplomacy_country_icons", str3]}</b></link>";
  }

  public static MarketEuropeZone GetZoneType(GameState gameState, Countries thisCountry)
  {
    if (thisCountry == Countries.France)
      return MarketEuropeZone.France;
    if (thisCountry == Countries.Britain)
      return MarketEuropeZone.Britain;
    return thisCountry == gameState.regionsStorage[Regions.MainFRG] ? MarketEuropeZone.Germany : MarketEuropeZone.SmallCountries;
  }

  public static Countries GetEuropeenCountryZone(GameState gameState, Countries thisCountry)
  {
    return new HashSet<Countries>()
    {
      Countries.France,
      Countries.Britain,
      gameState.regionsStorage[Regions.MainFRG]
    }.Contains(thisCountry) ? thisCountry : Countries.Luxemburg;
  }
}
