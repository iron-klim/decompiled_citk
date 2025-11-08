using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(111)]
public class DiplomacyButton111 : AbstractDiplomacyButton
{
  private const int AGENTS = 15;
  private const int REL = 5;
  private const int RELUNION = 5;
  private const int RESERVE = 25;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.UnitedGermany,
      Countries.FRG,
      Countries.Italy,
      Countries.France,
      Countries.Britain
    };
    return (country1.zoneType == Country.ZoneType.WestEurope || country1.zoneType == Country.ZoneType.EastEurope) && CountryUtils.IsBotCountryMultyParty(country1) && country != gameState.playerCountry;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.SpecialServices -= 15f;
    gameState.Reserve -= 25;
    if (CountryUtils.GetSupportedParty(gameState, country).HasValue)
    {
      Country.PartyName? supportedParty = CountryUtils.GetSupportedParty(gameState, country);
      Country.PartyName rulingPartyName = gameState.countries[country].rulingPartyName;
      if (!(supportedParty.GetValueOrDefault() == rulingPartyName & supportedParty.HasValue))
        gameState.countries[country].RelationshipWithPlayer -= 5f;
    }
    if (gameState.countries[country].economyAlliance != Country.EconomyAllianceType.None)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == gameState.countries[country].economyAlliance && c.Key != country)))
        gameState.countries[country].RelationshipWithPlayer -= 5f;
    }
    this.AccepteButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button113var0"], gameState.acceptedDiplomacyButtons.Any<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>((Func<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>, bool>) (b => b.Key > 111 && b.Key < 123 && b.Value.ContainsKey(country))));
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState, this.Id, country, false, true);
    conditionFormatter1.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button108var0"] ?? "");
    textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button108var1"] + ": +1");
    textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button108var2"] + ": -25%");
    textFormatter1.AddReserveAction(-25f);
    textFormatter1.AddSpecialServices(-15f);
    textFormatter1.AddText($"<b>{LanguageManager.inst["icon_desc", "icon70"]}:</b>");
    textFormatter1.AddCountryRelations(gameState, -5f, country, change_name: true);
    textFormatter1.AddText($"<b>{LanguageManager.inst["icon_desc", "icon68"]}:</b> {CountryUtils.GetStringElectionDate(gameState, country)}");
    if (gameState.countries[country].economyAlliance != Country.EconomyAllianceType.None)
      textFormatter1.AddCountryEconomyAllianceRels(gameState, -5f, gameState.countries[country].economyAlliance);
    textFormatter3.AddText(LanguageManager.inst["icon_desc", "icon66"] ?? "");
  }
}
