using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(70)]
public class Decision70 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(19);

  public override void DoDecision(GameState gameState)
  {
    gameState.Reserve -= 25;
    ModificatorState modificatorState = new ModificatorState()
    {
      level = 1
    };
    gameState.activeModificators.Add(19, modificatorState);
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddTechCondition(gameState, ScienceTree.Computers, 3, true);
    conditionsFormatter.AddDecisionAcceptedCondition(gameState, 25, true);
    conditionsFormatter.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddActiveModifies(gameState, 19, true, change_color: true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"]);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modif20var4"]);
    textFormatter.AddRadicalsPower(-4f, change_color: true);
    textFormatter.AddLiberalizationLevel(-2f, change_color: true);
    textFormatter.AddOrderLevel(1f, change_color: true);
    textFormatter.AddIntelligentsiaLoyalty(1f, change_color: true);
    textFormatter.AddPoliticalPower(1f, change_color: true);
    textFormatter.AddCorruptionLevel(-1f, change_color: true);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]);
    textFormatter.AddReserveAction(-25f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
