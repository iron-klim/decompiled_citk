using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons.GameDiplomacyIcons;

[DiplomacyIcon(3)]
public class DiplomacyIconUnderInfluenceSpecial : AbstractDiplomacyIcon
{
  private static readonly Countries[] availableCountries = new Countries[5]
  {
    Countries.Britain,
    Countries.France,
    Countries.China,
    Countries.USA,
    Countries.USSR
  };

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country countryInfo = gameState.countries[country];
    if (countryInfo.puppetType != Country.PuppetType.UnderInfluence || !((IEnumerable<Countries>) DiplomacyIconUnderInfluenceSpecial.availableCountries).Any<Countries>((Func<Countries, bool>) (c =>
    {
      int num = (int) c;
      Countries? puppetOf = countryInfo.puppetOf;
      int valueOrDefault = (int) puppetOf.GetValueOrDefault();
      return num == valueOrDefault & puppetOf.HasValue;
    })))
      return false;
    int num1 = (int) country;
    Countries? puppetOf1 = countryInfo.puppetOf;
    int valueOrDefault1 = (int) puppetOf1.GetValueOrDefault();
    return !(num1 == valueOrDefault1 & puppetOf1.HasValue);
  }

  public override DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Countries? puppetOf1 = country1.puppetOf;
    if (puppetOf1.HasValue)
    {
      switch (puppetOf1.GetValueOrDefault())
      {
        case Countries.USSR:
          if (gameState.playerCountry == Countries.USSR)
          {
            textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue");
            if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
              textFormatter.AddCountryRelations(gameState, 0.2f, country);
            if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
            {
              textFormatter.AddCountryLiberalization(gameState, -0.2f, country);
              break;
            }
            textFormatter.AddDiplomacyVector(gameState, country, 0.2f);
            break;
          }
          break;
        case Countries.USA:
          if (gameState.countries[Countries.USA].activeInGame)
          {
            textFormatter.AddText(LanguageManager.inst["icon_desc", "icon_infl"], "blue").AddAmericanArmyLevel(gameState, 0.05f).AddAmericanEconomyLevel(gameState, 0.05f).AddAmericanPopularHappiness(gameState, 0.05f);
            break;
          }
          break;
        case Countries.France:
          textFormatter.AddText(LanguageManager.inst["icon_desc", "icon63"], "blue");
          textFormatter.AddText(LanguageManager.inst["icon_desc", "icon64"], "#FF0000");
          textFormatter.AddText(LanguageManager.inst["icon_desc", "icon65"], "#FF0000");
          if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO && gameState.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.NATO)
          {
            textFormatter.AddCountryMilitaryAllianceRels(gameState, -1f, Country.MilitaryAllianceType.NATO);
            break;
          }
          break;
      }
    }
    DiplomacyIconDrawInfo iconDrawInfo = new DiplomacyIconDrawInfo();
    string format = LanguageManager.inst["puppet_type_name", country1.puppetType.ToString()];
    GameState gameState1 = gameState;
    int country2 = (int) country1.puppetOf.Value;
    Countries? puppetOf2 = gameState.countries[country].puppetOf;
    Countries countries1 = Countries.USA;
    int num;
    if (!(puppetOf2.GetValueOrDefault() == countries1 & puppetOf2.HasValue))
    {
      puppetOf2 = gameState.countries[country].puppetOf;
      Countries countries2 = Countries.USSR;
      if (!(puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue))
      {
        num = 0;
        goto label_16;
      }
    }
    num = 1;
label_16:
    string countryName = CountryUtils.GetCountryName(gameState1, (Countries) country2, num != 0);
    iconDrawInfo.header = string.Format(format, (object) countryName);
    iconDrawInfo.description = !string.IsNullOrEmpty(textFormatter.NewFinalizeInColor()) ? textFormatter.NewFinalizeInColor() : (string) null;
    iconDrawInfo.iconId = Array.IndexOf<Countries>(DiplomacyIconUnderInfluenceSpecial.availableCountries, country1.puppetOf.Value) + 13;
    return iconDrawInfo;
  }

  public override void Tick(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Countries? puppetOf1 = country1.puppetOf;
    if (!puppetOf1.HasValue)
      return;
    switch (puppetOf1.GetValueOrDefault())
    {
      case Countries.USSR:
        if (gameState.playerCountry != Countries.USSR)
          break;
        if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
          gameState.countries[country].RelationshipWithPlayer += 0.2f;
        if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
        {
          gameState.countries[country].LiberalizationVector -= 0.2f;
          break;
        }
        gameState.countries[country].ForeignPolicyVector += 0.2f;
        break;
      case Countries.USA:
        gameState.AmericanArmyLevel += 0.05f;
        gameState.AmericanEconomyLevel += 0.05f;
        gameState.AmericanPopularHappiness += 0.05f;
        gameState.countries[country].ForeignPolicyVector -= 0.2f;
        break;
      case Countries.France:
        if (gameState.countries[Countries.France].trade)
          break;
        if (country1.activeInGame && country != Countries.France && !country1.trade)
        {
          Countries? puppetOf2 = country1.puppetOf;
          Countries countries = Countries.France;
          if (puppetOf2.GetValueOrDefault() == countries & puppetOf2.HasValue)
          {
            country1.trade = false;
            Dictionary<Countries, DiplomacyButtonState> dictionary;
            if (gameState.activeDiplomacyButtons.TryGetValue(2, out dictionary) && dictionary.ContainsKey(country))
              gameState.activeDiplomacyButtons[2].Remove(country);
            if ((double) country1.ForeignPolicyVector > 50.0)
              --country1.ForeignPolicyVector;
          }
        }
        if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO || gameState.countries[Countries.France].militaryAlliance != Country.MilitaryAllianceType.NATO)
          break;
        --country1.RelationshipWithPlayer;
        break;
    }
  }
}
