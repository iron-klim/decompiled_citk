using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(75)]
public class DiplomacyButton75 : AbstractDiplomacyButton
{
  private const int MONEY = 250;
  private const int POLITPOWER = 250;
  private const int RELATIONS = 100;
  private const int SPECIALSERVICES = 25;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.NewEngland;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    country1.ForeignPolicyVector = Math.Max(country1.ForeignPolicyVector, 100f);
    country1.RelationshipWithPlayer = Math.Max(country1.RelationshipWithPlayer, 100f);
    gameState.Reserve -= 250;
    gameState.PoliticalPower -= 250f;
    gameState.SpecialServices -= 25f;
    country1.puppetOf = new Countries?(gameState.playerCountry);
    country1.puppetType = Country.PuppetType.PuppetOtherState;
    if (gameState.activeDiplomacyButtons.ContainsKey(74))
      gameState.activeDiplomacyButtons.Remove(74);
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
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, Backend.Gamedesign.DiplomacyButtonType.OneTimeButton),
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
    conditionFormatter1.AddDiplomacyButtonActive(gameState, 74, country, true, button_name: LanguageManager.inst["buttons_names", "button74var0"]);
    conditionFormatter1.AddReserveCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    conditionFormatter1.AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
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
    textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.PuppetOtherState, change_name2: true);
    if ((double) country1.RelationshipWithPlayer >= 100.0)
      textFormatter1.AddCountryRelations(gameState, 100f, country, equal: true);
    if ((double) country1.ForeignPolicyVector >= 100.0)
      textFormatter1.AddDiplomacyVector(gameState, 100f, country, equal: true);
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddActivateDiplomacyButton(gameState, country, 74, false, Backend.Gamedesign.DiplomacyButtonType.CheckButton);
    textFormatter1.AddReserveAction(-250f);
    textFormatter1.AddSpecialServices(-25f);
  }
}
