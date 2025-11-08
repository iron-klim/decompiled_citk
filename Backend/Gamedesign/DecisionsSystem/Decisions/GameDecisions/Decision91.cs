using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(91)]
public class Decision91 : AbstractDecision
{
  public override int SortingOrder => 91;

  public override DecisionClass Class => DecisionClass.Activated;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(73);

  public override void DoDecision(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(73))
    {
      gameState.activeModificators.Remove(73);
      gameState.LightIndustryEffectiveness -= 5f;
      gameState.HeavyIndustryEffectiveness -= 5f;
      gameState.ArmyIndustryEffectiveness -= 5f;
    }
    else
    {
      ModificatorState modificatorState = new ModificatorState()
      {
        level = 1
      };
      gameState.activeModificators.Add(73, modificatorState);
      gameState.PoliticalPower -= 100f;
    }
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(gameState.activeModificators.ContainsKey(73) ? 0 : 1)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(gameState.activeModificators.ContainsKey(73) ? 0 : 1)}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.activeModificators.ContainsKey(73))
    {
      textFormatter.AddActiveModifies(gameState, 73, false).AddText(LanguageManager.inst["buttons_names", "buttons_infl"]).AddSubjectRels(gameState, Countries.USSR, -25f, change_name: true);
    }
    else
    {
      conditionsFormatter.CheckDoctrine(gameState, DoctrineType.LabourFreedoms, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
      conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      textFormatter.AddActiveModifies(gameState, 73, true, change_color: true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddUnityLevel(1f, change_color: true).AddSubjectRels(gameState, Countries.USSR, 1f, change_color: true, change_name: true).AddSpiritualContentment(2f, change_color: true).AddSelfFulfillment(5f, change_color: true).AddEducationAccess(5f, change_color: true).AddHealthCareAccess(5f, change_color: true).AddPoliticalPower(15f, change_color: true).AddLiberalizationLevel(-3f, change_color: true).AddRadicalsPower(-3f, change_color: true).AddFirstNeedsGoods(-2f).AddLuxuryGoodsLevel(-3f).AddEmploymentLevel(-3f).AddText(LanguageManager.inst["buttons_names", "buttons_infl"]).AddPoliticalPower(-100f);
    }
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    return decisionDrawInfo;
  }
}
