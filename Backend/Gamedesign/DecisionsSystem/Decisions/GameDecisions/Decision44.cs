using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(44)]
public class Decision44 : AbstractDecision
{
  private const int EFFECT_MODIF = -5;
  private readonly int MONEY = 25;
  private readonly int MODIF = 29;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Agriculture, 4));
  }

  public override int? AssociatedModificatorId => new int?(29);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= this.MONEY;

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    if (!gameState.activeModificators.ContainsKey(this.MODIF))
      gameState.activeModificators.Add(this.MODIF, new ModificatorState()
      {
        level = 3
      });
    else
      gameState.activeModificators[this.MODIF].level += 3;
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
      decisionType = DecisionType.FoodDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    conditionFormatter.AddDecisionTransit(gameState, this.Id);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, this.Id - 1, true);
    GameState gameState1 = gameState;
    (ScienceTree, int)? associatedTechnology = this.AssociatedTechnology;
    int tree = (int) associatedTechnology.Value.Item1;
    associatedTechnology = this.AssociatedTechnology;
    int num = associatedTechnology.Value.Item2;
    conditionFormatter.AddTechCondition(gameState1, (ScienceTree) tree, num, true);
    conditionFormatter.AddReserveCondition(gameState, this.MONEY, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatters[5];
    if (gameState.activeModificators.ContainsKey(this.MODIF))
      textFormatter4.AddLevelModifies(gameState, this.AssociatedModificatorId.Value, 3, addEffects: this.GetModificatorString(gameState));
    else
      textFormatter4.AddActiveModifiesDecision(gameState, this.AssociatedModificatorId.Value, true, addEffects: this.GetModificatorString(gameState));
    textFormatter2.AddModifiesPointsInfluence(88, 2f);
    double num = (double) -this.MONEY;
    textFormatter1.AddReserveAction((float) num);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num = gameState.activeModificators.ContainsKey(this.MODIF) ? gameState.activeModificators[this.MODIF].level + 3 : 1;
    textFormatter.AddModifiesPointsInfluence(16 /*0x10*/, (float) (num * -5));
    textFormatter.AddModifiesPointsInfluence(88, (float) -num);
    textFormatter.AddSomethingByLevel("AgroEffectiveness", (float) (3 * num), 3f, "#00e600");
    textFormatter.AddSomethingByLevel("FirstNeedsGoods", (float) (2 * num), 2f, "#00e600");
    textFormatter.AddSomethingByLevel("LuxuryGoodsLevel", (float) num, 1f, "#00e600");
    textFormatter.AddSomethingByLevel("Ecology", -0.5f * (float) num, -0.5f, "#FF0000");
    textFormatter.AddSomethingByLevel("Base", (float) (-2 * num), -2f, "#FF0000", "income_source_names");
    return textFormatter.NewFinalizeInColor();
  }
}
