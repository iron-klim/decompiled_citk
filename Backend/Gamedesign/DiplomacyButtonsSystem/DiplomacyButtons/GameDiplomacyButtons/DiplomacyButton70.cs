using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(70)]
public class DiplomacyButton70 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return new HashSet<Countries>()
    {
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative
    }.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    country1.puppetOf = new Countries?(gameState.playerCountry);
    country1.puppetType = Country.PuppetType.PuppetOtherState;
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country2.governmentType.Value);
    country1.governmentType = country2.governmentType;
    country1.ForeignPolicyVector = 100f;
    country1.RelationshipWithPlayer = 100f;
    gameState.PoliticalPower -= 300f;
    gameState.Reserve -= 250;
    gameState.SpecialServices -= 25f;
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
    HashSet<Countries> source = new HashSet<Countries>()
    {
      Countries.California,
      Countries.CSA,
      Countries.Chicago,
      Countries.NorthWestImperative,
      Countries.NewEngland,
      Countries.Texas
    };
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 300, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (!PoliticUtils.AreAllPoliticalPositionsFilled(gameState))
    {
      conditionFormatter1.AddCheckAllMinisterCondition(gameState);
    }
    else
    {
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = conditionFormatter1;
      GameState gameState1 = gameState;
      Characters? politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      int character1 = (int) politicPosition.Value;
      conditionsFormatter1.AddCharacterLoyalCondition(gameState1, (Characters) character1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = conditionFormatter1;
      GameState gameState2 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.GRU];
      int character2 = (int) politicPosition.Value;
      conditionsFormatter2.AddCharacterLoyalCondition(gameState2, (Characters) character2, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionFormatter1.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
    conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button69var0"], gameState.countries.Values.Where<Country>((Func<Country, bool>) (c => c.activeInGame && c.zoneType == Country.ZoneType.WestEurope)).All<Country>((Func<Country, bool>) (c =>
    {
      Countries? puppetOf = c.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
    })));
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    if (country != Countries.California)
      return;
    conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button69var1"], source.All<Countries>((Func<Countries, bool>) (c => gameState.countries[c].activeInGame)));
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryRelations(gameState, 100f, country, equal: true);
    textFormatter1.AddDiplomacyVector(gameState, country, 100f, equal: true);
    textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.PuppetOtherState, change_name2: true);
    textFormatter1.AddCountryIdeology(gameState, country, gameState.countries[Countries.USSR].governmentType.Value);
    textFormatter1.AddPoliticalPower(-300f);
    textFormatter1.AddSpecialServices(-25f);
    textFormatter1.AddReserveAction(-250f);
  }
}
