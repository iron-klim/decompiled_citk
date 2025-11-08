using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(102)]
public class Decision102 : AbstractDecision
{
  public override int SortingOrder => 102;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 10f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
    {
      Countries? puppetOf = str.Value.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && str.Value.puppetType < Country.PuppetType.PuppetOtherState;
    })))
      keyValuePair.Value.RelationshipWithPlayer += 5f;
    gameState.RadicalsPower -= 5f;
    gameState.LiberalizationLevel += 3f;
    this.ActivateDecision(gameState, this.Class, 24);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", "decision102"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", "decision102"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 10, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true);
    conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true);
    conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, true);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter1.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    textFormatter.AddText(LanguageManager.inst["events", "OnceEffect"]).AddDecisionTimer(gameState, 24, true).AddSubjectRels(gameState, Countries.USSR, 5f, change_color: true, change_name: true).AddRadicalsPower(-5f, change_color: true).AddLiberalizationLevel(3f).AddPoliticalPower(-10f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    return decisionDrawInfo;
  }
}
