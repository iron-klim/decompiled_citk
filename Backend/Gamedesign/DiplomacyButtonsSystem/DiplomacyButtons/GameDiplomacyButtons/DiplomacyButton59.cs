using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(59)]
public class DiplomacyButton59 : AbstractDiplomacyButton
{
  private const int POLITPOWER = -5;
  private const int SOCIAL_POLIT = -1;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    if (gameState.countries[country].isCoupAvailable)
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      {
        Country.ZoneType zoneType = gameState.countries[country].zoneType;
        return (zoneType == Country.ZoneType.Africa ? 0 : (zoneType != Country.ZoneType.SouthAmerica ? 1 : 0)) == 0;
      }
    }
    return false;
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
      gameState.PoliticalPower += -5f;
      this.ActivateButton(gameState, country);
    }
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue) || !country1.isCoupAvailable || !country1.trade)
      this.DeactivateButton(gameState, country);
    country1.SocPolStability += -1f;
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
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    if (this.IsButtonActive(gameState, country))
      return;
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.AddCountryTradeCondition(gameState, country, true);
    conditionFormatter1.AddDiplomacyVectorCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddStabilityCondition(gameState, country, 25f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true, true);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, Math.Abs(-5), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    int tradeValue = gameState.countries[country].TradeValue;
    if (!this.IsButtonActive(gameState, country))
    {
      textFormatter1.AddPoliticalPower(-5f);
      textFormatter1.AddText($"{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}: +{Math.Abs(tradeValue * 2)}", "#006400");
    }
    else
      textFormatter1.AddText($"{LanguageManager.inst["diplomacy_country_icons", "trade_weight"]}: -{Math.Abs(tradeValue * 2)}", "#FF0000");
    GameState gameState1 = gameState;
    int country1 = (int) country;
    textFormatter2.AddCountrySocPolStability(gameState1, (Countries) country1, -1f, false);
    textFormatter3.AddText(string.Format(LanguageManager.inst["conditions", "CheckCountryInfluence1"], (object) CountryUtils.GetCountryName(gameState, country)));
  }
}
