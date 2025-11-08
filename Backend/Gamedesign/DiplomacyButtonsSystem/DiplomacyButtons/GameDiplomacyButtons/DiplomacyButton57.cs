using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(57)]
public class DiplomacyButton57 : AbstractDiplomacyButton
{
  private const int MONTH = 3;
  private const int REPUBLIC = -3;
  private const int FIRST_NEED_PRODUCTS = -3;
  private const int SOCIAL_POLIT = 5;
  private const int ECONOM = 5;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    if (!gameState.countries[country].isCoupAvailable)
      return false;
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    country1.SocPolStability += 5f;
    country1.EconomicStability += 5f;
    gameState.FirstNeedsGoods += -3f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in CountryUtils.GetRepublicsOfPlayer(gameState))
      keyValuePair.Value.RelationshipWithPlayer += -3f;
    this.SetTimeout(gameState, country, gameState.date.AddMonths(3));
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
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
    if (this.GetTimeout(gameState, country).HasValue)
      conditionFormatter1.AddTimeButtonCondition(gameState, this.Id, country);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.AddFirstNeedGoodsCondition(gameState, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    GameState gameState1 = gameState;
    textFormatter1.AddButtonTimer(gameState1, 3).AddCountrySocPolStability(gameState, country, 5f, false).AddCountryEconomyStability(gameState, country, 5f, false).AddFirstNeedsGoods(-3f).AddSubjectRels(gameState, gameState.playerCountry, -3f, change_name: true);
  }
}
