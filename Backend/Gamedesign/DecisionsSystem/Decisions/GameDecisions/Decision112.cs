using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(112 /*0x70*/)]
public class Decision112 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Event;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 300f;
    if (gameState.doctrines[DoctrineType.LegislationLaw].number == 2 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 2 || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].number == 1)
      EventManager.inst.ProccessEventImmediately(gameState, 227, true);
    else
      EventManager.inst.ProccessEventImmediately(gameState, 226, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    string str = gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? "MA" : "GD";
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 300, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticLoyaltyCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCheckAllMinisterCondition(gameState).HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).ISCPSUHasPower(gameState).AddOnePartySystemCondition(gameState, false);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]).AddText(LanguageManager.inst["decision_desc", $"decision{this.Id}var0"]);
    if (gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
      textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var1"]} «{LanguageManager.inst["SupremeSoviet_names", str + "0"]}»").AddThreeFactionLoyalNum(gameState, 15f, Factions.SocialPatriot, Factions.LiberalDemocracy, Factions.NationalLiberal, change_color: true).AddFourFactionLoyalNum(gameState, -15f, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative, Factions.Moderate).AddPoliticalPower(-300f);
    conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.SeparationOfGovernmentBranches, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, true, true);
    conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.SeparationOfGovernmentBranches, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, true, true);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
