using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(125)]
public class DiplomacyButton125 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return new HashSet<Countries>()
    {
      Countries.Egypt,
      Countries.Qatar,
      Countries.Kuwait,
      Countries.SaudiArabia,
      Countries.UAE,
      Countries.Jordan,
      Countries.Oman
    }.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country.GovernmentType governmentType = gameState.countries[gameState.playerCountry].governmentType.Value;
    gameState.SpecialServices -= 5f;
    gameState.Reserve -= 30;
    gameState.PoliticalPower -= 100f;
    if (gameState.countries[Countries.USA].activeInGame)
      gameState.countries[Countries.USA].RelationshipWithPlayer -= 50f;
    gameState.countries[country].puppetType = Country.PuppetType.PuppetOtherState;
    gameState.countries[country].puppetOf = new Countries?(gameState.playerCountry);
    if (GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType))
    {
      gameState.countries[country].rulingPartyName = Country.PartyName.LeftNationalismParty;
      gameState.countries[country].governmentType = new Country.GovernmentType?(Country.GovernmentType.LeftNationalism);
    }
    else
    {
      gameState.countries[country].rulingPartyName = Country.PartyName.RightPopulismParty;
      gameState.countries[country].governmentType = new Country.GovernmentType?(Country.GovernmentType.RightPopulism);
    }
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
    conditionFormatter1.AddDiplomacyButtonActive(gameState, 123, country, true, true, LanguageManager.inst["buttons_names", "button123var0"]);
    conditionFormatter1.AddDiplomacyVectorCondition(gameState, country, 95f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.HasCountryAuthoritarian(gameState, gameState.playerCountry, true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country.GovernmentType governmentType = gameState.countries[gameState.playerCountry].governmentType.Value;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddReserveAction(-30f);
    textFormatter1.AddChangePuppetType(gameState, country, Countries.USSR, Country.PuppetType.PuppetOtherState);
    textFormatter1.AddPoliticalPower(-100f);
    textFormatter1.AddSpecialServices(-5f);
    if (gameState.countries[Countries.USA].activeInGame)
      textFormatter1.AddCountryRelations(gameState, -50f, Countries.USA, change_name: true);
    if (GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType))
      textFormatter1.AddCountryIdeology(gameState, country, Country.GovernmentType.LeftNationalism);
    else
      textFormatter1.AddCountryIdeology(gameState, country, Country.GovernmentType.RightPopulism);
  }
}
