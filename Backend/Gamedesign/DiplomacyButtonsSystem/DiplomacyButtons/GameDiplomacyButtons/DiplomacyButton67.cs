using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(67)]
public class DiplomacyButton67 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == gameState.regionsStorage[Regions.PanamaCanal] && country != Countries.Panama && gameState.playerCountry != country;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Countries key = gameState.countries[Countries.USA].activeInGame ? Countries.USA : Countries.California;
    gameState.Combatability -= 30f;
    gameState.SpecialServices -= 30f;
    gameState.PoliticalPower -= 250f;
    gameState.Reserve -= 100;
    gameState.countries[key].RelationshipWithPlayer -= 75f;
    CountryUtils.TransferRegion(gameState, Regions.PanamaCanal, gameState.regionsStorage[Regions.MainRussia]);
    if (!gameState.activeModificators.ContainsKey(44))
      gameState.activeModificators.Add(44, new ModificatorState()
      {
        level = 1,
        progressToNextLevel = 0.0f
      });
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
    Countries country1 = gameState.countries[Countries.USA].activeInGame ? Countries.USA : Countries.California;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddReserveCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCombatabilityCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCountryHasRegionCondition(gameState, country1, Regions.PanamaCanal, true, true);
    conditionFormatter1.AddSovietMilitaryBaseCondition(gameState, Countries.Panama, true);
    conditionFormatter1.AddCheckUnderInfl(gameState, Countries.Panama, Countries.USSR, change_name: true);
    conditionFormatter1.AddCheckUnderInfl(gameState, country1, Countries.USSR, false, true);
    conditionFormatter2.AddAmericanArmyLevelCondition(gameState, 20f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionFormatter2.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Countries country1 = gameState.countries[Countries.USA].activeInGame ? Countries.USA : Countries.California;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddReserveAction(-100f);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.PanamaCanal, gameState.regionsStorage[Regions.MainRussia]);
    textFormatter1.AddCountryRelations(gameState, -75f, country1);
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddCombatability(-30f);
    textFormatter1.AddSpecialServices(-30f);
  }
}
