using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(112 /*0x70*/)]
public class DiplomacyButton112 : AbstractDiplomacyButton
{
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
    return (country1.zoneType == Country.ZoneType.WestEurope || country1.zoneType == Country.ZoneType.EastEurope) && CountryUtils.IsBotCountryMultyParty(country1) && !countriesSet.Contains(country) && country != gameState.playerCountry;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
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
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState1, id, (Countries) country1, false, true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddAccepteDiplomacyButton(gameState, country, this.Id, true);
    textFormatter1.AddText($"<b>{LanguageManager.inst["buttons_desc", "button112var0"]}:</b> {CountryUtils.GetPartyName(gameState, country, CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[gameState.playerCountry].governmentType.Value)).Item2}");
    textFormatter1.AddText($"<b>{LanguageManager.inst["icon_desc", "icon68"]}:</b> {CountryUtils.GetStringElectionDate(gameState, country)}");
    textFormatter1.AddText($"<b>{LanguageManager.inst["icon_desc", "icon69"]}:</b>");
    textFormatter1.AddCountryRelations(gameState, 5f, country);
    textFormatter3.AddText(LanguageManager.inst["icon_desc", "icon66"] ?? "");
  }
}
