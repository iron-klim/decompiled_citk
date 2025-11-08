using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(81)]
public class Decision81 : AbstractDecision
{
  public override int SortingOrder => 0;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override DecisionClass Class => DecisionClass.Event;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 61, true);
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
    conditionsFormatter.AddModifiesActiveCondition(gameState, 48 /*0x30*/, false);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 49, false);
    conditionsFormatter.AddModifiesActiveCondition(gameState, 91, false);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.SocialPatriot, false);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.NeoStalinist, false);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.Conservative, false);
    conditionsFormatter.HasFactionsDominate(gameState, Factions.NationalLiberal, false);
    textFormatter.AddActiveEvent("events61Title");
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PartyDecision;
    return decisionDrawInfo;
  }
}
