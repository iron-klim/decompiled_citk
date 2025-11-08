using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(30)]
public class DiplomacyButton30 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Japan && gameState.eventsDone.ContainsKey(128 /*0x80*/);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 128 /*0x80*/, true);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.countries[Countries.Russia].puppetType == Country.PuppetType.EqualState)
      conditionsFormatter.AddCountryPuppetCondition(gameState, Countries.Russia, Countries.USSR, Country.PuppetType.InnerState);
    EventCompletionState eventCompletionState;
    conditionsFormatter.AddNewCondition(gameState, LanguageManager.inst["buttons_desc", $"button{this.Id}"], gameState.eventsDone.TryGetValue(128 /*0x80*/, out eventCompletionState) && eventCompletionState.choice == 1);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    textFormatter.AddActiveEvent("events128Title");
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    buttonDrawInfo.conditionsText = conditionsFormatter.Finalize().Item2;
    string str1;
    string str2 = str1 = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.Finalize()}";
    buttonDrawInfo.buttonDescription = str1;
    buttonDrawInfo.buttonDescription = str2;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }
}
