using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(2)]
public class MapMode2 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    return gameState.countries[country].puppetOf.HasValue && gameState.countries[country].puppetType != Country.PuppetType.None ? new (string, string)?((string.Empty, string.Format(LanguageManager.inst["puppet_type_name", $"{gameState.countries[country].puppetType}"], (object) CountryUtils.GetCountryName(gameState, gameState.countries[country].puppetOf.Value, true)))) : new (string, string)?();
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
    Countries key = country;
    Countries? puppetOf1 = country1.puppetOf;
    if (gameState.countries[country].puppetType == Country.PuppetType.Autonomy)
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialismNationalSpecific].FromTupleToColor();
    if (gameState.countries[country].puppetType == Country.PuppetType.EqualState)
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialistReformism].FromTupleToColor();
    bool flag1 = puppetOf1.HasValue && gameState.countries[puppetOf1.Value].puppetOf.HasValue;
    Countries? puppetOf2;
    if (flag1)
    {
      puppetOf2 = gameState.countries[puppetOf1.Value].puppetOf;
      bool flag2;
      if (puppetOf2.HasValue)
      {
        switch (puppetOf2.GetValueOrDefault())
        {
          case Countries.USSR:
          case Countries.USA:
          case Countries.China:
          case Countries.France:
            flag2 = true;
            goto label_9;
        }
      }
      flag2 = false;
label_9:
      flag1 = flag2;
    }
    if (flag1)
      return gameRules.countriesColors[gameState.countries[puppetOf1.Value].puppetOf.Value].FromTupleToColor();
    if (country1.puppetType != Country.PuppetType.None && puppetOf1.HasValue)
    {
      switch (puppetOf1.Value)
      {
        case Countries.USSR:
        case Countries.USA:
        case Countries.China:
        case Countries.France:
          switch (gameState.countries[key].puppetType)
          {
            case Country.PuppetType.InnerState:
            case Country.PuppetType.UnderInfluence:
              return gameRules.countriesColors[puppetOf1.Value].FromTupleToColor();
            case Country.PuppetType.PuppetOtherState:
              if (puppetOf1.Value == Countries.USSR)
                return gameRules.governmentTypeTypeColors[Country.GovernmentType.ConstructingCommunism].FromTupleToColor();
              return puppetOf1.Value == Countries.USA ? gameRules.governmentTypeTypeColors[Country.GovernmentType.LiberalProgressive].FromTupleToColor() : gameRules.countriesColors[gameState.countries[puppetOf1.Value].puppetOf.Value].FromTupleToColor();
            case Country.PuppetType.Occupied:
              if (puppetOf1.Value == Countries.USSR)
                return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialistReformism].FromTupleToColor();
              return puppetOf1.Value == Countries.USSR ? gameRules.governmentTypeTypeColors[Country.GovernmentType.LiberalConservative].FromTupleToColor() : gameRules.countriesColors[puppetOf1.Value].FromTupleToColor();
            default:
              return Color.white;
          }
        default:
          return Color.white;
      }
    }
    else
    {
      puppetOf2 = country1.puppetOf;
      Countries countries = key;
      return (puppetOf2.GetValueOrDefault() == countries & puppetOf2.HasValue || country1.puppetType == Country.PuppetType.None) && (key == Countries.USSR || key == Countries.USA || key == Countries.China || key == Countries.France) ? gameRules.countriesColors[key].FromTupleToColor() : Color.white;
    }
  }
}
