using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(90)]
public class Decision90 : AbstractDecision
{
  public override int SortingOrder => 90;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(72);

  public override void DoDecision(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(72))
    {
      gameState.activeModificators.Remove(72);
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
      gameState.activeModificators.Add(72, modificatorState);
      gameState.PoliticalPower -= 100f;
    }
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(gameState.activeModificators.ContainsKey(72) ? 0 : 1)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(gameState.activeModificators.ContainsKey(72) ? 0 : 1)}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.activeModificators.ContainsKey(72))
    {
      textFormatter.AddActiveModifies(gameState, 72, false).AddText(LanguageManager.inst["buttons_names", "buttons_infl"]).AddLightIndustryEffectiveness(-5f).AddHeavyIndustryEffectiveness(-5f).AddArmyIndustryEffectiveness(-5f);
    }
    else
    {
      conditionsFormatter.CheckDoctrine(gameState, DoctrineType.LabourFreedoms, AbstractDoctrine.DoctrineBranchType.Top, 1, true);
      conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      textFormatter.AddActiveModifies(gameState, 72, true, change_color: true).AddText(LanguageManager.inst["modif_desc", "modifInfluence"]).AddLightIndustryEffectiveness(2f, change_color: true).AddHeavyIndustryEffectiveness(2f, change_color: true).AddArmyIndustryEffectiveness(2f, change_color: true).AddSelfFulfillment(-2f).AddIncomeSource(gameState, -5f, src: IncomeSource.LightIndustry).AddIncomeSource(gameState, -5f, src: IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -5f, src: IncomeSource.MilitaryIndustrialComplex).AddPoliticalPower(-15f).AddText(LanguageManager.inst["buttons_names", "buttons_infl"]).AddPoliticalPower(-100f);
    }
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    return decisionDrawInfo;
  }
}
