using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(82)]
public class Decision82 : AbstractDecision
{
  public override int SortingOrder => 0;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override DecisionClass Class => DecisionClass.Event;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 62, true);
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
    conditionsFormatter.AddModifiesActiveCondition(gameState, 48 /*0x30*/, false);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 91, false);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.NeoTrotskyist, false);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.Conservative, false);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.Moderate, false);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.Reformist, false);
    textFormatter.AddActiveEvent("events62Title");
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PartyDecision;
    return decisionDrawInfo;
  }
}
