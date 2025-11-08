using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(87)]
public class Decision87 : AbstractDecision
{
  public override int SortingOrder => 87;

  public override DecisionClass Class => DecisionClass.Event;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    return gameState.eventsDone.ContainsKey(51);
  }

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 52, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = string.Format(LanguageManager.inst["decision_desc", $"decision{this.Id}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, true);
    conditionsFormatter2.AddMinisterLoyaltyCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter2.HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Moderate, Factions.Reformist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter2.AddPoliticalPowerCondition(gameState, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter2.AddCheckIsFactionLegal(gameState, Factions.NeoTrotskyist, true);
    conditionsFormatter2.AddCheckIsFactionLegal(gameState, Factions.Moderate, true);
    conditionsFormatter2.AddCheckIsFactionLegal(gameState, Factions.Reformist, true);
    textFormatter.AddActiveEvent("events52Title");
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
