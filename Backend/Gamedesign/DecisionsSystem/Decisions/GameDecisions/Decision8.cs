using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(8)]
public class Decision8 : AbstractDecision
{
  private const int NonPlannedEconomyCostLevel1 = 50;
  private const int PlannedEconomyCostLevel1 = 150;
  private const int NonPlannedEconomyCostLevel0 = 150;
  private const int PlannedEconomyCostLevel0 = 50;
  private const int ForgeryLevelImpact = -1;
  private const int SubjectRelationsImpact = -3;
  private const int EFFECT_MODIF = -5;

  public override DecisionClass Class => DecisionClass.Activated;

  public override int SortingOrder => 4;

  public override int? AssociatedModificatorId => new int?(16 /*0x10*/);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    bool flag = DoctrineUtils.IsPlannedEconomy(gameState);
    int num = !this.IsActive(gameState) ? (flag ? 150 : 50) : (flag ? 50 : 150);
    gameState.PoliticalPower -= (float) num;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    int currentLevel = !this.IsActive(gameState) ? 1 : 0;
    bool isPlannedEconomy = DoctrineUtils.IsPlannedEconomy(gameState);
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second) tuple = this.BuildConditions(gameState, currentLevel);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = this.BuildDescription(gameState, currentLevel, isPlannedEconomy);
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      title = LanguageManager.inst["decision_names", $"decision{this.Id}var{currentLevel}"],
      decisionType = DecisionType.FoodDecision,
      description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{currentLevel}"],
      result = textFormatter.Finalize(),
      conditions = this.GenerateConditionsString(tuple.first, tuple.second),
      conditionsMet = this.CheckConditionsMet(tuple.first, tuple.second)
    };
  }

  private (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second) BuildConditions(
    GameState gameState,
    int currentLevel)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    if (currentLevel == 1)
    {
      conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 1, true);
      conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true);
      conditionsFormatter2.CheckDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, true);
      int num = !DoctrineUtils.IsPlannedEconomy(gameState) ? 50 : 150;
      conditionsFormatter1.AddPoliticalPowerCondition(gameState, num, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
    else
    {
      int num = !DoctrineUtils.IsPlannedEconomy(gameState) ? 150 : 50;
      conditionsFormatter1.AddPoliticalPowerCondition(gameState, num, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
    return (conditionsFormatter1, conditionsFormatter2);
  }

  private Backend.Gamedesign.Utils.TextFormatter.TextFormatter BuildDescription(
    GameState gameState,
    int currentLevel,
    bool isPlannedEconomy)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddModificatorDecisionEffect(16 /*0x10*/, !gameState.activeDecisions[this.Id].enabled, true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]);
    textFormatter.AddText($"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", "modif16"]}»: {-5:+0.##;-0.##}", "#00e600");
    textFormatter.AddForgeryLevel(-1f, change_color: true);
    textFormatter.AddRadicalsPower(2f);
    textFormatter.AddSubjectRels(gameState, Countries.USSR, -3f, change_name: true);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]);
    textFormatter.AddPoliticalPower((float) -(currentLevel == 1 ? (isPlannedEconomy ? 150 : 50) : (isPlannedEconomy ? 50 : 150)));
    return textFormatter;
  }

  private bool CheckConditionsMet(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    return !firstCondition.HasConditions && !secondCondition.HasConditions || ((!firstCondition.HasConditions ? 1 : (firstCondition.Finalize().Item1 ? 1 : 0)) & (!secondCondition.HasConditions ? (true ? 1 : 0) : (secondCondition.Finalize().Item1 ? 1 : 0))) != 0;
  }

  private string GenerateConditionsString(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string empty = string.Empty;
    if (firstCondition.HasConditions)
      empty += firstCondition.Finalize().Item2;
    if (secondCondition.HasConditions)
      empty += secondCondition.Finalize().Item2;
    return empty;
  }
}
