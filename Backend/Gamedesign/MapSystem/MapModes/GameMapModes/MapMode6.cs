using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(6)]
public class MapMode6 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    float num = 0.0f;
    Dictionary<StatisticImpactSourceType, float> source;
    if (gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources.TryGetValue(country, out source))
      num = source.Where<KeyValuePair<StatisticImpactSourceType, float>>((Func<KeyValuePair<StatisticImpactSourceType, float>, bool>) (change => (double) change.Value != 0.0)).Sum<KeyValuePair<StatisticImpactSourceType, float>>((Func<KeyValuePair<StatisticImpactSourceType, float>, float>) (change => (float) Math.Round((double) change.Value, 2)));
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      return new (string, string)?((string.Empty, $"{LanguageManager.inst["map_left_panel_ui", "lib_vector"]}: {gameState.countries[country].LiberalizationVector:+0.##;-0.##} ({num:+0.##;-0.##})"));
    return gameState.countries[country].leaderType != Country.LeaderType.None ? new (string, string)?((string.Empty, $"{LanguageManager.inst["leader_type_name", "Icon_name"]}: {LanguageManager.inst["leader_type_name", $"{gameState.countries[country].leaderType}"]}")) : new (string, string)?();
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
        if (puppetOf1.GetValueOrDefault() == puppetOf2.GetValueOrDefault() & puppetOf1.HasValue == puppetOf2.HasValue && gameState.countries[key1].puppetType < Country.PuppetType.PuppetOtherState && gameState.countries[key2].puppetType < Country.PuppetType.PuppetOtherState)
          return MapBorderType.Semitransparent;
        goto label_8;
      }
    }
    puppetOf1 = gameState.countries[key1].puppetOf;
    Countries countries3 = key2;
    Countries key3 = puppetOf1.GetValueOrDefault() == countries3 & puppetOf1.HasValue ? key1 : key2;
    if (gameState.countries[key3].puppetType < Country.PuppetType.PuppetOtherState)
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
    Country country1 = gameState.countries[gameState.regionsStorage[region]];
    if (country1.leaderType != Country.LeaderType.None)
    {
      Color countryRegionsColor;
      switch (country1.leaderType)
      {
        case Country.LeaderType.Loyal:
          countryRegionsColor = gameRules.governmentTypeTypeColors[Country.GovernmentType.LeftPragmatism].FromTupleToColor();
          break;
        case Country.LeaderType.Moderate:
          countryRegionsColor = gameRules.governmentTypeTypeColors[Country.GovernmentType.LeftNationalism].FromTupleToColor();
          break;
        case Country.LeaderType.Separatist:
          countryRegionsColor = gameRules.governmentTypeTypeColors[Country.GovernmentType.LiberalProgressive].FromTupleToColor();
          break;
        default:
          countryRegionsColor = Color.white;
          break;
      }
      return countryRegionsColor;
    }
    return CountryUtils.ShouldLibVectorBeDisplayed(gameState, country) ? Color.Lerp(Color.blue, (Color) new Color32(byte.MaxValue, (byte) 128 /*0x80*/, (byte) 0, byte.MaxValue), (float) ((100.0 - (double) country1.LiberalizationVector) * 0.009999999776482582)) : Color.white;
  }
}
