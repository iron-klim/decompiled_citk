using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(84)]
public class Decision84 : AbstractDecision
{
  public override int SortingOrder => 0;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override DecisionClass Class => DecisionClass.Event;

  public override int? AssociatedModificatorId => new int?(5);

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 41, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    textFormatter.AddActiveEvent("events41Title");
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = (string) null;
    decisionDrawInfo.conditionsMet = true;
    decisionDrawInfo.decisionType = DecisionType.DiplomaticDecision;
    return decisionDrawInfo;
  }
}
