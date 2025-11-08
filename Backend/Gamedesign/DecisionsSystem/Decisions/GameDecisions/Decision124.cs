using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(124)]
public class Decision124 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Event;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    return gameState.activeDecisions.ContainsKey(124) || gameState.date.Year == 1985 && gameState.date.Month >= 5 || gameState.date.Year > 1985;
  }

  public override int? AssociatedModificatorId => new int?(0);

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 5, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    if (gameState.eventsDone.ContainsKey(5))
      conditionsFormatter.AddEventTimeCondition(gameState, 5);
    else
      conditionsFormatter.AddCheckDateCondition(gameState, 1, 1986, true);
    textFormatter.AddActiveEvent("events131Title");
    decisionDrawInfo.result = textFormatter.FinalizeInColor();
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
