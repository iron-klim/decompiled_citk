using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(89)]
public class Decision89 : AbstractDecision
{
  public override int SortingOrder => 89;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(71);

  public override void DoDecision(GameState gameState)
  {
    ModificatorState modificatorState = new ModificatorState()
    {
      endingDate = new DateTime?(gameState.date.AddMonths(6)),
      level = 1
    };
    gameState.activeModificators.Add(71, modificatorState);
    gameState.PoliticalPower -= 100f;
    this.ActivateDecision(gameState, this.Class, 12);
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
    conditionsFormatter.CheckDoctrine(gameState, DoctrineType.LabourFreedoms, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    textFormatter.AddActiveModifies(gameState, 71, true, true, 6, true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddIncomeSource(gameState, 5f, true, IncomeSource.LightIndustry, change_color: true).AddIncomeSource(gameState, 5f, true, IncomeSource.HeavyIndustry, change_color: true).AddIncomeSource(gameState, 5f, true, IncomeSource.MilitaryIndustrialComplex, change_color: true).AddLightIndustryEffectiveness(2f, change_color: true).AddHeavyIndustryEffectiveness(2f, change_color: true).AddArmyIndustryEffectiveness(2f, change_color: true).AddRadicalsPower(2f).AddSelfFulfillment(-2f).AddHealthCare(-2f).AddText(LanguageManager.inst["buttons_names", "buttons_infl"]).AddDecisionTimer(gameState, 12, true).AddPoliticalPower(-100f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    return decisionDrawInfo;
  }
}
