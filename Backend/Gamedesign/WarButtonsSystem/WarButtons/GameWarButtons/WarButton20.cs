using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem.WarButtons.GameWarButtons;

[WarButton(WarButtonsTypes.Wizards)]
public class WarButton20 : AbstractWarButton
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

  public override bool IsDisplayed(GameState gameState, Wars war, int sectorNumber)
  {
    ModificatorState modificatorState;
    return gameState.activeModificators.TryGetValue(68, out modificatorState) && (modificatorState.level == 4 || modificatorState.level == 5);
  }

  public override WarButtonDrawInfo GetButtonDrawInfo(
    GameState gameState,
    Wars war,
    int sectorNumber)
  {
    WarButtonDrawInfo buttonDrawInfo = base.GetButtonDrawInfo(gameState, war, sectorNumber);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.currentWars[war].dateEndButtons.ContainsKey(this.Type) && gameState.date < gameState.currentWars[war].dateEndButtons[this.Type])
    {
      buttonDrawInfo.canBeActivated = false;
      conditionsFormatter.AddCheckDateCondition(gameState, gameState.currentWars[war].dateEndButtons[this.Type].Month, gameState.currentWars[war].dateEndButtons[this.Type].Year, true);
    }
    WarInfo currentWar = gameState.currentWars[war];
    if (gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue)
      conditionsFormatter.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    else
      conditionsFormatter.AddCheckThisMinisterCondition(gameState, PoliticPosition.ForeignSecretary);
    if (!buttonDrawInfo.alreadyChecked)
    {
      ModificatorState modificatorState;
      conditionsFormatter.AddCondition($"{LanguageManager.inst["notifications_names", "notification26"]}: {LanguageManager.inst["modif_desc", "modif68var4"]} {LanguageManager.inst["conditions", "OR"]} {LanguageManager.inst["modif_desc", "modif68var5"]}", (!gameState.activeModificators.TryGetValue(68, out modificatorState) ? 0 : (modificatorState.level == 4 ? 1 : (modificatorState.level == 5 ? 1 : 0))) != 0);
      buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Set"];
      if (conditionsFormatter.Finalize().Item1)
        buttonDrawInfo.canBeActivated = true;
    }
    else
    {
      buttonDrawInfo.canBeActivated = true;
      buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Get"];
    }
    GameState gameState1 = gameState;
    int? nullable = currentWar.PlayersSide(gameState);
    int num = 1;
    int country = nullable.GetValueOrDefault() == num & nullable.HasValue ? (int) currentWar.firstSideMapCountry : (int) currentWar.secondSideMapCountry;
    CountryUtils.GetTradeValue(gameState1, (Countries) country);
    textFormatter.AddEveryMonthInfluenceText().AddSpiritualContentment(0.5f).AddIntelligentsiaLoyalty(0.5f).AddUnityLevel(0.5f);
    textFormatter.AddWarMoraleToOurSide(gameState, -1f, war).AddWarMoraleToEnemySide(gameState, 1f, war);
    (bool, string) tuple = conditionsFormatter.Finalize();
    buttonDrawInfo.description = $"{LanguageManager.inst["wars_buttons_desc", $"var{(int) this.Type}"]}\n{(!buttonDrawInfo.alreadyChecked ? tuple.Item2 : (string) null)}{textFormatter.Finalize()}";
    return buttonDrawInfo;
  }

  public override void DoButtonInfluence(GameState gameState, Wars war, int sectorNumber)
  {
    ModificatorState modificatorState;
    if (!gameState.activeModificators.TryGetValue(68, out modificatorState) || modificatorState.level != 4 && modificatorState.level != 5)
      gameState.currentWars[war].activateButtons.Remove(this.Type);
    WarInfo currentWar = gameState.currentWars[war];
    gameState.SpiritualContentment += 0.5f;
    gameState.IntelligentsiaLoyalty += 0.5f;
    gameState.UnityLevel += 0.5f;
    currentWar.AddOurSideSectorsMorale(gameState, -1f);
    currentWar.AddEnemySideSectorsMorale(gameState, 1f);
  }
}
