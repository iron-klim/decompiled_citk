using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(94)]
public class Decision94 : AbstractDecision
{
  public override int SortingOrder => 94;

  public override int? AssociatedModificatorId => new int?(77);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    ModificatorState modificatorState = new ModificatorState()
    {
      level = 1
    };
    gameState.activeModificators.Add(76, modificatorState);
    gameState.PoliticalPower -= 100f;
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
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter.GetDoctrineType(gameState, DoctrineType.FreedomInArt, AbstractDoctrine.DoctrineBranchType.TopRight, 1, true);
    textFormatter.AddActiveModifies(gameState, 76, true, change_color: true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddSelfFulfillment(1f, change_color: true).AddOrderLevel(3f, change_color: true).AddPoliticalPower(15f, change_color: true).AddLiberalizationLevel(-2f, change_color: true).AddRadicalsPower(-2f, change_color: true).AddEducation(-2f).AddCountryZoneRelations(-2f).AddSpiritualContentment(-5f).AddText(LanguageManager.inst["events", "OnceEffect"]).AddPoliticalPower(-100f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
