using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(9)]
public class MapMode9 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    Dictionary<int, Dictionary<Countries, DiplomacyButtonState>> diplomacyButtons = gameState.activeDiplomacyButtons;
    Country country1 = gameState.countries[country];
    Dictionary<Countries, DiplomacyButtonState> dictionary1;
    bool flag1 = diplomacyButtons.TryGetValue(9, out dictionary1) && dictionary1.ContainsKey(country);
    Dictionary<Countries, DiplomacyButtonState> dictionary2;
    bool flag2 = diplomacyButtons.TryGetValue(52, out dictionary2) && dictionary2.ContainsKey(country);
    if (gameState.countries[country].nuclearPower)
      return new (string, string)?((string.Empty, string.Format(LanguageManager.inst["map_left_panel_ui", "nuclear_Power"])));
    if (CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) || gameState.playerCountry == country)
    {
      if (gameState.countries[country].isNuclearWeaponActive && gameState.countries[country].hasNuclearWeapon)
        return new (string, string)?((string.Empty, string.Format(LanguageManager.inst["map_left_panel_ui", "nuclear_weapon"])));
      if (!gameState.countries[country].isNuclearWeaponActive && gameState.countries[country].hasNuclearWeapon)
        return new (string, string)?((string.Empty, string.Format(LanguageManager.inst["conditions", "nuclearWeaponNotActive"])));
    }
    Countries? puppetOf;
    if (country1.isCoupAvailable)
    {
      puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
      {
        string str1 = $"<color={(flag2 ? "#006400" : "#EA6144")}>— {LanguageManager.inst["buttons_names", "button52var0"]}</color>";
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary3;
        string str2;
        if (!gameState.acceptedDiplomacyButtons.TryGetValue(13, out dictionary3) || !dictionary3.ContainsKey(country))
          str2 = $"{str1}<color=#006400>\n— {LanguageManager.inst["buttons_names", "button13"]}</color>";
        else
          str2 = $"{str1}<color=#EA6144>\n— {LanguageManager.inst["buttons_names", "button13"]} ({CountryUtils.GetButtonEndDate(gameState, country, 13)})</color>";
        return new (string, string)?((LanguageManager.inst["buttons_desc", "button_millitary_available"], str2));
      }
    }
    if (country1.isCoupAvailable)
    {
      puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      {
        string str3 = $"<color={(flag1 ? "#006400" : "#EA6144")}>— {LanguageManager.inst["buttons_names", "button9var0"]}</color>";
        Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary4;
        string str4;
        if (!gameState.acceptedDiplomacyButtons.TryGetValue(10, out dictionary4) || !dictionary4.ContainsKey(country))
          str4 = $"{str3}<color=#006400>\n— {LanguageManager.inst["buttons_names", "button10"]}</color>";
        else
          str4 = $"{str3}<color=#EA6144>\n— {LanguageManager.inst["buttons_names", "button10"]} ({CountryUtils.GetButtonEndDate(gameState, country, 10)})</color>";
        return new (string, string)?((LanguageManager.inst["buttons_desc", "button_millitary_available"], str4));
      }
    }
    return new (string, string)?();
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
    Dictionary<int, Dictionary<Countries, DiplomacyButtonState>> diplomacyButtons = gameState.activeDiplomacyButtons;
    Country country1 = gameState.countries[country];
    if (gameState.countries[country].nuclearPower && gameState.playerCountry != country)
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.RightPopulism].FromTupleToColor();
    if (CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) || gameState.playerCountry == country)
    {
      if (gameState.countries[country].isNuclearWeaponActive && gameState.countries[country].hasNuclearWeapon)
        return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialismNationalSpecific].FromTupleToColor();
      if (!gameState.countries[country].isNuclearWeaponActive && gameState.countries[country].hasNuclearWeapon)
        return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialistReformism].FromTupleToColor();
      if (CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) || gameState.playerCountry == country)
        return gameRules.governmentTypeTypeColors[Country.GovernmentType.ConservativeSocialism].FromTupleToColor();
    }
    Dictionary<Countries, DiplomacyButtonState> dictionary1;
    if (diplomacyButtons.TryGetValue(9, out dictionary1) && dictionary1.ContainsKey(country))
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.ConservativeSocialism].FromTupleToColor();
    Dictionary<Countries, DiplomacyButtonState> dictionary2;
    if (diplomacyButtons.TryGetValue(52, out dictionary2) && dictionary2.ContainsKey(country))
      return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialDemocracy].FromTupleToColor();
    if (country1.isCoupAvailable)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
        return gameRules.governmentTypeTypeColors[Country.GovernmentType.MarketAuthoritarian].FromTupleToColor();
    }
    if (country1.isCoupAvailable)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
        return gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialismNationalSpecific].FromTupleToColor();
    }
    return Color.white;
  }
}
