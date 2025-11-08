using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(2)]
public class DiplomacyButton2 : AbstractDiplomacyButton
{
  public override int Order => 0;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Countries playerCountry = gameState.playerCountry;
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[playerCountry];
    return country != playerCountry && (country1.economyAlliance != country2.economyAlliance || country2.economyAlliance == Country.EconomyAllianceType.None) && country1.puppetType > Country.PuppetType.EqualState;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    int tradeValue = CountryUtils.GetTradeValue(gameState, country);
    bool trade = country1.trade;
    country1.trade = !trade;
    if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
      country1.RelationshipWithPlayer += trade ? -10f : 5f;
    if (!trade)
    {
      gameState.PoliticalPower -= (float) (tradeValue * 3);
      gameState.Reserve -= tradeValue * 3;
    }
    if (trade)
      this.DeactivateButton(gameState, country);
    else if (!this.IsButtonActive(gameState, country))
      this.ActivateButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Countries playerCountry = gameState.playerCountry;
    CountryUtils.GetTradeValue(gameState, country);
    if (country == Countries.USA || country == Countries.China || country == Countries.France)
      return;
    if (country1.isCoupAvailable)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries countries = playerCountry;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        goto label_6;
    }
    int num;
    if (country1.trade && ((double) country1.RelationshipWithPlayer >= 25.0 || !CountryUtils.ShouldRelationsBeDisplayed(gameState, country)))
    {
      num = gameState.countries[playerCountry].economyAlliance != Country.EconomyAllianceType.None && country1.economyAlliance == gameState.countries[playerCountry].economyAlliance || country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && gameState.countries[playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON ? 1 : (country1.economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON ? 0 : (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON ? 1 : 0));
      goto label_7;
    }
label_6:
    num = 1;
label_7:
    if (num == 0)
      return;
    country1.trade = false;
    this.DeactivateButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo = buttonDrawInfo;
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    int buttonType = (int) this.ButtonType;
    string str = $"button2var{(gameState.countries[country].trade ? 1 : 0)}";
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country));
    return buttonDrawInfo;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    if (gameState.countries[country].trade)
      return;
    int tradeValue = CountryUtils.GetTradeValue(gameState, country);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    this.BuildFirstCondition(gameState, country, conditionFormatter2);
    this.BuildSecondCondition(gameState, country, tradeValue, conditionFormatter1);
    this.SetZoneSpecificConditions(gameState, country, gameState.countries[country], conditionFormatter1);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country country1 = gameState.countries[country];
    Countries playerCountry = gameState.playerCountry;
    Country country2 = gameState.countries[playerCountry];
    int tradeValue = CountryUtils.GetTradeValue(gameState, country);
    string str1 = ((int) CountryUtils.GetSumOfTradeValues(gameState)).ToString();
    string str2 = ((int) CountryUtils.GetTradeLimit(gameState)).ToString();
    float tradeIncome = this.CalculateTradeIncome(gameState, tradeValue);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    if (country1.trade)
    {
      if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
        textFormatter1.AddCountryRelations(gameState, -10f, country, change_name: true);
    }
    else if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
      textFormatter1.AddCountryRelations(gameState, 5f, country, change_name: true);
    textFormatter1.AddReserveAction((float) (-tradeValue * 3));
    textFormatter1.AddPoliticalPower((float) (-tradeValue * 3));
    textFormatter2.AddTradeIncome(tradeIncome);
    textFormatter1.AddText(LanguageManager.inst["buttons_names", "button2var2"] + ":", "blue").AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}:</b> {tradeValue}").AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_volume"]}:</b> {str1}").AddText($"<b>{LanguageManager.inst["diplomacy_country_icons", "trade_limit"]}:</b> {str2}").AddText($"<color=#FF0000>{LanguageManager.inst["buttons_desc", "button_deactive"]}</color> {LanguageManager.inst["buttons_desc", "button2var0"]}");
    if (!country1.isCoupAvailable)
      textFormatter3.AddText(LanguageManager.inst["conditions", "Adds62"]);
    else
      textFormatter3.AddText(LanguageManager.inst["conditions", "Adds63"]);
  }

  private float CalculateTradeIncome(GameState gameState, int tradeValue)
  {
    return (float) ((double) tradeValue * ((double) gameState.Export / 100.0) / 1.25 * ((double) StatisticUtils.GetIPI(gameState) / 5.0));
  }

  private void BuildFirstCondition(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter condition)
  {
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      return;
    condition.AddDiplomacyVectorCondition(gameState, country, (float) (100 - gameState.Defcon * 15), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
  }

  private void BuildSecondCondition(
    GameState gameState,
    Countries country,
    int tradeValue,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter condition)
  {
    Country country1 = gameState.countries[country];
    if (CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
      condition.AddRelationsWithCountryCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    else
      condition.AddCheckUnderOurInfl(gameState, country);
    condition.AddPoliticalPowerCondition(gameState, 3 * tradeValue, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, tradeValue * 3, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCountryUnderSanctionsCondition(gameState, country);
    if (gameState.currentWars.Any<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (c => c.Value.secondSideMapCountry == country || c.Value.firstSideMapCountry == country)))
      condition.IsCountryHasWar(gameState, country);
    if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
    {
      if (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
        condition.AddEconomyAllianceCondition(gameState, country, false, Country.EconomyAllianceType.AssociativeCOMECON);
      else
        condition.AddEconomyAllianceCondition(gameState, country, false, gameState.countries[gameState.playerCountry].economyAlliance);
    }
    if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None && (country1.economyAlliance == Country.EconomyAllianceType.EU || country1.economyAlliance == Country.EconomyAllianceType.WAFT) && country1.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance || country1.economyAlliance == Country.EconomyAllianceType.COMECON && (country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON || country1.economyAlliance == Country.EconomyAllianceType.COMECON))
      condition.AddEconomyAllianceCondition(gameState, country, false, gameState.countries[country].economyAlliance);
    if (country != Countries.France)
      return;
    condition.AddModifiesActiveCondition(gameState, 64 /*0x40*/, false);
  }

  private void SetZoneSpecificConditions(
    GameState gameState,
    Countries country,
    Country countryInfo,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter condition)
  {
    Countries? puppetOf1 = gameState.countries[country].puppetOf;
    Countries countries = Countries.France;
    if (puppetOf1.GetValueOrDefault() == countries & puppetOf1.HasValue && country != Countries.France)
    {
      Countries? puppetOf2 = gameState.countries[Countries.France].puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (!(puppetOf2.GetValueOrDefault() == playerCountry & puppetOf2.HasValue) && gameState.countries[Countries.France].economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance)
        condition.AddCountryTradeCondition(gameState, Countries.France, true);
    }
    int potentialForCountry = this.GetProductionPotentialForCountry(country);
    int defaultThreshold = this.GetDefaultThreshold(countryInfo.zoneType);
    condition.AddProductionPotentialCondition(gameState, potentialForCountry > 0 ? potentialForCountry : defaultThreshold, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private int GetDefaultThreshold(Country.ZoneType zoneType)
  {
    int defaultThreshold;
    switch (zoneType)
    {
      case Country.ZoneType.WestEurope:
      case Country.ZoneType.Oceania:
        defaultThreshold = 7;
        break;
      case Country.ZoneType.EastEurope:
      case Country.ZoneType.SovietZone:
      case Country.ZoneType.NorthAmerica:
        defaultThreshold = 6;
        break;
      case Country.ZoneType.SouthEastAsia:
      case Country.ZoneType.Africa:
        defaultThreshold = 4;
        break;
      case Country.ZoneType.MiddleEast:
      case Country.ZoneType.OtherAsia:
      case Country.ZoneType.SouthAmerica:
        defaultThreshold = 5;
        break;
      default:
        defaultThreshold = 5;
        break;
    }
    return defaultThreshold;
  }

  private int GetProductionPotentialForCountry(Countries country)
  {
    int potentialForCountry;
    switch (country)
    {
      case Countries.USA:
      case Countries.Canada:
        potentialForCountry = 7;
        break;
      case Countries.Japan:
      case Countries.SouthKorea:
      case Countries.Taiwan:
        potentialForCountry = 8;
        break;
      case Countries.Papua:
        potentialForCountry = 4;
        break;
      default:
        potentialForCountry = 0;
        break;
    }
    return potentialForCountry;
  }
}
