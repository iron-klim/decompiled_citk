using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(116)]
public class Decision116 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override int? AssociatedModificatorId => new int?(95);

  public override DecisionClass Class => DecisionClass.Event;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    return gameState.eventsDone.ContainsKey(93);
  }

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 93, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    textFormatter.AddActiveEvent("events93Title");
    decisionDrawInfo.conditions = (string) null;
    decisionDrawInfo.conditionsMet = true;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
