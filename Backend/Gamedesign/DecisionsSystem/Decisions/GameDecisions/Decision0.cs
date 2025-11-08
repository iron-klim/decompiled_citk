using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(0)]
public class Decision0 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override DecisionClass Class => DecisionClass.Event;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 32 /*0x20*/, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 46, false);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 47, false);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 49, false);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 91, false);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    textFormatter.AddActiveEvent("events32Title");
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.decisionType = DecisionType.PartyDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
