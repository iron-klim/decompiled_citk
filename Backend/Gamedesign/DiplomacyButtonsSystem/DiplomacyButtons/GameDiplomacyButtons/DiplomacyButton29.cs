using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(29)]
public class DiplomacyButton29 : AbstractDiplomacyButton
{
  public override int Order => 2;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country != gameState.playerCountry && gameState.countries[country].economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[country].puppetType > Country.PuppetType.EqualState || gameState.countries[country].underOurSanctions;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (this.IsButtonActive(gameState, country))
    {
      this.DeactivateButton(gameState, country);
    }
    else
    {
      if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
        country1.RelationshipWithPlayer -= 25f;
      else if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
        country1.ForeignPolicyVector -= 5f;
      this.ActivateButton(gameState, country);
    }
    country1.underOurSanctions = !country1.underOurSanctions;
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue || !country1.activeInGame || !country1.underOurSanctions)
    {
      this.DeactivateButton(gameState, country);
      country1.underOurSanctions = false;
    }
    if (!country1.isCoupAvailable)
      return;
    country1.EconomicStability -= gameState.Export / 100f;
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType, new bool?(this.IsButtonActive(gameState, country))),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Country country1 = gameState.countries[country];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    if (this.IsButtonActive(gameState, country))
      return;
    if (gameState.countries[country].economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
      conditionFormatter1.AddEconomyAllianceCondition(gameState, country, false, Country.EconomyAllianceType.AssociativeCOMECON);
    conditionFormatter1.AddCountryUnderSanctionsCondition(gameState, country, country1.underOurSanctions).AddCountryTradeCondition(gameState, country, false).AddCheckUnderOurInfl(gameState, country, false);
    if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
      conditionFormatter1.AddEconomyAllianceCondition(gameState, country, false, gameState.countries[gameState.playerCountry].economyAlliance);
    if (gameState.playerCountry != Countries.USSR)
      return;
    switch (country)
    {
      case Countries.USA:
        conditionFormatter1.AddMilitaryAllianceCondition(gameState, country, false, Country.MilitaryAllianceType.NATO);
        break;
      case Countries.Iran:
      case Countries.SouthAfrica:
        if (gameState.date.Year >= 1986)
          break;
        conditionFormatter1.AddCheckDateCondition(gameState, 1, 1986, true);
        break;
    }
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country country1 = gameState.countries[country];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    int tradeValue = country1.TradeValue;
    float num = !this.IsButtonActive(gameState, country) ? (float) CountryUtils.GetTradeValue(gameState, country) / 3f : (float) CountryUtils.GetTradeValue(gameState, country);
    textFormatter1.AddCountrySanctions(gameState, country, !country1.underOurSanctions);
    if (country1.isCoupAvailable)
      textFormatter2.AddCountryEconomyStability(gameState, country, (float) (-(double) gameState.Export / 100.0), false);
    if (this.IsButtonActive(gameState, country))
    {
      textFormatter1.AddText($"{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}: +{Math.Abs(num)}", "#006400");
    }
    else
    {
      if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
        textFormatter1.AddCountryRelations(gameState, -25f, country);
      else if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
        textFormatter1.AddDiplomacyVector(gameState, country, -5f);
      textFormatter1.AddText($"{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}: -{Math.Abs(num)}", "#FF0000");
    }
    string first_text = string.Format(LanguageManager.inst["conditions", "CheckCountryInfluence0"], (object) CountryUtils.GetCountryName(gameState, country));
    textFormatter3.AddText(first_text);
  }
}
