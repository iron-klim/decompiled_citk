using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(134)]
public class Decision134 : AbstractDecision
{
  private const int LightIndustryPerCent = -5;
  private const float HeavyIndustryPerCent = 2.5f;
  private const float ArmyIndustryPerCent = 2.5f;
  private const float LightIndustryPower = -0.5f;
  private const float HeavyIndustryPower = 0.5f;
  private const float ArmyIndustryPower = 0.5f;
  private const int AssociatedModifierId = 88;

  public override int SortingOrder => this.Id;

  public override int? AssociatedModificatorId => new int?(88);

  public override DecisionClass Class => DecisionClass.Activated;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    bool flag1 = this.IsActive(gameState);
    bool flag2 = DoctrineUtils.IsPlannedEconomy(gameState);
    gameState.PoliticalPower -= flag1 ? (flag2 ? 50f : 150f) : (flag2 ? 150f : 50f);
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    bool flag1 = this.IsActive(gameState);
    bool flag2 = DoctrineUtils.IsPlannedEconomy(gameState);
    int num = flag1 ? (flag2 ? 50 : 150) : (flag2 ? 150 : 50);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddPoliticalPowerCondition(gameState, num, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddModificatorDecisionEffect(88, !gameState.activeDecisions[this.Id].enabled, true).AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]).AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry, change_color: true).AddIncomeSource(gameState, 2.5f, true, IncomeSource.HeavyIndustry, change_color: true).AddIncomeSource(gameState, 2.5f, true, IncomeSource.MilitaryIndustrialComplex, change_color: true).AddLightIndustryEffectiveness(-0.5f, change_color: true).AddHeavyIndustryEffectiveness(0.5f, change_color: true).AddArmyIndustryEffectiveness(0.5f, change_color: true).AddText(LanguageManager.inst["decision_desc", "decisionOnce"]).AddPoliticalPower((float) -num, change_color: true);
    (bool flag3, string str) = conditionsFormatter.Finalize();
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(flag1 ? 0 : 1)}"],
      description = LanguageManager.inst["decision_desc", $"decision{this.Id}"],
      result = textFormatter.NewFinalizeInColor(),
      conditions = str,
      conditionsMet = flag3,
      decisionType = DecisionType.EconomicDecision
    };
  }
}
