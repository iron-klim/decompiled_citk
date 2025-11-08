using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(4)]
public class Decision4 : AbstractDecision
{
  private const int RequiredPoliticalPower = 50;
  private const int LEVEL_BUFFER = 8;

  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override DecisionClass Class => DecisionClass.Activated;

  public override int? AssociatedModificatorId => new int?(16 /*0x10*/);

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 50f;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] effectFormatters = EventUtils.CreateDecisionEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateDecisionCondition(gameState, first, second, third);
    this.CreateDecisionDescription(gameState, effectFormatters);
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      title = EventUtils.FormatDecisionTitle(this.Id, this.Class),
      description = EventUtils.FormatDecisionDescription(this.Id),
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters),
      decisionType = DecisionType.FoodDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    GameState gameState1 = gameState;
    conditionFormatter1.AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    int level = gameState.activeModificators[16 /*0x10*/].level;
    textFormatter1.AddPoliticalPower(-50f);
    textFormatter2.AddSomethingByLevel(Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddModifiesPointsInfluence(16 /*0x10*/, -6f).AddSubjectDipVector(gameState, gameState.playerCountry, (float) -level, change_name: true).Finalize().Replace("</color>", "").Replace("<color=#FF0000>", ""), (float) -level, -1f, "#FF0000", addOpisanie: true).AddSomethingByLevel("RadicalsPower", (float) level, 1f, "#FF0000").AddSomethingByLevel("LiberalizationLevel", (float) level, 1f, "#FF0000");
  }
}
