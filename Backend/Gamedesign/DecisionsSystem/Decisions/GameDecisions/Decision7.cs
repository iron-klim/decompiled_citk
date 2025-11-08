using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(7)]
public class Decision7 : AbstractDecision
{
  private const int EFFECT_MODIF = -5;
  private const float CHICKEN_EFFECT = -0.5f;

  public override DecisionClass Class => DecisionClass.Activated;

  public override int SortingOrder => this.Id;

  public override int? AssociatedModificatorId => new int?(17);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    int num1 = DoctrineUtils.IsPlannedEconomy(gameState) ? 1 : 0;
    int num2 = this.IsActive(gameState) ? 0 : 1;
    int num3;
    if (num1 != 0)
    {
      switch (num2)
      {
        case 0:
          num3 = 50;
          goto label_8;
        case 1:
          num3 = 150;
          goto label_8;
      }
    }
    else
    {
      switch (num2)
      {
        case 0:
          num3 = 150;
          goto label_8;
        case 1:
          num3 = 50;
          goto label_8;
      }
    }
    num3 = 0;
label_8:
    int num4 = num3;
    gameState.PoliticalPower -= (float) num4;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    int num1 = DoctrineUtils.IsPlannedEconomy(gameState) ? 1 : 0;
    int num2 = this.IsActive(gameState) ? 0 : 1;
    (int, int) valueTuple;
    if (num1 != 0)
    {
      switch (num2)
      {
        case 0:
          valueTuple = (50, 50);
          goto label_8;
        case 1:
          valueTuple = (150, 75);
          goto label_8;
      }
    }
    else
    {
      switch (num2)
      {
        case 0:
          valueTuple = (150, 75);
          goto label_8;
        case 1:
          valueTuple = (50, 50);
          goto label_8;
      }
    }
    valueTuple = (0, 0);
label_8:
    (int num3, int num4) = valueTuple;
    (bool, string) tuple = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddPoliticalPowerCondition(gameState, num3, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCheckAllMinisterCondition(gameState).AddMinisterLoyaltyCondition(gameState, (float) num4, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).Finalize();
    string str = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddModificatorDecisionEffect(17, !this.IsActive(gameState), true).AddText(LanguageManager.inst["modif_desc", "modifEveryHalfYeaf2"]).AddText($"{LanguageManager.inst["modif_desc", "modifModifInfl3NEW"]} «{LanguageManager.inst["modif_names", "modif17"]}»: {-5:+0.##;-0.##}", "#00e600").AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]).AddHealthCareAccess(-0.5f, true).AddHealthCare(-0.5f, true).AddSelfFulfillment(-0.5f).AddText(LanguageManager.inst["decision_desc", "decisionOnce"]).AddPoliticalPower((float) -num3, change_color: true).Finalize();
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      decisionType = DecisionType.FoodDecision,
      title = LanguageManager.inst["decision_names", $"decision{this.Id}var{num2}"],
      description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{num2}"],
      result = str,
      conditions = tuple.Item2,
      conditionsMet = tuple.Item1
    };
  }
}
