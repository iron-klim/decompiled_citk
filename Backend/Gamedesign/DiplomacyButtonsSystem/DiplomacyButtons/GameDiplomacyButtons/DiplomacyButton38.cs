using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(38)]
public class DiplomacyButton38 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    EventCompletionState eventCompletionState;
    return country == Countries.Ethiopia && gameState.eventsDone.TryGetValue(207, out eventCompletionState) && eventCompletionState.choice == 2 && gameState.currentWars.ContainsKey(Wars.EthiopianWar);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 207, true);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    textFormatter.AddActiveEvent("events207Title");
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    buttonDrawInfo.conditionsText = (string) null;
    string str1;
    string str2 = str1 = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.Finalize()}";
    buttonDrawInfo.buttonDescription = str1;
    buttonDrawInfo.buttonDescription = str2;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }
}
