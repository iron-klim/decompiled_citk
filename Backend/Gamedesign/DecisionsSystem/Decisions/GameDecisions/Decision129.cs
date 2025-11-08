using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(129)]
public class Decision129 : AbstractDecision
{
  public override DecisionClass Class => DecisionClass.Activated;

  public override int SortingOrder => this.Id;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Military, 5));
  }

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 100f;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num = this.IsActive(gameState) ? 1 : 0;
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{num}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]);
    textFormatter.AddText(LanguageManager.inst["decision_desc", $"decision{this.Id}var2"], "#00e600");
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]);
    textFormatter.AddPoliticalPower(-100f);
    if (!gameState.activeDecisions[this.Id].enabled)
      conditionsFormatter.AddTechCondition(gameState, ScienceTree.Military, 5, true);
    decisionDrawInfo.result = textFormatter.NewFinalizeInColor();
    decisionDrawInfo.decisionType = DecisionType.ArmyDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
