using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Gamedesign.WarButtonsSystem.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class WarsUtils
{
  public static (string title, string description) GetRegionTypeIconDescription(
    GameState gameState,
    Wars war,
    int sector,
    WarPhysicalRegionInfo.RegionType sectorsTypes,
    int side)
  {
    return WarsUtils.GetSectorDescription(gameState, war, sector, sectorsTypes);
  }

  public static (string title, string description) GetDirectSupplyIconDescription(
    GameState gameState,
    Wars war,
    int sector,
    int side)
  {
    return WarsUtils.GetSupplyLineDescription(gameState, war);
  }

  public static (string title, string description) GetSectorDescription(
    GameState gameState,
    Wars war,
    int sector,
    WarPhysicalRegionInfo.RegionType sectorsTypes)
  {
    return (sectorsTypes != WarPhysicalRegionInfo.RegionType.None ? LanguageManager.inst["wars_window", $"{sectorsTypes}"] : string.Empty, sectorsTypes == WarPhysicalRegionInfo.RegionType.AgriculturalCenter ? $"{LanguageManager.inst["wars_window", "supply_level"]}: +5%\n{LanguageManager.inst["wars_window", "morale"]}: +0.5%" : $"{LanguageManager.inst["wars_window", "supply_level"]}: +10%\n{LanguageManager.inst["wars_window", "morale"]}: +0.3%");
  }

  public static (string title, string description) GetSupplyLineDescription(
    GameState gameState,
    Wars war)
  {
    return (LanguageManager.inst["wars_window", "magistral"], LanguageManager.inst["wars_window", "direct_supply"] + ": +50%");
  }

  public static (string title, string description) GetSidesDescription(
    GameState gameState,
    Wars war,
    int side)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int sideBalance = currentWar.GetSideBalance(side);
    int num = currentWar.GetSideBalance(side) > 50 ? 1 : 2;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddText(LanguageManager.inst["war_sides_names", $"war_{war}_side{side}Text"]).AddEveryMonthInfluenceText();
    switch (war)
    {
      case Wars.AfganWar:
      case Wars.AfganCivilWar:
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war).AddSupplyForSide(gameState, (float) (int) ((double) (sideBalance - 50) / 5.0), war, side).AddHealthCareAccess((float) (100 - sideBalance) / 100f).AddPoliticalPower((float) (sideBalance - 50) / 3f).AddRadicalsPower((float) (sideBalance - 50) / 100f);
        break;
      case Wars.KoreanWar:
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war).AddWarFactionLoyalty(gameState, 2f, Wars.KoreanWar, 1);
        break;
      case Wars.NicaraguanWar:
        textFormatter.AddWarMoraleToEnemySide(gameState, (float) (50 - sideBalance) / 100f, war).AddSupplyForSide(gameState, (float) (int) ((double) (50 - sideBalance) / 5.0), war, side);
        break;
      case Wars.IranIraqWar:
        if (currentWar.PlayersSide(gameState).Value == 2)
        {
          textFormatter.AddCountryRelations(gameState, (float) (sideBalance - 50) / 100f, Countries.SaudiArabia).AddCountryRelations(gameState, (float) (sideBalance - 50) / 100f, Countries.Lebanon).AddCountryRelations(gameState, (float) (sideBalance - 50) / 100f, Countries.Qatar).AddCountryRelations(gameState, (float) (sideBalance - 50) / 100f, Countries.Jordan);
          break;
        }
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war);
        break;
      case Wars.IsraelWar:
        if (currentWar.PlayersSide(gameState).Value == 2)
        {
          textFormatter.AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.SaudiArabia).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Lebanon).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Qatar).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Jordan).AddWarFactionLoyalty(gameState, 2f, Wars.IsraelWar, 2);
          break;
        }
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war);
        break;
      case Wars.AngolanWar:
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (50 - sideBalance) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (50 - sideBalance) / 100f, war).AddSupplyForSide(gameState, (float) (int) ((double) (sideBalance - 50) / 5.0), war, side).AddCountryRelations(gameState, (float) (50 - sideBalance) / 100f, Countries.SouthAfrica);
        break;
      case Wars.KashmirWar:
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war);
        break;
      case Wars.ChineseWar:
        if (currentWar.PlayersSide(gameState).Value == 1)
        {
          textFormatter.AddWarFactionLoyalty(gameState, -2f, Wars.ChineseWar, 1).AddRadicalsPower((float) (100 - sideBalance) / -100f).AddLiberalizationLevel((float) (sideBalance - 50) / 100f).AddSpecialServicesLoyalty((float) (sideBalance - 50) / 100f).AddCountryZoneRelations((float) (sideBalance - 50) / 100f, Country.ZoneType.SovietZone);
          break;
        }
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war);
        break;
      case Wars.EthiopianWar:
        if (currentWar.PlayersSide(gameState).Value == 2)
          textFormatter.AddWarFactionLoyalty(gameState, -2f, Wars.EthiopianWar, 2);
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / -100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / -100f, war);
        break;
      case Wars.SomaliWar:
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 50f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 50f, war);
        break;
      case Wars.AlgerianWar:
        textFormatter.AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.USA).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.France).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Italy).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Britain);
        break;
      case Wars.YemeniteWar:
        if (currentWar.PlayersSide(gameState).Value == 1)
        {
          textFormatter.AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.SaudiArabia).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Lebanon).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Qatar).AddCountryRelations(gameState, (float) (sideBalance - 50) / -100f, Countries.Jordan);
          break;
        }
        textFormatter.AddWarMoraleToOurSideWithBuildings(gameState, (float) (sideBalance - 50) / 100f, war).AddWarMoraleToEnemySide(gameState, (float) (sideBalance - 50) / 100f, war).AddWarFactionLoyalty(gameState, 2f, Wars.YemeniteWar, 2);
        break;
    }
    return (string.Format(LanguageManager.inst["wars_window", "leadingFaction"], (object) LanguageManager.inst["war_sides_names", $"war_{war}_side{side}_subside{num}"], (object) LanguageManager.inst["war_sides_names", $"war_{war}_side{side}"]), textFormatter.Finalize());
  }

  public static void SetEffectFromFactionSide(GameState gameState, GameRules gameRules, Wars war)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int side = currentWar.PlayersSide(gameState).Value;
    int sideBalance = currentWar.GetSideBalance(side);
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    switch (war)
    {
      case Wars.AfganWar:
      case Wars.AfganCivilWar:
        gameState.HealthCareAccess -= (float) (100 - sideBalance) / 100f;
        gameState.PoliticalPower += (float) (sideBalance - 50) / 3f;
        gameState.RadicalsPower += (float) (sideBalance - 50) / 100f;
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (currentWar.PlayersSide(gameState).Value == 1)
            {
              if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
                warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
              warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
            }
            else
            {
              if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
                warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
              warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
            }
          }
          break;
        }
      case Wars.KoreanWar:
        foreach ((int index, WarInfo.WarSectorInfo warSectorInfo) in ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))))
        {
          if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
            warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
          warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
        }
        gameState.currentWars[Wars.KoreanWar].FirstSideBalance += 2;
        break;
      case Wars.NicaraguanWar:
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            WarInfo.WarSectorInfo warSectorInfo = enumerator.Current.Item2;
            if (currentWar.PlayersSide(gameState).Value == 1)
              warSectorInfo.SecondSideMorale += (float) (50 - sideBalance) / 100f;
            else
              warSectorInfo.FirstSideMorale += (float) (50 - sideBalance) / 100f;
          }
          break;
        }
      case Wars.IranIraqWar:
        if (currentWar.PlayersSide(gameState).Value == 2)
        {
          gameState.countries[Countries.SaudiArabia].RelationshipWithPlayer -= (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Lebanon].RelationshipWithPlayer -= (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Qatar].RelationshipWithPlayer -= (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Jordan].RelationshipWithPlayer -= (float) (sideBalance - 50) / 100f;
          break;
        }
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
            warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
          }
          break;
        }
      case Wars.IsraelWar:
        if (currentWar.PlayersSide(gameState).Value == 2)
        {
          gameState.countries[Countries.SaudiArabia].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Lebanon].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Qatar].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Jordan].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.currentWars[Wars.IsraelWar].SecondSideBalance -= 2;
          break;
        }
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
            warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
          }
          break;
        }
      case Wars.AngolanWar:
        foreach ((int index, WarInfo.WarSectorInfo warSectorInfo) in ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))))
        {
          if (currentWar.PlayersSide(gameState).Value == 1)
          {
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale += (float) (50 - sideBalance) / 100f;
            warSectorInfo.SecondSideMorale += (float) (50 - sideBalance) / 100f;
          }
          else
          {
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.SecondSideMorale += (float) (50 - sideBalance) / 100f;
            warSectorInfo.FirstSideMorale += (float) (50 - sideBalance) / 100f;
          }
        }
        gameState.countries[Countries.SouthAfrica].RelationshipWithPlayer -= (float) (50 - sideBalance) / 100f;
        break;
      case Wars.KashmirWar:
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
            warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
          }
          break;
        }
      case Wars.ChineseWar:
        if (currentWar.PlayersSide(gameState).Value == 1)
        {
          gameState.currentWars[Wars.ChineseWar].SecondSideBalance -= 2;
          gameState.RadicalsPower -= (float) (sideBalance - 50) / 100f;
          CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (float) (sideBalance - 50) / 100f);
          gameState.LiberalizationLevel += (float) (sideBalance - 50) / 100f;
          gameState.SpecialServicesLoyalty += (float) (sideBalance - 50) / 100f;
          break;
        }
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
            warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
          }
          break;
        }
      case Wars.EthiopianWar:
        if (currentWar.PlayersSide(gameState).Value == 2)
          gameState.currentWars[Wars.EthiopianWar].SecondSideBalance -= 2;
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale -= (float) (sideBalance - 50) / 100f;
            warSectorInfo.SecondSideMorale -= (float) (sideBalance - 50) / 100f;
          }
          break;
        }
      case Wars.SomaliWar:
        using (IEnumerator<(int, WarInfo.WarSectorInfo)> enumerator = ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            (int index, WarInfo.WarSectorInfo warSectorInfo) = enumerator.Current;
            if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
              warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 50f;
            warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 50f;
          }
          break;
        }
      case Wars.AlgerianWar:
        gameState.countries[Countries.USA].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
        gameState.countries[Countries.France].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
        gameState.countries[Countries.Italy].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
        gameState.countries[Countries.Britain].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
        break;
      case Wars.YemeniteWar:
        if (currentWar.PlayersSide(gameState).Value == 1)
        {
          gameState.countries[Countries.SaudiArabia].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Lebanon].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Qatar].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          gameState.countries[Countries.Jordan].RelationshipWithPlayer += (float) (sideBalance - 50) / 100f;
          break;
        }
        foreach ((int index, WarInfo.WarSectorInfo warSectorInfo) in ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))))
        {
          if (warRegion.sectorsTypes[index] != WarPhysicalRegionInfo.RegionType.None)
            warSectorInfo.FirstSideMorale += (float) (sideBalance - 50) / 100f;
          warSectorInfo.SecondSideMorale += (float) (sideBalance - 50) / 100f;
        }
        gameState.currentWars[Wars.YemeniteWar].SecondSideBalance -= 2;
        break;
    }
  }

  public static string GetAdvisorDescription(GameState gameState, Wars war, Characters advisor)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int advisorsLevel = WarsUtils.GetAdvisorsLevel(gameState, currentWar.playersAdvisor.Value);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatter1.AddText($"{LanguageManager.inst["wars_window", "makeAllBigger"]} +{WarsUtils.GetAdvisorsLevel(gameState, advisor) * 2}", "#006400");
    GameState gameState1 = gameState;
    double num1 = (double) -advisorsLevel / 10.0;
    int? nullable1 = currentWar.PlayersSide(gameState);
    int num2 = 1;
    int country1 = nullable1.GetValueOrDefault() == num2 & nullable1.HasValue ? (int) currentWar.firstSideMapCountry : (int) gameState.currentWars[war].secondSideMapCountry;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatter2.AddDiplomacyVector(gameState1, (float) num1, (Countries) country1);
    GameState gameState2 = gameState;
    double num3 = (double) -advisorsLevel / 5.0;
    int? nullable2 = currentWar.PlayersSide(gameState);
    int num4 = 1;
    int country2 = nullable2.GetValueOrDefault() == num4 & nullable2.HasValue ? (int) currentWar.firstSideMapCountry : (int) currentWar.secondSideMapCountry;
    textFormatter3.AddCountryRelations(gameState2, (float) num3, (Countries) country2);
    return textFormatter1.Finalize();
  }

  public static void StartNewWar(GameState gameState, GameScenario gameScenario, Wars war)
  {
    gameState.currentWars.Add(war, gameScenario.warsStartInfo[war]);
  }

  public static void TickWars(GameState gameState, GameRules gameRules)
  {
    foreach (KeyValuePair<Wars, WarInfo> currentWar in gameState.currentWars)
    {
      foreach (WarButtonsTypes activateButton in currentWar.Value.activateButtons)
        WarButtonsManager.inst.GetButton(activateButton).DoButtonInfluence(gameState, currentWar.Key, -1);
      for (int sectorNumber = 0; sectorNumber < currentWar.Value.sectors.Length; ++sectorNumber)
      {
        foreach (WarButtonsTypes activateButton in currentWar.Value.sectors[sectorNumber].activateButtons)
          WarButtonsManager.inst.GetButton(activateButton).DoButtonInfluence(gameState, currentWar.Key, sectorNumber);
      }
      WarsUtils.SetMorale(gameState, gameRules, currentWar.Key);
      if (currentWar.Value.PlayersSide(gameState).HasValue)
        WarsUtils.SetEffectFromFactionSide(gameState, gameRules, currentWar.Key);
      WarsUtils.SetControlInSectors(gameState, gameRules, currentWar.Key);
      WarsUtils.AttackFullControledSector(gameState, gameRules, currentWar.Key);
      WarsUtils.SetWarStatus(gameState, currentWar.Key);
      WarsUtils.SetRelFromAdv(gameState, currentWar.Key);
    }
  }

  public static void SetRelFromAdv(GameState gameState, Wars war)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int advisorsLevel = currentWar.playersAdvisor.HasValue ? WarsUtils.GetAdvisorsLevel(gameState, currentWar.playersAdvisor.Value) : 0;
    int? nullable = gameState.currentWars[war].PlayersSide(gameState);
    int num = 1;
    Countries key = nullable.GetValueOrDefault() == num & nullable.HasValue ? gameState.currentWars[war].firstSideMapCountry : gameState.currentWars[war].secondSideMapCountry;
    gameState.countries[key].ForeignPolicyVector -= (float) advisorsLevel / 10f;
    gameState.countries[key].RelationshipWithPlayer -= (float) advisorsLevel / 5f;
  }

  public static void SetWarStatus(GameState gameState, Wars war)
  {
    WarInfo currentWar = gameState.currentWars[war];
    if (WarsUtils.GetTotalWarControl(gameState, war) <= 10)
    {
      currentWar.warResultStatus = WarInfo.WarResultStatus.FirstSideWin;
    }
    else
    {
      if (WarsUtils.GetTotalWarControl(gameState, war) < 90)
        return;
      currentWar.warResultStatus = WarInfo.WarResultStatus.SecondSideWin;
    }
  }

  public static void SetControlInSectors(GameState gameState, GameRules gameRules, Wars war)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int? nullable1 = currentWar.PlayersSide(gameState);
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    float[] numArray1 = new float[2]
    {
      (float) (1.0 + (double) currentWar.firstSideSupporters.Count<Countries>() / 20.0),
      (float) (1.0 + (double) currentWar.secondSideSupporters.Count<Countries>() / 20.0)
    };
    float[] numArray2 = new float[2];
    float totalControl1 = currentWar.GetTotalControl(1);
    float totalControl2 = currentWar.GetTotalControl(2);
    foreach ((int index1, WarInfo.WarSectorInfo warSectorInfo) in ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).Where<(int, WarInfo.WarSectorInfo)>((Func<(int, WarInfo.WarSectorInfo), bool>) (s => (double) s.info.Control > 0.0 && (double) s.info.Control < 100.0)))
    {
      numArray2[0] = warSectorInfo.FirstSideMorale;
      numArray2[1] = warSectorInfo.SecondSideMorale;
      if (warSectorInfo.activateButtons.Contains(WarButtonsTypes.DisruptSupply) && nullable1.HasValue)
      {
        int? nullable2 = nullable1;
        int num = 1;
        if (nullable2.GetValueOrDefault() == num & nullable2.HasValue)
          numArray2[0] *= numArray1[0];
        else
          numArray2[1] *= numArray1[1];
      }
      else
      {
        numArray2[0] *= numArray1[0];
        numArray2[1] *= numArray1[1];
      }
      if (currentWar.firstSideSupporters.Contains(Countries.USA) && gameState.technologies[ScienceTree.American][2].state == TechnologyStatus.TechnologyState.Completed)
        numArray2[0] *= 1.05f;
      else if (currentWar.secondSideSupporters.Contains(Countries.USA) && gameState.technologies[ScienceTree.American][2].state == TechnologyStatus.TechnologyState.Completed)
        numArray2[1] *= 1.05f;
      switch (gameState.americanPresident)
      {
        case AmericanPresident.Raegan:
        case AmericanPresident.Bush:
        case AmericanPresident.Clinton:
        case AmericanPresident.Ducacis:
        case AmericanPresident.Sanders:
        case AmericanPresident.Dole:
          if (currentWar.secondSideSupporters.Contains(Countries.USA))
          {
            warSectorInfo.Control += gameState.AmericanArmyLevel / 40f;
            break;
          }
          if (currentWar.firstSideSupporters.Contains(Countries.USA))
          {
            warSectorInfo.Control -= gameState.AmericanArmyLevel / 40f;
            break;
          }
          break;
      }
      warSectorInfo.Control -= (float) warRegion.adjacentRegions[index1].Count<Regions>((Func<Regions, bool>) (region => WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, 1, war, gameState.regionsStorage[region]))) / 10f;
      warSectorInfo.Control += (float) warRegion.adjacentRegions[index1].Count<Regions>((Func<Regions, bool>) (region => WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, 2, war, gameState.regionsStorage[region]))) / 10f;
      if (warSectorInfo.ControlledBy == 1)
      {
        if ((double) warSectorInfo.ControlBySide(1) <= 99.0 && (double) totalControl1 > 50.0 && (double) totalControl1 <= 80.0)
          warSectorInfo.Control += totalControl1 / 130f;
        else if ((double) totalControl1 >= 88.0)
          warSectorInfo.Control -= totalControl1 / 200f;
      }
      else if ((double) warSectorInfo.ControlBySide(2) <= 99.0 && (double) totalControl2 > 50.0 && (double) totalControl2 <= 80.0)
        warSectorInfo.Control -= totalControl2 / 130f;
      else if ((double) totalControl2 >= 88.0)
        warSectorInfo.Control += totalControl2 / 200f;
      bool flag = (double) numArray2[0] > (double) numArray2[1];
      float num1 = Mathf.Abs(numArray2[0] - numArray2[1]) / 10f * Mathf.Max(0.1f, (float) (1.0 - (flag ? (double) warSectorInfo.ControlBySide(1) / 100.0 : (double) warSectorInfo.ControlBySide(2) / 100.0) / 1.100000023841858));
      if (flag)
        warSectorInfo.Control -= num1;
      else
        warSectorInfo.Control += num1;
      (int, int, int) valueTuple = (0, 0, 0);
      for (int index2 = 0; index2 < currentWar.sectors.Length; ++index2)
      {
        if (warRegion.adjacentSectors[index1].Contains(index2))
        {
          ++valueTuple.Item3;
          if ((double) currentWar.sectors[index2].Control <= 40.0)
          {
            ++valueTuple.Item1;
            if ((double) currentWar.sectors[index2].Control <= 15.0)
              currentWar.sectors[index1].Control -= 0.1f;
          }
          else if ((double) currentWar.sectors[index2].Control >= 60.0)
          {
            ++valueTuple.Item2;
            if ((double) currentWar.sectors[index2].Control >= 85.0)
              currentWar.sectors[index1].Control += 0.1f;
          }
        }
      }
      if (valueTuple.Item3 == valueTuple.Item1 && WarsUtils.HasDirectSupplyForSector(gameState, gameRules, 1, war, index1))
        currentWar.sectors[index1].Control -= 0.5f;
      else if (valueTuple.Item3 == valueTuple.Item2 && WarsUtils.HasDirectSupplyForSector(gameState, gameRules, 2, war, index1))
        currentWar.sectors[index1].Control += 0.5f;
    }
  }

  public static void AttackFullControledSector(GameState gameState, GameRules gameRules, Wars war)
  {
    WarInfo currentWar = gameState.currentWars[war];
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    foreach ((int key, WarInfo.WarSectorInfo warSectorInfo) in ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))).Where<(int, WarInfo.WarSectorInfo)>((Func<(int, WarInfo.WarSectorInfo), bool>) (s => (double) s.info.Control == 0.0 || (double) s.info.Control == 100.0)))
    {
      for (int index = 0; index < currentWar.sectors.Length; ++index)
      {
        if (warRegion.adjacentSectors[key].Contains(index))
        {
          if ((double) warSectorInfo.Control == 100.0 && (double) currentWar.sectors[index].Control < 40.0)
          {
            float num = (float) ((40.0 - (double) currentWar.sectors[index].Control) / 10.0);
            currentWar.sectors[index].Control -= num;
            currentWar.sectors[key].Control -= num;
          }
          else if ((double) warSectorInfo.Control == 0.0 && (double) currentWar.sectors[index].Control > 60.0)
          {
            float num = (float) (((double) currentWar.sectors[index].Control - 60.0) / 10.0);
            currentWar.sectors[index].Control -= num;
            warSectorInfo.Control += num;
          }
        }
      }
    }
  }

  public static void SetMorale(GameState gameState, GameRules gameRules, Wars war)
  {
    WarInfo currentWar = gameState.currentWars[war];
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    int num = currentWar.playersAdvisor.HasValue ? WarsUtils.GetAdvisorsLevel(gameState, currentWar.playersAdvisor.Value) * 2 : 0;
    foreach ((int index, WarInfo.WarSectorInfo warSectorInfo) in ((IEnumerable<WarInfo.WarSectorInfo>) currentWar.sectors).Select<WarInfo.WarSectorInfo, (int, WarInfo.WarSectorInfo)>((Func<WarInfo.WarSectorInfo, int, (int, WarInfo.WarSectorInfo)>) ((r, i) => (i, r))))
    {
      int supplyLevel1 = WarsUtils.GetRegionSupplyAndDescription(gameState, gameRules, 1, war, index).supplyLevel;
      int supplyLevel2 = WarsUtils.GetRegionSupplyAndDescription(gameState, gameRules, 2, war, index).supplyLevel;
      int controlledBy = warSectorInfo.ControlledBy;
      if (currentWar.PlayersSide(gameState).HasValue)
      {
        if (currentWar.PlayersSide(gameState).Value == 1)
          warSectorInfo.FirstSideMorale += (float) num;
        else
          warSectorInfo.SecondSideMorale += (float) num;
      }
      if (warRegion.sectorsTypes[index] == WarPhysicalRegionInfo.RegionType.AgriculturalCenter && !warSectorInfo.wasDestroyed)
        warSectorInfo.AddSectorLeaderMorale(0.5f);
      else if (warRegion.sectorsTypes[index] == WarPhysicalRegionInfo.RegionType.IndustrialCenter && !warSectorInfo.wasDestroyed)
        warSectorInfo.AddSectorLeaderMorale(0.3f);
      if ((double) supplyLevel1 >= (double) warSectorInfo.FirstSideMorale)
        warSectorInfo.FirstSideMorale += Mathf.Max(0.1f, (float) (((double) supplyLevel1 - (double) warSectorInfo.FirstSideMorale) / 5.0));
      else
        warSectorInfo.FirstSideMorale -= Mathf.Max(0.1f, (float) (((double) warSectorInfo.FirstSideMorale - (double) supplyLevel1) / 10.0));
      if ((double) supplyLevel2 >= (double) warSectorInfo.SecondSideMorale)
        warSectorInfo.SecondSideMorale += Mathf.Max(0.1f, (float) (((double) supplyLevel2 - (double) warSectorInfo.SecondSideMorale) / 5.0));
      else
        warSectorInfo.SecondSideMorale -= Mathf.Max(0.1f, (float) (((double) warSectorInfo.SecondSideMorale - (double) supplyLevel2) / 10.0));
      foreach (KeyValuePair<int, HashSet<int>> adjacentSector in warRegion.adjacentSectors)
      {
        if (currentWar.sectors[adjacentSector.Key].ControlledBy == 1)
        {
          warSectorInfo.FirstSideMorale += 0.25f;
          warSectorInfo.SecondSideMorale -= 0.25f;
        }
        else
        {
          warSectorInfo.SecondSideMorale += 0.25f;
          warSectorInfo.SecondSideMorale -= 0.25f;
        }
      }
      warSectorInfo.FirstSideMorale += (float) warRegion.adjacentRegions[index].Count<Regions>((Func<Regions, bool>) (region => WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, 1, war, gameState.regionsStorage[region]))) / 5f;
      warSectorInfo.SecondSideMorale += (float) warRegion.adjacentRegions[index].Count<Regions>((Func<Regions, bool>) (region => WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, 2, war, gameState.regionsStorage[region]))) / 5f;
    }
  }

  public static void SetWarAdvisor(GameState gameState, Wars war, Characters? newAdvisor)
  {
    if (!newAdvisor.HasValue)
    {
      gameState.currentWars[war].playersAdvisor = new Characters?();
    }
    else
    {
      if (!newAdvisor.HasValue)
        return;
      foreach (KeyValuePair<Wars, WarInfo> currentWar in gameState.currentWars)
      {
        Characters? playersAdvisor = currentWar.Value.playersAdvisor;
        Characters? nullable = newAdvisor;
        if (playersAdvisor.GetValueOrDefault() == nullable.GetValueOrDefault() & playersAdvisor.HasValue == nullable.HasValue)
          currentWar.Value.playersAdvisor = new Characters?();
      }
      gameState.currentWars[war].playersAdvisor = newAdvisor;
      gameState.PoliticalPower -= 25f;
    }
  }

  public static IEnumerable<(bool canBeAppointed, string description, Characters character)> GetAvalibleAdvisors(
    GameState gameState,
    Wars war)
  {
    Characters? currentAdvisor = gameState.currentWars[war].playersAdvisor;
    List<Characters> occupied = gameState.currentWars.Where<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (w => w.Value.playersAdvisor.HasValue)).Select<KeyValuePair<Wars, WarInfo>, Characters>((Func<KeyValuePair<Wars, WarInfo>, Characters>) (w => w.Value.playersAdvisor.Value)).ToList<Characters>();
    WarInfo warInfo = gameState.currentWars[war];
    return (IEnumerable<(bool, string, Characters)>) gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (politic =>
    {
      int key = (int) politic.Key;
      Characters? nullable = currentAdvisor;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue) && politic.Key != gameState.gameCharacter && politic.Value.status == CharacterInfo.PoliticStatus.Alive && !gameState.politicPositions[politic.Key].HasValue && !occupied.Contains(politic.Key);
    })).Select<KeyValuePair<Characters, CharacterInfo>, (bool, string, Characters)>((Func<KeyValuePair<Characters, CharacterInfo>, (bool, string, Characters)>) (politic =>
    {
      (bool, string) avaibilityOfAdvisor = WarsUtils.GetAvaibilityOfAdvisor(gameState, politic.Value, warInfo);
      return (avaibilityOfAdvisor.Item1, avaibilityOfAdvisor.Item2, politic.Key);
    })).OrderByDescending<(bool, string, Characters), bool>((Func<(bool, string, Characters), bool>) (p => p.isAvailable));
  }

  private static (bool, string) GetAvaibilityOfAdvisor(
    GameState gameState,
    CharacterInfo charInfo,
    WarInfo warInfo)
  {
    if (charInfo.traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.GlasnostActivist || t == Traits.Peaceful || t == Traits.Partocrat || t == Traits.Dissident || t == Traits.Intelligent)))
      return (false, LanguageManager.inst["wars_window", "cantWant"] ?? "");
    if (charInfo.traits.Contains(Traits.Atlantophile) && (warInfo.IsTheWrongSideWithPlayer(gameState, Countries.USA) || warInfo.IsTheWrongSideWithPlayer(gameState, Countries.Britain)))
      return ((warInfo.IsTheWrongSideWithPlayer(gameState, Countries.USA) ? 0 : (!warInfo.IsTheWrongSideWithPlayer(gameState, Countries.Britain) ? 1 : 0)) != 0, $"{CountryUtils.GetCountryName(gameState, Countries.USA)}, {CountryUtils.GetCountryName(gameState, Countries.Britain)} - {LanguageManager.inst["wars_window", "notOurEnemies"]}");
    if (charInfo.traits.Contains(Traits.Atlantophobe) && (warInfo.IsTheSameSideWithPlayer(gameState, Countries.USA) || warInfo.IsTheSameSideWithPlayer(gameState, Countries.Britain)))
      return ((warInfo.IsTheSameSideWithPlayer(gameState, Countries.USA) ? 0 : (!warInfo.IsTheSameSideWithPlayer(gameState, Countries.Britain) ? 1 : 0)) != 0, $"{CountryUtils.GetCountryName(gameState, Countries.USA)}, {CountryUtils.GetCountryName(gameState, Countries.Britain)} - {LanguageManager.inst["wars_window", "notOurAllies"]}");
    if (charInfo.traits.Contains(Traits.Orientalist) && warInfo.IsTheWrongSideWithPlayer(gameState, Countries.China))
      return (!warInfo.IsTheWrongSideWithPlayer(gameState, Countries.China), $"{CountryUtils.GetCountryName(gameState, Countries.China)} - {LanguageManager.inst["wars_window", "notOurEnemies"]}");
    if (charInfo.traits.Contains(Traits.Hedonist) && charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] >= 3)
      return (charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] < 3, LanguageManager.inst["wars_window", "doesntWant"] ?? "");
    return charInfo.traits.Contains(Traits.Peaceful) && charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] >= 3 ? (charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] < 3, LanguageManager.inst["wars_window", "doesntWant"] ?? "") : (true, LanguageManager.inst["wars_window", "politicIsReady"]);
  }

  public static int GetAdvisorsLevel(GameState gameState, Characters character)
  {
    CharacterInfo character1 = gameState.characters[character];
    float num = (float) ((gameState.characters[character].traits.Contains(Traits.StrongArm) ? 0.5 : 0.0) + (gameState.characters[character].traits.Contains(Traits.EffectiveManager) ? 0.5 : 0.0));
    return (int) Mathf.Min((float) ((double) (character1.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] + character1.charLevel[CharacterInfo.PoliticCharacteristic.Thrift]) / 2.0 + (double) character1.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] / 3.0) + num, 5f);
  }

  public static int GetTotalWarControl(GameState gameState, Wars war)
  {
    return Convert.ToInt32(((IEnumerable<WarInfo.WarSectorInfo>) gameState.currentWars[war].sectors).Average<WarInfo.WarSectorInfo>((Func<WarInfo.WarSectorInfo, float>) (sector => sector.Control)));
  }

  public static int GetTotalWarControlSide1(GameState gameState, Wars war)
  {
    return 100 - WarsUtils.GetTotalWarControl(gameState, war);
  }

  public static int GetTotalWarControlSide2(GameState gameState, Wars war)
  {
    return WarsUtils.GetTotalWarControl(gameState, war);
  }

  public static bool IsCountryEnemyForSide(
    GameState gameState,
    GameRules gameRules,
    int side,
    Wars war,
    Countries country)
  {
    return WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, side == 1 ? 2 : 1, war, country);
  }

  public static bool IsCountryFriendlyForSide(
    GameState gameState,
    GameRules gameRules,
    int side,
    Wars war,
    Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    WarInfo currentWar = gameState.currentWars[war];
    HashSet<Countries> countriesSet = side == 1 ? currentWar.firstSideSupporters : currentWar.secondSideSupporters;
    int? nullable = currentWar.PlayersSide(gameState);
    int num = side;
    Countries? puppetOf;
    if (nullable.GetValueOrDefault() == num & nullable.HasValue)
    {
      if (!CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country1) && !CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country1))
      {
        puppetOf = country1.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
          goto label_4;
      }
      return true;
    }
label_4:
    foreach (Countries key in countriesSet)
    {
      if (countriesSet.Contains(key))
      {
        if (!CountryUtils.IsCountriesTheSameMilitaryAlliance(country1, gameState.countries[key]) && !CountryUtils.IsCountriesTheSameEconAlliance(country1, gameState.countries[key]))
        {
          puppetOf = country1.puppetOf;
          Countries countries = key;
          if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
            continue;
        }
        return true;
      }
    }
    switch (war)
    {
      case Wars.AfganWar:
        switch (side)
        {
          case 1:
            if (country == Countries.USSR || country == Countries.Uzbekistan || country == Countries.Tajikistan)
              return true;
            break;
          case 2:
            if (country == Countries.Pakistan || country == Countries.Iran || country == Countries.China)
              return true;
            break;
        }
        break;
      case Wars.KoreanWar:
        switch (side)
        {
          case 1:
            if (country == Countries.China || country == Countries.Russia)
              return true;
            break;
          case 2:
            if (country == Countries.Japan || country == Countries.Taiwan)
              return true;
            break;
        }
        break;
      case Wars.NicaraguanWar:
        switch (side)
        {
          case 1:
            if (country == Countries.Salvador || country == Countries.Cuba)
              return true;
            break;
          case 2:
            if (country == Countries.CostaRica || country == Countries.Honduras)
              return true;
            break;
        }
        break;
      case Wars.IranIraqWar:
        switch (side)
        {
          case 1:
            if (country == Countries.SaudiArabia || country == Countries.Kuwait || country == Countries.Jordan || country == Countries.USSR)
              return true;
            break;
          case 2:
            if (country == Countries.Iran || country == Countries.Pakistan || country == Countries.Turkmenia || country == Countries.Syria || country == Countries.IraqKurdistan || country == Countries.Azerbaijan || country == Countries.Turkey)
              return true;
            break;
        }
        break;
      case Wars.IsraelWar:
        switch (side)
        {
          case 1:
            if (country == Countries.Syria || country == Countries.Lebanon || country == Countries.Egypt)
              return true;
            break;
          case 2:
            if (country == Countries.Jordan || country == Countries.SaudiArabia)
              return true;
            break;
        }
        break;
      case Wars.AngolanWar:
        switch (side)
        {
          case 1:
            if (country == Countries.Namibia)
              return true;
            break;
          case 2:
            if (country == Countries.Zaire || country == Countries.Zambia)
              return true;
            break;
        }
        break;
      case Wars.KashmirWar:
        switch (side)
        {
          case 1:
            if (country == Countries.India || country == Countries.Tajikistan || country == Countries.Tibet)
              return true;
            break;
          case 2:
            if (country == Countries.Uyghuristan || country == Countries.Khalistan)
              return true;
            break;
        }
        break;
      case Wars.ChineseWar:
        switch (side)
        {
          case 1:
            if (country == Countries.SouthKorea || country == Countries.Japan || country == Countries.India || country == Countries.Kazakhstan || country == Countries.Kyrgizia || country == Countries.Taiwan)
              return true;
            break;
          case 2:
            if (country == Countries.NorthKorea || country == Countries.Pakistan || country == Countries.Tajikistan || country == Countries.Vietnam)
              return true;
            break;
        }
        break;
      case Wars.EthiopianWar:
        switch (side)
        {
          case 1:
            if (country == Countries.SouthYemen || country == Countries.Israel)
              return true;
            break;
          case 2:
            if (country == Countries.Kenya || country == Countries.Somali || country == Countries.Sudan || country == Countries.SaudiArabia || country == Countries.Egypt || country == Countries.Djibouti)
              return true;
            break;
        }
        break;
      case Wars.SomaliWar:
        switch (side)
        {
          case 1:
            if (country == Countries.SouthYemen || country == Countries.NorthYemen)
              return true;
            break;
          case 2:
            if (country == Countries.Kenya || country == Countries.Ethiopia || country == Countries.Djibouti)
              return true;
            break;
        }
        break;
      case Wars.AlgerianWar:
        switch (side)
        {
          case 1:
            if (country == Countries.Tunisia || country == Countries.Egypt || country == Countries.France || country == Countries.Italy)
              return true;
            break;
          case 2:
            if (country == Countries.Libia || country == Countries.Marocco || country == Countries.Sudan)
              return true;
            break;
        }
        break;
      case Wars.YemeniteWar:
        switch (side)
        {
          case 1:
            if (country == Countries.Egypt || country == Countries.Somali || country == Countries.SaudiArabia || country == Countries.Oman)
              return true;
            break;
          case 2:
            if (country == Countries.Libia || country == Countries.Syria || country == Countries.Ethiopia || country == Countries.Erithrea)
              return true;
            break;
        }
        break;
      case Wars.AfganCivilWar:
        switch (side)
        {
          case 1:
            if (country == Countries.Pakistan)
              return true;
            break;
          case 2:
            if (country == Countries.Iran || country == Countries.Uzbekistan || country == Countries.Tajikistan || country == Countries.Turkmenia)
              return true;
            break;
        }
        break;
    }
    return false;
  }

  public static bool CanReceiveBonusesFromBuildings(
    GameState gameState,
    GameRules gameRules,
    int side,
    Wars war,
    int sectorNumber)
  {
    return side == gameState.currentWars[war].sectors[sectorNumber].ControlledBy;
  }

  public static bool HasDirectSupplyForSector(
    GameState gameState,
    GameRules gameRules,
    int side,
    Wars war,
    int sectorNumber)
  {
    WarInfo currentWar = gameState.currentWars[war];
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    if (!WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side, war, sectorNumber))
      return false;
    foreach (WarPhysicalRegionInfo.SupplyLine supplyLine in warRegion.supplyLines)
    {
      if (!WarsUtils.IsCountryEnemyForSide(gameState, gameRules, side, war, gameState.regionsStorage[supplyLine.startRegion]))
      {
        foreach (int point in supplyLine.points)
        {
          if (WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side, war, point))
          {
            if (point == sectorNumber)
              return true;
          }
          else
            break;
        }
      }
    }
    return false;
  }

  public static (int supplyLevel, string description) GetRegionSupplyAndDescription(
    GameState gameState,
    GameRules gameRules,
    int side,
    Wars war,
    int sectorNumber)
  {
    WarInfo currentWar = gameState.currentWars[war];
    WarPhysicalRegionInfo currentRegionInfo = gameRules.warRegions[currentWar.region];
    StringBuilder stringBuilder = new StringBuilder();
    int num1 = 50;
    stringBuilder.AppendLine($"{LanguageManager.inst["wars_window", "basedSupply"]}: {num1}%");
    int? nullable;
    if (currentWar.PlayersSide(gameState).HasValue && currentWar.playersAdvisor.HasValue)
    {
      int num2 = side;
      nullable = currentWar.PlayersSide(gameState);
      int num3 = nullable.Value;
      if (num2 == num3)
      {
        int num4 = WarsUtils.GetAdvisorsLevel(gameState, currentWar.playersAdvisor.Value) * 2;
        num1 += num4;
        stringBuilder.AppendLine($"{LanguageManager.inst["wars_window", "fromAdvisor"]}: +{num4}%");
      }
    }
    if (!WarsUtils.HasDirectSupplyForSector(gameState, gameRules, side, war, sectorNumber))
    {
      num1 -= 50;
      stringBuilder.AppendLine(LanguageManager.inst["wars_window", "noDirectSupply"] + ": -50%");
    }
    if (currentRegionInfo.adjacentSectors[sectorNumber].Any<int>((Func<int, bool>) (adjacentSector => WarsUtils.HasDirectSupplyForSector(gameState, gameRules, side, war, adjacentSector) || currentRegionInfo.adjacentRegions[adjacentSector].Any<Regions>((Func<Regions, bool>) (region => WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, side, war, gameState.regionsStorage[region]))))))
    {
      num1 += 10;
      stringBuilder.AppendLine(LanguageManager.inst["wars_window", "indirectSupply"] + ": +10%");
    }
    if (currentRegionInfo.adjacentRegions[sectorNumber].Any<Regions>((Func<Regions, bool>) (region => WarsUtils.IsCountryFriendlyForSide(gameState, gameRules, side, war, gameState.regionsStorage[region]))))
    {
      num1 += 20;
      stringBuilder.AppendLine(LanguageManager.inst["wars_window", "alliesSupply"] + ": +20%");
    }
    if (currentWar.sectors[sectorNumber].napalmAttacked)
    {
      int num5 = side;
      nullable = currentWar.PlayersSide(gameState);
      int num6 = nullable.Value;
      if (num5 != num6)
      {
        num1 -= 25;
        stringBuilder.AppendLine(LanguageManager.inst["wars_window", "napalmed"] + ": -25%");
      }
    }
    if (currentWar.sectors[sectorNumber].chemicalAttacked)
    {
      int num7 = side;
      nullable = currentWar.PlayersSide(gameState);
      int num8 = nullable.Value;
      if (num7 != num8)
      {
        num1 -= 25;
        stringBuilder.AppendLine(LanguageManager.inst["wars_window", "chemicaled"] + ": -25%");
      }
    }
    if (currentWar.activateButtons.Contains(WarButtonsTypes.Subside))
    {
      int num9 = side;
      nullable = currentWar.PlayersSide(gameState);
      int num10 = nullable.Value;
      if (num9 == num10)
      {
        num1 += 5;
        stringBuilder.AppendLine(LanguageManager.inst["wars_window", "MICed"] + ": +5%");
      }
    }
    if (!currentWar.sectors[sectorNumber].wasDestroyed && WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side, war, sectorNumber))
    {
      switch (currentRegionInfo.sectorsTypes[sectorNumber])
      {
        case WarPhysicalRegionInfo.RegionType.AgriculturalCenter:
          stringBuilder.AppendLine(LanguageManager.inst["wars_window", "agricultural_center"] + ": +5%");
          num1 += 5;
          break;
        case WarPhysicalRegionInfo.RegionType.IndustrialCenter:
          stringBuilder.AppendLine(LanguageManager.inst["wars_window", "industrial_center"] + ": +10%");
          num1 += 10;
          break;
      }
    }
    if (war == Wars.AfganWar)
    {
      nullable = currentWar.PlayersSide(gameState);
      if (nullable.HasValue)
      {
        int num11 = side;
        nullable = currentWar.PlayersSide(gameState);
        int num12 = nullable.Value;
        if (num11 == num12)
        {
          float num13 = (float) (currentWar.GetSideBalance(side) - 50) / 5f;
          num1 += (int) num13;
          stringBuilder.AppendLine($"{LanguageManager.inst["wars_window", "fromFactionSide"]}: {(int) num13: +#;-#}%");
        }
      }
    }
    else if (war == Wars.NicaraguanWar)
    {
      nullable = currentWar.PlayersSide(gameState);
      if (nullable.HasValue)
      {
        int num14 = side;
        nullable = currentWar.PlayersSide(gameState);
        int num15 = nullable.Value;
        if (num14 == num15)
        {
          float num16 = (float) (50 - currentWar.GetSideBalance(side)) / 5f;
          num1 += (int) num16;
          stringBuilder.AppendLine($"{LanguageManager.inst["wars_window", "fromFactionSide"]}: {(int) num16: +#;-#}%");
        }
      }
    }
    if (war == Wars.AngolanWar)
    {
      nullable = currentWar.PlayersSide(gameState);
      if (nullable.HasValue)
      {
        int num17 = side;
        nullable = currentWar.PlayersSide(gameState);
        int num18 = nullable.Value;
        if (num17 == num18)
        {
          float num19 = (float) (currentWar.GetSideBalance(side) - 50) / 5f;
          num1 += (int) num19;
          stringBuilder.AppendLine($"{LanguageManager.inst["wars_window", "fromFactionSide"]}: {(int) num19: +#;-#}%");
        }
      }
    }
    return (Mathf.Clamp(num1, 0, 100), stringBuilder.ToString());
  }
}
