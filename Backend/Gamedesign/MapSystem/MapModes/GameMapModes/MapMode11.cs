using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(11)]
public class MapMode11 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    (bool, int) tuple = this.HasConditionCompleted(gameState, country);
    if (gameState.activeDiplomacyButtons.ContainsKey(4) && gameState.activeDiplomacyButtons[4].ContainsKey(country) || gameState.activeDiplomacyButtons.ContainsKey(5) && gameState.activeDiplomacyButtons[5].ContainsKey(country))
      return new (string, string)?(((string) null, LanguageManager.inst["diplomacy_country_icons", "dotations"]));
    if (gameState.activeDiplomacyButtons.ContainsKey(8) && gameState.activeDiplomacyButtons[8].ContainsKey(country))
      return new (string, string)?((string.Empty, LanguageManager.inst["diplomacy_country_icons", "gumanitaire"]));
    if (tuple.Item1 && tuple.Item2 > 0 && tuple.Item2 < 3)
      return new (string, string)?((string.Empty, LanguageManager.inst["diplomacy_country_icons", "dotations_avaliable"]));
    return tuple.Item1 && tuple.Item2 == 3 ? new (string, string)?((string.Empty, LanguageManager.inst["diplomacy_country_icons", "gumanitaire_avaliable"])) : new (string, string)?();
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

  private (bool, int) HasConditionCompleted(GameState gameState, Countries country)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    if (gameState.playerCountry != country && republicsOfPlayerKeys.Contains(country) || country != gameState.playerCountry && !republicsOfPlayerKeys.Contains(country) && CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, gameState.countries[country]) && gameState.countries[country].economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON)
      return (gameState.Reserve >= 150 && (double) gameState.PoliticalPower >= 25.0, gameState.playerCountry == country || !republicsOfPlayerKeys.Contains(country) ? 2 : 1);
    if (gameState.countries[country].isCoupAvailable)
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
        return (true, 3);
    }
    return (false, 0);
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    (bool, int) tuple = this.HasConditionCompleted(gameState, country);
    if (gameState.activeDiplomacyButtons.ContainsKey(4) && gameState.activeDiplomacyButtons[4].ContainsKey(country))
      return gameRules.economyAllianceTypeColors[Country.EconomyAllianceType.COMECON].FromTupleToColor();
    if (gameState.activeDiplomacyButtons.ContainsKey(5) && gameState.activeDiplomacyButtons[5].ContainsKey(country))
      return gameRules.economyAllianceTypeColors[Country.EconomyAllianceType.AssociativeCOMECON].FromTupleToColor();
    if (gameState.activeDiplomacyButtons.ContainsKey(8) && gameState.activeDiplomacyButtons[8].ContainsKey(country))
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.DemocraticSocialism].FromTupleToColor();
    if (tuple.Item1)
      return gameRules.countriesColors[Countries.China].FromTupleToColor();
    if (gameState.playerCountry != country && republicsOfPlayerKeys.Contains(country))
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialismNationalSpecific].FromTupleToColor();
    return gameState.playerCountry != country && republicsOfPlayerKeys.Contains(country) || country != gameState.playerCountry && !republicsOfPlayerKeys.Contains(country) && CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, gameState.countries[country]) && gameState.countries[country].economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON ? gameRules.governmentTypeTypeColors[Country.GovernmentType.LeftNationalism].FromTupleToColor() : Color.white;
  }
}
