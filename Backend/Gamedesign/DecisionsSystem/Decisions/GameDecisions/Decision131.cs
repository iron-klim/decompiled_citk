using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(131)]
public class Decision131 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Event;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 209, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 500, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCheckAllMinisterCondition(gameState).NoEventsCondition(gameState).AddCondition(LanguageManager.inst["decision_desc", $"decision{this.Id}var3"], gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Key != gameState.gameCharacter && PoliticUtils.GetAgeDiffPoliticians(gameState, gameState.characters[gameState.gameCharacter], gameState.characters[c.Key]))));
    if (gameState.gameCharacter == Characters.Chernenko)
      conditionsFormatter1.AddCheckDateCondition(gameState, 1, 1986, true);
    else
      conditionsFormatter1.AddCondition(string.Format(LanguageManager.inst["decision_desc", $"decision{this.Id}var2"], (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter)), gameState.presidencyYears >= 5);
    conditionsFormatter2.AddCondition(string.Format(LanguageManager.inst["decision_desc", $"decision{this.Id}var0"], (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter)), gameState.presidencyYears >= 8);
    conditionsFormatter2.AddCondition(string.Format(LanguageManager.inst["decision_desc", $"decision{this.Id}var1"], (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter)), gameState.characters[gameState.gameCharacter].Age(gameState.date) >= 70);
    textFormatter.AddActiveEvent("events209Title");
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    return decisionDrawInfo;
  }
}
