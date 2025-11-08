using Backend.OtherUtils;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(13)]
public class MapMode13 : AbstractMapMode
{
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
    if (gameState.countries[country].underOurSanctions)
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.RightPopulism].FromTupleToColor();
    return gameState.activeDiplomacyButtons.ContainsKey(25) && gameState.activeDiplomacyButtons[25].ContainsKey(country) ? gameRules.governmentTypeTypeColors[Country.GovernmentType.ConservativeSocialism].FromTupleToColor() : Color.white;
  }
}
