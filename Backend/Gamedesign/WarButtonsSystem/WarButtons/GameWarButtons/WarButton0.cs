using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem.WarButtons.GameWarButtons;

[WarButton(WarButtonsTypes.SendSpecialsts)]
public class WarButton0 : AbstractWarButton
{
  public override AbstractWarButton.WarButtonType ButtonDisplayType
  {
    get => AbstractWarButton.WarButtonType.CheckButton;
  }

  public override AbstractWarButton.WarButtonPosition ButtonPositionType
  {
    get => AbstractWarButton.WarButtonPosition.AllySide;
  }

  public override AbstractWarButton.WarButtonScope ButtonScope
  {
    get => AbstractWarButton.WarButtonScope.War;
  }

  public override WarButtonDrawInfo GetButtonDrawInfo(
    GameState gameState,
    Wars war,
    int sectorNumber)
  {
    WarButtonDrawInfo buttonDrawInfo = base.GetButtonDrawInfo(gameState, war, sectorNumber);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.currentWars[war].dateEndButtons.ContainsKey(this.Type) && gameState.date < gameState.currentWars[war].dateEndButtons[this.Type])
    {
      buttonDrawInfo.canBeActivated = false;
      conditionsFormatter.AddCheckDateCondition(gameState, gameState.currentWars[war].dateEndButtons[this.Type].Month, gameState.currentWars[war].dateEndButtons[this.Type].Year, true);
    }
    conditionsFormatter.AddGeneralsLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    (bool, string) tuple = conditionsFormatter.Finalize();
    if (!buttonDrawInfo.alreadyChecked)
    {
      buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Set"];
      if (tuple.Item1)
        buttonDrawInfo.canBeActivated = true;
    }
    else
    {
      buttonDrawInfo.canBeActivated = true;
      buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Get"];
    }
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatter1.AddEveryMonthInfluenceText().AddArmyLoyalty(-0.1f).AddCombatability((float) (-0.05000000074505806 - (gameState.activeDecisions[129].enabled ? 1.0 : 0.0)));
    GameState gameState1 = gameState;
    int? nullable1 = gameState.currentWars[war].PlayersSide(gameState);
    int num1 = 1;
    int country1 = nullable1.GetValueOrDefault() == num1 & nullable1.HasValue ? (int) gameState.currentWars[war].firstSideMapCountry : (int) gameState.currentWars[war].secondSideMapCountry;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatter2.AddDiplomacyVector(gameState1, 0.1f, (Countries) country1);
    GameState gameState2 = gameState;
    int? nullable2 = gameState.currentWars[war].PlayersSide(gameState);
    int num2 = 1;
    int country2 = nullable2.GetValueOrDefault() == num2 & nullable2.HasValue ? (int) gameState.currentWars[war].firstSideMapCountry : (int) gameState.currentWars[war].secondSideMapCountry;
    textFormatter3.AddCountryRelations(gameState2, 0.25f, (Countries) country2).AddWarMoraleToOurSide(gameState, (float) ((double) gameState.Combatability / 100.0 * 0.15000000596046448 * (gameState.activeDecisions[129].enabled ? 1.25 : 1.0)), war);
    textFormatter1.AddText($"({LanguageManager.inst["wars_window", "dependsOnCombatability"]})");
    buttonDrawInfo.description = $"{LanguageManager.inst["wars_buttons_desc", $"var{(int) this.Type}"]}\n{(!buttonDrawInfo.alreadyChecked ? tuple.Item2 : (string) null)}{textFormatter1.Finalize()}";
    return buttonDrawInfo;
  }

  public override void DoButtonInfluence(GameState gameState, Wars war, int sectorNumber)
  {
    gameState.ArmyLoyalty -= 0.1f;
    gameState.Combatability -= 0.1f;
    WarInfo currentWar = gameState.currentWars[war];
    int? nullable = gameState.currentWars[war].PlayersSide(gameState);
    int num1 = 1;
    Countries key = nullable.GetValueOrDefault() == num1 & nullable.HasValue ? gameState.currentWars[war].firstSideMapCountry : gameState.currentWars[war].secondSideMapCountry;
    gameState.countries[key].ForeignPolicyVector += 0.1f;
    gameState.countries[key].RelationshipWithPlayer += 0.25f;
    GameState gameState1 = gameState;
    double num2 = (double) gameState.Combatability / 100.0 * 0.15000000596046448 * (gameState.activeDecisions[129].enabled ? 1.25 : 1.0);
    currentWar.AddOurSideSectorsMorale(gameState1, (float) num2);
  }
}
