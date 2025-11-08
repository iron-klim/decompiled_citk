using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(6)]
public class Decision6 : AbstractDecision
{
  private const int EFFECT_MODIF = -5;
  private const int PlannedEconomyActiveCost = 150;
  private const int PlannedEconomyInactiveCost = 50;
  private const int MarketEconomyActiveCost = 50;
  private const int MarketEconomyInactiveCost = 150;

  public override DecisionClass Class => DecisionClass.Activated;

  public override int SortingOrder => this.Id;

  public override int? AssociatedModificatorId => new int?(17);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    int num1 = DoctrineUtils.IsPlannedEconomy(gameState) ? 1 : 0;
    bool flag = !gameState.activeDecisions[this.Id].enabled;
    int num2 = num1 != 0 ? (flag ? 150 : 50) : (flag ? 50 : 150);
    gameState.PoliticalPower -= (float) num2;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    int num1 = DoctrineUtils.IsPlannedEconomy(gameState) ? 1 : 0;
    int level = gameState.activeDecisions[this.Id].level;
    bool flag = level == 1;
    int num2 = num1 != 0 ? (flag ? 150 : 50) : (flag ? 50 : 150);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (!flag)
      conditionsFormatter.HasFactionsDominate(gameState, Factions.NeoTrotskyist, false).HasFactionsDominate(gameState, Factions.NeoStalinist, false).HasFactionsDominate(gameState, Factions.Conservative, false);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, num2, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    (bool, string) tuple = conditionsFormatter.Finalize();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddModificatorDecisionEffect(17, !gameState.activeDecisions[this.Id].enabled, true).AddText(LanguageManager.inst["modif_desc", "modifEveryHalfYeaf2"]).AddText($"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", "modif17"]}»: {-5:+0.##;-0.##}", "#00e600").AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]).AddHealthCare((float) gameState.activeModificators[17].level / 10f, true, true).AddIncomeSource(gameState, (float) (-gameState.activeModificators[17].level * 3)).AddText(LanguageManager.inst["decision_desc", "decisionOnce"]).AddPoliticalPower((float) -num2, change_color: true);
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      decisionType = DecisionType.FoodDecision,
      title = LanguageManager.inst["decision_names", $"decision{this.Id}var{level}"],
      description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{level}"],
      result = textFormatter.Finalize(),
      conditions = tuple.Item2,
      conditionsMet = tuple.Item1
    };
  }
}
