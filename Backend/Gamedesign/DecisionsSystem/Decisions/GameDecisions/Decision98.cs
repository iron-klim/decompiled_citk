using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(98)]
public class Decision98 : AbstractDecision
{
  public override int SortingOrder => 98;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(80 /*0x50*/);

  public override void DoDecision(GameState gameState)
  {
    ModificatorState modificatorState = new ModificatorState()
    {
      level = 1,
      endingDate = new DateTime?(gameState.date.AddMonths(6))
    };
    gameState.activeModificators.Add(80 /*0x50*/, modificatorState);
    gameState.PoliticalPower -= 100f;
    this.ActivateDecision(gameState, this.Class, 24);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.Top, 0, false);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, false);
    textFormatter.AddActiveModifies(gameState, 80 /*0x50*/, true, true, 6, true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddSubjectRels(gameState, Countries.USSR, 1f, change_color: true, change_name: true).AddPoliticalPower(-15f).AddIncomeSource(gameState, -25f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -25f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -25f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, -25f, true, IncomeSource.Services).AddText(LanguageManager.inst["events", "OnceEffect"]).AddDecisionTimer(gameState, 24, true).AddPoliticalPower(-100f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
