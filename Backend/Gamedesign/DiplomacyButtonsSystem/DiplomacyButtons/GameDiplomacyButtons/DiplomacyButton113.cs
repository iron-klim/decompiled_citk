using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(113)]
public class DiplomacyButton113 : AbstractDiplomacyButton
{
  private const Country.PartyName PARTY = Country.PartyName.LiberalConservativeParty;
  private const Country.GovernmentType GOVERNMENT = Country.GovernmentType.LiberalConservative;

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
    return (country1.zoneType == Country.ZoneType.WestEurope || country1.zoneType == Country.ZoneType.EastEurope) && CountryUtils.IsBotCountryMultyParty(country1) && countriesSet.Contains(country) && country != gameState.playerCountry;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    this.AccepteButton(gameState, country);
    gameState.acceptedDiplomacyButtons[this.Id][country].level = 6;
    base.DoButton(gameState, country);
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
    string str = string.Format(LanguageManager.inst["buttons_names", "button113"], (object) CountryUtils.GetPartyName(gameState, country, Country.PartyName.LiberalConservativeParty).Item1);
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText, unusualName: true);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3);
    return buttonDrawInfo;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState, this.Id, country, false, true, string.Format(LanguageManager.inst["buttons_names", "button113"], (object) CountryUtils.GetPartyName(gameState, country, Country.PartyName.LiberalConservativeParty).Item1));
    conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button113var1"], !gameState.acceptedDiplomacyButtons.Any<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>((Func<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>, bool>) (b => b.Key > 111 && b.Key < 123 && b.Value.ContainsKey(country))));
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddText($"{string.Format(LanguageManager.inst["buttons_names", "button113"], (object) CountryUtils.GetPartyName(gameState, country, Country.PartyName.LiberalConservativeParty).Item2)} ({LanguageManager.inst["government_type", $"{(Enum) Country.GovernmentType.LiberalConservative}"]})");
    textFormatter1.AddText($"<b>{LanguageManager.inst["icon_desc", "icon68"]}:</b> {CountryUtils.GetStringElectionDate(gameState, country)}");
    textFormatter1.AddText($"<b>{LanguageManager.inst["icon_desc", "icon69"]}:</b>");
    textFormatter1.AddCountryRelations(gameState, 5f, country);
    textFormatter3.AddText(LanguageManager.inst["icon_desc", "icon66"] ?? "");
  }
}
