using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(3)]
public class Decision3 : AbstractDecision
{
  private const int EFFECT_MODIF = 20;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Activated;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    if (!this.IsActive(gameState))
      gameState.PoliticalPower -= !DoctrineUtils.IsPlannedEconomy(gameState) ? 50f : 150f;
    else
      gameState.PoliticalPower -= !DoctrineUtils.IsPlannedEconomy(gameState) ? 150f : 50f;
    this.ActivateDecision(gameState, this.Class);
  }

  public override int? AssociatedModificatorId => new int?(16 /*0x10*/);

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (!this.IsActive(gameState))
    {
      conditionsFormatter.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true);
      conditionsFormatter.AddPoliticalPowerCondition(gameState, !DoctrineUtils.IsPlannedEconomy(gameState) ? 50 : 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
    else
      conditionsFormatter.AddPoliticalPowerCondition(gameState, !DoctrineUtils.IsPlannedEconomy(gameState) ? 150 : 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddModificatorDecisionEffect(16 /*0x10*/, !gameState.activeDecisions[this.Id].enabled, true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryHalfYeaf2"]);
    textFormatter.AddText($"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", "modif16"]}»: {20:+0.##;-0.##}", "#FF0000");
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decision3var4"], "#00e600");
    textFormatter.AddExport(1f, change_color: true);
    textFormatter.AddCompetitivenessLevel(1f, change_color: true);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]);
    if (!this.IsActive(gameState))
      textFormatter.AddPoliticalPower(!DoctrineUtils.IsPlannedEconomy(gameState) ? -50f : -150f, change_color: true);
    else
      textFormatter.AddPoliticalPower(!DoctrineUtils.IsPlannedEconomy(gameState) ? -150f : -50f, change_color: true);
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(gameState.activeDecisions[this.Id].enabled ? 0 : 1)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(gameState.activeDecisions[this.Id].enabled ? 0 : 1)}"];
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
