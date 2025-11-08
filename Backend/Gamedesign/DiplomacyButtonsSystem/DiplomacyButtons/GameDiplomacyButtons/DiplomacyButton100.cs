using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(100)]
public class DiplomacyButton100 : AbstractDiplomacyButton
{
  public const float rel = -1f;
  public const float marketCaptured = 0.5f;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU && gameState.playerCountry != country;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    this.ToggleButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
    base.DoButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    IEnumerable<KeyValuePair<Countries, Country>> source = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU && c.Value.activeInGame && c.Key != gameState.playerCountry));
    HashSet<Countries> countries = new HashSet<Countries>()
    {
      Countries.France,
      Countries.Britain,
      gameState.regionsStorage[Regions.MainFRG]
    };
    bool flag = true;
    if (countries.Contains(country) && (double) gameState.countries[country].RelationshipWithPlayer < 70.0)
      flag = false;
    else if (!countries.Contains(country) && source.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => (double) c.Value.RelationshipWithPlayer < 70.0)))
      flag = false;
    Dictionary<Countries, DiplomacyButtonState> dictionary;
    if ((double) gameState.Export < 60.0 || !gameState.activeDiplomacyButtons.TryGetValue(95, out dictionary) || !dictionary.ContainsKey(CountryUtils.GetEuropeenCountryZone(gameState, country)) || (double) gameState.CompetitivenessLevel < 70.0 || !flag)
      this.DeactivateButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
    if (CountryUtils.GetEuropeenCountryZone(gameState, country) == Countries.Luxemburg)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU && !countries.Contains(country) && country != gameState.playerCountry)))
        keyValuePair.Value.RelationshipWithPlayer += -1f;
    }
    else
      gameState.countries[country].RelationshipWithPlayer += -1f;
    gameState.marketCaptured[CountryUtils.GetZoneType(gameState, country)] += 0.5f;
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
    string str = $"button{this.Id}var{(!this.IsButtonActive(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country)) ? 0 : 1)}";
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
    if (this.IsButtonActive(gameState, country))
      return;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddDiplomacyButtonActive(gameState, 95, CountryUtils.GetEuropeenCountryZone(gameState, country), true, button_name: LanguageManager.inst["buttons_names", $"button95{CountryUtils.GetZoneType(gameState, country)}0"]);
    conditionFormatter1.AddCompetitivenessLevelCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddExportCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    conditionFormatter1.AddDecisionAcceptedCondition(gameState, 49, true);
    if (CountryUtils.GetEuropeenCountryZone(gameState, country) == Countries.Luxemburg)
      conditionFormatter1.AddAllEconomyAllianceMembersRelationsCondition(gameState, 70, Country.EconomyAllianceType.EU);
    else
      conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    HashSet<Countries> countries = new HashSet<Countries>()
    {
      Countries.France,
      Countries.Britain,
      gameState.regionsStorage[Regions.MainFRG]
    };
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    if (CountryUtils.GetEuropeenCountryZone(gameState, country) == Countries.Luxemburg)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU && !countries.Contains(country) && country != gameState.playerCountry)))
        textFormatter2.AddCountryRelations(gameState, -1f, keyValuePair.Key);
    }
    else
      textFormatter2.AddCountryRelations(gameState, -1f, country);
    textFormatter2.AddCapturedMarketZoneInfluence(gameState, 0.5f, CountryUtils.GetZoneType(gameState, country));
    textFormatter3.AddButtonDisableStandartText();
  }
}
