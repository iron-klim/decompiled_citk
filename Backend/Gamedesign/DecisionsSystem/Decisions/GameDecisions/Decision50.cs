using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(50)]
public class Decision50 : AbstractDecision
{
  private readonly int MONEY = 5;
  private readonly int LEVEL = 1;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Military, 0));
  }

  public override int? AssociatedModificatorId => new int?(31 /*0x1F*/);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= this.MONEY;

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    if (!gameState.activeModificators.ContainsKey(this.AssociatedModificatorId.Value))
      gameState.activeModificators.Add(this.AssociatedModificatorId.Value, new ModificatorState()
      {
        level = 1
      });
    else
      ++gameState.activeModificators[this.AssociatedModificatorId.Value].level;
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
      decisionType = DecisionType.ArmyDecision,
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
    double num = (double) -this.MONEY;
    textFormatter1.AddReserveAction((float) num);
  }

  private float GetGeneralsEffect(GameState gameState)
  {
    return (float) ((gameState.expenses[ExpenseType.MilitaryTechnology] - this.LEVEL * 75) / 25);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int level = this.LEVEL;
    textFormatter.AddSomethingByLevel("PoliticalPower", (float) (level * 10), 10f, "#00e600");
    textFormatter.AddSomethingByLevel("ArmyQuantityLevel", (float) (level * 2), 2f, "#00e600");
    textFormatter.AddSomethingByLevel("UnityLevel", (float) level * 0.5f, 0.5f, "#00e600");
    textFormatter.AddSomethingByLevel("Combatability", (float) level, 1f, "#00e600");
    textFormatter.AddSomethingByLevel("WarheadsQuantity", (float) level, 1f, "#00e600");
    textFormatter.AddSomethingByLevel("LiberalizationLevel", (float) (-level * 2), -2f, "#00e600");
    textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif31var4"], (object) $"{this.GetGeneralsEffect(gameState):+0.##;-0.##}"), (double) this.GetGeneralsEffect(gameState) > 0.0 ? "#00e600" : "#FF0000");
    textFormatter.AddSomethingByLevel("RadicalsPower", (float) level, 1f, "#FF0000");
    textFormatter.AddSomethingByLevel("IntelligentsiaLoyalty", (float) -level, -1f, "#FF0000");
    textFormatter.AddSomethingByLevel("FreedomLevel", (float) -level, -1f, "#FF0000");
    textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif31var8"], (object) -level, (object) -1), "#FF0000");
    return textFormatter.NewFinalizeInColor();
  }
}
