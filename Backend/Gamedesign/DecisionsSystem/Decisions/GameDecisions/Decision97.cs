using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(97)]
public class Decision97 : AbstractDecision
{
  public override int SortingOrder => 97;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(79);

  public override void DoDecision(GameState gameState)
  {
    ModificatorState modificatorState = new ModificatorState()
    {
      level = 1,
      endingDate = new DateTime?(gameState.date.AddMonths(6))
    };
    gameState.activeModificators.Add(79, modificatorState);
    gameState.IntelligentsiaLoyalty -= 5f;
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
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopRight, 0, false);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
    conditionsFormatter.CheckDoctrine(gameState, DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, true);
    conditionsFormatter.CheckDoctrine(gameState, DoctrineType.SeparationOfGovernmentBranches, AbstractDoctrine.DoctrineBranchType.Top, 0, true);
    textFormatter.AddActiveModifies(gameState, 79, true, true, 6, true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddPoliticalPower(15f, change_color: true).AddLiberalizationLevel(1f).AddRadicalsPower(1f).AddText(LanguageManager.inst["events", "OnceEffect"]).AddDecisionTimer(gameState, 24, true).AddIntelligentsiaLoyalty(-5f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
