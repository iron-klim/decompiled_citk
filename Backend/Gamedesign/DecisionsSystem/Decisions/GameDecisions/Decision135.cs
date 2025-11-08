using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(135)]
public class Decision135 : AbstractDecision
{
  private const int DECISION135 = -5;
  private const float RadicalsPower = -0.5f;
  private const float Science = -5f;
  private const float LiberalizationLevel = -0.5f;
  private const int AssociatedModifierId = 88;

  public override int SortingOrder => this.Id;

  public override int? AssociatedModificatorId => new int?(88);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override DecisionClass Class => DecisionClass.Activated;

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
    textFormatter.AddModificatorDecisionEffect(88, !gameState.activeDecisions[this.Id].enabled, true).AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]).AddText($"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", "modif88"]}»: {-5:+0.##;-0.##}", "#00e600").AddLiberalizationLevel(-0.5f, change_color: true).AddRadicalsPower(-0.5f, change_color: true).AddMilitaryPointsPerCent(-5f, change_color: true).AddPhysicsPointsPerCent(-5f, change_color: true).AddCivilianPointsPerCent(-5f, change_color: true).AddCyberneticPointsPerCent(-5f, change_color: true).AddText(LanguageManager.inst["decision_desc", "decisionOnce"]).AddPoliticalPower((float) -num, change_color: true);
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
