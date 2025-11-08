using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(44)]
public class DiplomacyButton44 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == gameState.regionsStorage[Regions.California];
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 214, true);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.CheckEvent(gameState, 214, false);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    textFormatter.AddActiveEvent("events214Title");
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    buttonDrawInfo.conditionsText = conditionsFormatter.Finalize().Item2;
    buttonDrawInfo.buttonDescription = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.Finalize()}";
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }
}
