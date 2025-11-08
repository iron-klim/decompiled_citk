using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(103)]
public class Decision103 : AbstractDecision
{
  public override int SortingOrder => 103;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(84);

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 10f;
    ModificatorState modificatorState = new ModificatorState()
    {
      level = 1,
      endingDate = new DateTime?(gameState.date.AddMonths(6))
    };
    gameState.activeModificators.Add(84, modificatorState);
    this.ActivateDecision(gameState, this.Class, 12);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", "decision103"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", "decision103"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 10, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.ChairmanOfTheCouncilOfMinisters, true);
    if (gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].HasValue)
      conditionsFormatter1.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomLeft, 2, true);
    conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true);
    conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 2, true);
    conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, true);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter1.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    textFormatter.AddActiveModifies(gameState, 84, true, true, 6, true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddText($"-{25}% {LanguageManager.inst["conditions", "Adds7"]}", "#FF0000").AddHeavyIndustryEffectiveness(1f, change_color: true).AddAgroEffectiveness(1f, change_color: true).AddLuxuryGoodsLevel(1f, change_color: true).AddCompetitivenessLevel(1f, change_color: true).AddLightIndustryEffectiveness(2f, change_color: true).AddServicesEffectiveness(3f, change_color: true).AddRadicalsPower(-1f, change_color: true).AddText(LanguageManager.inst["events", "OnceEffect"]).AddDecisionTimer(gameState, 12, true).AddPoliticalPower(-10f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    return decisionDrawInfo;
  }
}
