using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(100)]
public class Decision100 : AbstractDecision
{
  public override int SortingOrder => 100;

  public override DecisionClass Class => DecisionClass.Activated;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(82);

  public override void DoDecision(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(82))
    {
      gameState.activeModificators.Remove(82);
    }
    else
    {
      ModificatorState modificatorState = new ModificatorState()
      {
        level = 1
      };
      gameState.activeModificators.Add(82, modificatorState);
    }
    this.ActivateDecision(gameState, this.Class);
    gameState.PoliticalPower -= 100f;
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(gameState.activeModificators.ContainsKey(82) ? 1 : 0)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(gameState.activeModificators.ContainsKey(82) ? 1 : 0)}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddActiveModifies(gameState, 82, true, change_color: true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var2"]}: {(gameState.doctrines[DoctrineType.JudicialPower].branch == AbstractDoctrine.DoctrineBranchType.TopLeft ? "<sprite=0>" : "<sprite=1>")}").AddSelfFulfillment(1f, change_color: true).AddIntelligentsiaLoyalty(1f, change_color: true).AddFreedomLevel(3f, change_color: true).AddLiberalizationLevel(1f).AddOrderLevel(-1f).AddPoliticalPower(-15f).AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var3"]}: {(gameState.doctrines[DoctrineType.JudicialPower].branch != AbstractDoctrine.DoctrineBranchType.TopLeft ? "<sprite=0>" : "<sprite=1>")}").AddFreedomLevel(1f, change_color: true).AddIntelligentsiaLoyalty(3f, change_color: true).AddPoliticalPower(15f, change_color: true).AddLiberalizationLevel(-1f, change_color: true).AddRadicalsPower(1f).AddOrderLevel(-1f).AddText(LanguageManager.inst["events", "OnceEffect"]).AddPoliticalPower(-100f);
    if (!gameState.activeModificators.ContainsKey(82))
    {
      conditionsFormatter2.AddMinisterLoyaltyCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter2.HasThreeFactionDominate(gameState, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.LegislationLaw, AbstractDoctrine.DoctrineBranchType.Top, 2, true);
    }
    else
    {
      conditionsFormatter2.AddMinisterLoyaltyCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter2.HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.LegislationLaw, AbstractDoctrine.DoctrineBranchType.Top, 2, true);
    }
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
