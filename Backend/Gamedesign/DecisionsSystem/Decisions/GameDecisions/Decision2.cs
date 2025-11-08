using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(2)]
public class Decision2 : AbstractDecision
{
  private const int EFFECT_MODIF = -5;
  private const float POWER = 0.5f;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Activated;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(16 /*0x10*/);

  public override void DoDecision(GameState gameState)
  {
    if (!this.IsActive(gameState))
      gameState.PoliticalPower -= !DoctrineUtils.IsPlannedEconomy(gameState) ? 50f : 150f;
    else
      gameState.PoliticalPower -= !DoctrineUtils.IsPlannedEconomy(gameState) ? 150f : 50f;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (!this.IsActive(gameState))
      conditionsFormatter.AddPoliticalPowerCondition(gameState, !DoctrineUtils.IsPlannedEconomy(gameState) ? 50 : 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    else
      conditionsFormatter.AddPoliticalPowerCondition(gameState, !DoctrineUtils.IsPlannedEconomy(gameState) ? 150 : 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddModificatorDecisionEffect(16 /*0x10*/, !gameState.activeDecisions[this.Id].enabled, true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryHalfYeaf2"]);
    textFormatter.AddText($"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", "modif16"]}»: {-5:+0.##;-0.##}", "#00e600");
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]);
    textFormatter.AddFactionPoliticalPower(gameState, Factions.Reformist, 0.5f, change_color: true).AddFactionPoliticalPower(gameState, Factions.LiberalDemocracy, 0.5f, change_color: true);
    textFormatter.AddIncomeSource(gameState, -3f);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]);
    if (!this.IsActive(gameState))
      textFormatter.AddPoliticalPower(!DoctrineUtils.IsPlannedEconomy(gameState) ? -50f : -150f, change_color: true);
    else
      textFormatter.AddPoliticalPower(!DoctrineUtils.IsPlannedEconomy(gameState) ? -150f : -50f, change_color: true);
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(gameState.activeDecisions[this.Id].enabled ? 0 : 1)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(gameState.activeDecisions[this.Id].enabled ? 0 : 1)}"];
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.decisionType = DecisionType.FoodDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
