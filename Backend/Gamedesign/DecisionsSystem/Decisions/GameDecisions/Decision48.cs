using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(48 /*0x30*/)]
public class Decision48 : AbstractDecision
{
  private const int EFFECT_MODIF = -5;
  private readonly int MONEY = 25;
  private readonly int LEVEL = 1;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Agriculture, 8));
  }

  public override int? AssociatedModificatorId => new int?(30);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= this.MONEY;

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    if (!gameState.activeModificators.ContainsKey(this.AssociatedModificatorId.Value))
      gameState.activeModificators.Add(this.AssociatedModificatorId.Value, new ModificatorState()
      {
        level = this.LEVEL
      });
    else
      gameState.activeModificators[this.AssociatedModificatorId.Value].level += this.LEVEL;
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
    conditionFormatter.AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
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
    if (gameState.activeModificators.ContainsKey(this.AssociatedModificatorId.Value))
      textFormatter4.AddLevelModifies(gameState, this.AssociatedModificatorId.Value, this.LEVEL, addEffects: this.GetModificatorString(gameState));
    else
      textFormatter4.AddActiveModifiesDecision(gameState, this.AssociatedModificatorId.Value, true, addEffects: this.GetModificatorString(gameState));
    textFormatter2.AddModifiesPointsInfluence(88, -3f);
    double num = (double) -this.MONEY;
    textFormatter1.AddReserveAction((float) num);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num = gameState.activeModificators.ContainsKey(this.AssociatedModificatorId.Value) ? gameState.activeModificators[this.AssociatedModificatorId.Value].level + 1 : 1;
    textFormatter.AddModifiesPointsInfluence(17, (float) (num * -5));
    textFormatter.AddSomethingByLevel("FirstNeedsGoods", (float) (num * 2), 2f, "#00e600");
    textFormatter.AddSomethingByLevel("LuxuryGoodsLevel", (float) num, 1f, "#00e600");
    textFormatter.AddSomethingByLevel("AgroEffectiveness", (float) (-num * 3), -3f, "#FF0000");
    return textFormatter.NewFinalizeInColor();
  }
}
