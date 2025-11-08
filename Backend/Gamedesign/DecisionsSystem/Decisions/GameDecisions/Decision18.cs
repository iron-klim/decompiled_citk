using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(18)]
public class Decision18 : AbstractDecision
{
  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Computers, 7));
  }

  public override int? AssociatedModificatorId => new int?(2);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= 50;

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    ++gameState.activeModificators[2].level;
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
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters, days: this.TransitionDurationDays, transit: this.SupportsTransition, Id: this.Id),
      decisionType = DecisionType.ComputerDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    conditionFormatter.AddTechCondition(gameState, ScienceTree.Computers, 7, true);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, 15, true);
    conditionFormatter.AddDecisionTransit(gameState, this.Id);
    conditionFormatter.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatters[5];
    textFormatter2.AddModifiesPointsInfluence(16 /*0x10*/, -1f);
    GameState gameState1 = gameState;
    string modificatorString = this.GetModificatorString(gameState);
    textFormatter4.AddLevelModifies(gameState1, 2, 1, addEffects: modificatorString);
    textFormatter1.AddReserveAction(-50f);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float level = 0.7f;
    float num = (!gameState.acceptedDecisions.Contains(this.Id) ? (float) (gameState.activeModificators[2].level + 1) : (float) (gameState.activeModificators[2].level - 1)) * level;
    textFormatter.AddSomethingByLevel("ForgeryLevel", -num, -level, "#00e600");
    textFormatter.AddSomethingByLevel("LightIndustryEffectiveness", num, level, "#00e600");
    textFormatter.AddSomethingByLevel("ArmyIndustryEffectiveness", num, level, "#00e600");
    textFormatter.AddSomethingByLevel("HeavyIndustryEffectiveness", num, level, "#00e600");
    textFormatter.AddSomethingByLevel("Ecology", -num, -level, "#FF0000");
    textFormatter.AddSomethingByLevel("EmploymentLevel", -num, -level, "#FF0000");
    EventCompletionState eventCompletionState;
    if (gameState.eventsDone.TryGetValue(246, out eventCompletionState) && eventCompletionState.choice == 2)
      textFormatter.AddPoliticalPower(-15f);
    return textFormatter.NewFinalizeInColor();
  }
}
