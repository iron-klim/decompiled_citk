using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(154)]
public class DiplomacyButton154 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Greece && gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.NATO && country != gameState.playerCountry;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.Reserve -= 500;
    gameState.SpecialServices -= 15f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      keyValuePair.Value.RelationshipWithPlayer -= 25f;
    gameState.countries[country].militaryAlliance = Country.MilitaryAllianceType.OfficialNeutrality;
    gameState.countries[country].puppetOf = new Countries?();
    gameState.countries[country].puppetType = Country.PuppetType.None;
    gameState.countries[country].RelationshipWithPlayer += 15f;
    gameState.countries[country].ForeignPolicyVector += 15f;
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military,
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
    conditionFormatter1.AddReserveCondition(gameState, 500, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter2.AddCountryPartyCondition(gameState, true, country, Country.PartyName.CommunistParty).AddCountryPartyCondition(gameState, true, country, Country.PartyName.SocialistParty).AddCountryPartyCondition(gameState, true, country, Country.PartyName.LeftNationalismParty).AddCountryPartyCondition(gameState, true, country, Country.PartyName.LeftPragmatismParty).AddCountryPartyCondition(gameState, true, country, Country.PartyName.ReactonaryAuthoritarianParty).AddCountryPartyCondition(gameState, true, country, Country.PartyName.MarketAuthoritarianParty);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = textFormatters[0];
    textFormatter.AddCountryMilitaryAlliance(false, gameState, country, Country.MilitaryAllianceType.NATO).AddCountryMilitaryAlliance(true, gameState, country, Country.MilitaryAllianceType.OfficialNeutrality);
    textFormatter.AddReserveAction(-500f);
    textFormatter.AddSpecialServices(-15f);
    textFormatter.AddCountryRelations(gameState, 15f, country);
    textFormatter.AddDiplomacyVector(gameState, 15f, country);
    textFormatter.AddCountryMilitaryAllianceRels(gameState, -25f, Country.MilitaryAllianceType.NATO);
  }
}
