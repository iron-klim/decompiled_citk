using Backend.Managers;
using Backend.OtherUtils;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(3)]
public class MapMode3 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    return new (string, string)?((string.Empty, LanguageManager.inst["government_type", $"{gameState.countries[country].governmentType}"]));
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
        if (puppetOf1.GetValueOrDefault() == puppetOf2.GetValueOrDefault() & puppetOf1.HasValue == puppetOf2.HasValue)
        {
          Country.GovernmentType? governmentType1 = gameState.countries[key1].governmentType;
          Country.GovernmentType? governmentType2 = gameState.countries[key2].governmentType;
          if (governmentType1.GetValueOrDefault() == governmentType2.GetValueOrDefault() & governmentType1.HasValue == governmentType2.HasValue && gameState.countries[key1].puppetType < Country.PuppetType.PuppetOtherState && gameState.countries[key2].puppetType < Country.PuppetType.PuppetOtherState)
            return MapBorderType.Semitransparent;
          goto label_9;
        }
        goto label_9;
      }
    }
    puppetOf1 = gameState.countries[key1].puppetOf;
    Countries countries3 = key2;
    Countries key3 = puppetOf1.GetValueOrDefault() == countries3 & puppetOf1.HasValue ? key1 : key2;
    Country.GovernmentType? governmentType3 = gameState.countries[key1].governmentType;
    Country.GovernmentType? governmentType4 = gameState.countries[key2].governmentType;
    if (governmentType3.GetValueOrDefault() == governmentType4.GetValueOrDefault() & governmentType3.HasValue == governmentType4.HasValue && gameState.countries[key3].puppetType < Country.PuppetType.PuppetOtherState)
      return MapBorderType.Semitransparent;
label_9:
    return MapBorderType.Opaque;
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[gameState.regionsStorage[region]];
    return !country1.governmentType.HasValue ? Color.white : gameRules.governmentTypeTypeColors[country1.governmentType.Value].FromTupleToColor();
  }
}
