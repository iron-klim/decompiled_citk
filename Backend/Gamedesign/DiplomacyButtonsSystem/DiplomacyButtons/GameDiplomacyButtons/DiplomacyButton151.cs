using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(151)]
public class DiplomacyButton151 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country != gameState.playerCountry && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    gameState.PoliticalPower -= 50f;
    gameState.SpecialServices -= 5f;
    gameState.Reserve -= 15;
    country1.governmentType = new Country.GovernmentType?(country2.governmentType.Value);
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country1.governmentType.Value);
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
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.HasEnemiesAlliances(gameState, false);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.AddGovernmentTypeCondition(gameState, country, gameState.countries[gameState.playerCountry].governmentType.Value, false);
    conditionFormatter2.AddCountryPuppetCondition(gameState, country, gameState.playerCountry, Country.PuppetType.PuppetOtherState);
    conditionFormatter2.AddCountryPuppetCondition(gameState, country, gameState.playerCountry, Country.PuppetType.Occupied);
    if (CountryUtils.ShouldStabilityBeDisplated(gameState, country))
      conditionFormatter2.AddStabilityCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    else if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
    {
      conditionFormatter2.AddDiplomacyVectorCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
    else
    {
      if (!CountryUtils.ShouldRelationsBeDisplayed(gameState, country))
        return;
      conditionFormatter2.AddRelationsWithCountryCondition(gameState, country, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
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
    textFormatter1.AddSpecialServices(-5f);
    textFormatter1.AddPoliticalPower(-50f);
    textFormatter1.AddReserveAction(-15f);
    textFormatter1.AddCountryIdeology(gameState, country, gameState.countries[gameState.playerCountry].governmentType.Value, true);
  }
}
