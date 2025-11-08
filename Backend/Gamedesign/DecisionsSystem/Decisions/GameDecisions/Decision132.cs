using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(132)]
public class Decision132 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 5;

  public override int? AssociatedModificatorId => new int?(13);

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    return gameState.activeModificators.ContainsKey(13);
  }

  public override void DoDecision(GameState gameState)
  {
    gameState.Reserve -= 50;
    gameState.activeModificators[13].level -= 5;
    this.ActivateDecision(gameState, this.Class, 6);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    textFormatter.AddText(LanguageManager.inst["events", "OnceEffect"]).AddText(LanguageManager.inst["decision_desc", $"decision{this.Id}var0"] + ": -5%", "#00e600").AddDecisionTimer(gameState, 6, true).AddReserveAction(-50f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
