using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(78)]
public class DiplomacyButton78 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.Hawaii,
      Countries.PuertoRico
    };
    return gameState.countries[Countries.California].activeInGame && countriesSet.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    country1.puppetOf = new Countries?(gameState.playerCountry);
    country1.puppetType = Country.PuppetType.PuppetOtherState;
    country1.rulingPartyName = country2.rulingPartyName;
    country1.governmentType = country2.governmentType;
    country1.ForeignPolicyVector = 100f;
    country1.RelationshipWithPlayer = 100f;
    gameState.PoliticalPower -= 100f;
    gameState.Reserve -= 100;
    gameState.SpecialServices -= 25f;
    if (gameState.countries[Countries.California].activeInGame)
    {
      Countries? puppetOf = gameState.countries[Countries.California].puppetOf;
      Countries countries = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        gameState.countries[Countries.California].RelationshipWithPlayer -= 35f;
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
    HashSet<Countries> countriesSet = new HashSet<Countries>()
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
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (!PoliticUtils.AreAllPoliticalPositionsFilled(gameState))
    {
      conditionFormatter1.AddCheckAllMinisterCondition(gameState);
    }
    else
    {
      conditionFormatter2.AddKGBLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionFormatter2.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionFormatter2.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.GRU].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionFormatter2.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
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
    textFormatter1.AddPoliticalPower(-100f);
    textFormatter1.AddSpecialServices(-25f);
    textFormatter1.AddReserveAction(-100f);
    if (!gameState.countries[Countries.California].activeInGame)
      return;
    Countries? puppetOf = gameState.countries[Countries.California].puppetOf;
    Countries countries = Countries.USSR;
    if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
      return;
    textFormatter1.AddCountryRelations(gameState, -35f, Countries.California);
  }
}
