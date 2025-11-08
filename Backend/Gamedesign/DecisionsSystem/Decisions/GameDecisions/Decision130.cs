using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(130)]
public class Decision130 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Military, 0));
  }

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 150f;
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
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter.AddTechCondition(gameState, ScienceTree.Military, 0, true);
    textFormatter.AddText(LanguageManager.inst["decision_desc", $"decision{this.Id}var0"], "#00e600");
    textFormatter.AddPoliticalPower(-150f);
    decisionDrawInfo.result = $"{LanguageManager.inst["decision_desc", "decisionOnce"]}\n{textFormatter.FinalizeInColor()}";
    decisionDrawInfo.decisionType = DecisionType.ArmyDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
