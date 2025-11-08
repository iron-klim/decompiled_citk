using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(66)]
public class DiplomacyButton66 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.China;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.Reserve -= 150;
    gameState.PoliticalPower -= 250f;
    this.AccepteButton(gameState, country);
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
    conditionFormatter1.AddReserveCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddProductionPotentialCondition(gameState, 7, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    conditionFormatter1.AddDiplomacyButtonActive(gameState, 60, Countries.China, true);
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState, 66, Countries.China, false);
    if (gameState.currentWars.ContainsKey(Wars.ChineseWar))
      conditionFormatter1.CheckWarActive(gameState, Wars.ChineseWar, false);
    conditionFormatter1.AddCheckDateCondition(gameState, 1, 1993, true);
    conditionFormatter2.AddCountryTradeCondition(gameState, Countries.China, true);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, Countries.China, true, Country.EconomyAllianceType.COMECON);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, Countries.China, true, Country.EconomyAllianceType.AssociativeCOMECON);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddIncomeSource(gameState, 20f, src: IncomeSource.Oil);
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddReserveAction(-150f);
  }
}
