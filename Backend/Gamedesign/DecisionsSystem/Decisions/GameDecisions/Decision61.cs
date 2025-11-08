using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(61)]
public class Decision61 : AbstractDecision
{
  private readonly int MONEY = 30;
  private readonly int LEVEL = 2;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Nuclear, 1));
  }

  public override int? AssociatedModificatorId => new int?(33);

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
      decisionType = DecisionType.EconomicDecision,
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
    GameState gameState1 = gameState;
    int num1 = this.AssociatedModificatorId.Value;
    string modificatorString = this.GetModificatorString(gameState);
    textFormatter4.AddLevelModifies(gameState1, num1, 1, addEffects: modificatorString);
    double num2 = (double) -this.MONEY;
    textFormatter1.AddReserveAction((float) num2);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddSomethingByLevel("physics_points", (float) this.LEVEL, 1f, "#00e600", "science_window");
    textFormatter.AddSomethingByLevel("civilian_points", (float) this.LEVEL, 1f, "#00e600", "science_window");
    textFormatter.AddSomethingByLevel("military_points", (float) this.LEVEL, 1f, "#00e600", "science_window");
    textFormatter.AddSomethingByLevel("cybernetic_points", (float) this.LEVEL, 1f, "#00e600", "science_window");
    if (gameState.countries[Countries.USA].activeInGame)
    {
      textFormatter.AddSomethingByLevel("AmericanPopularHappiness", (float) this.LEVEL * -0.5f, -0.5f, "#00e600");
      textFormatter.AddSomethingByLevel(Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddCountryRelations(gameState, -0.25f * (float) this.LEVEL, Countries.USA, change_name: true).Finalize(), (float) this.LEVEL, -0.25f, "#FF0000", addOpisanie: true);
    }
    if (gameState.countries[Countries.China].activeInGame)
      textFormatter.AddSomethingByLevel(Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddCountryRelations(gameState, -0.25f * (float) this.LEVEL, Countries.China, change_name: true).Finalize(), (float) this.LEVEL, -0.25f, "#FF0000", addOpisanie: true);
    textFormatter.AddSomethingByLevel(Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddCountryZoneRelations(-0.25f * (float) this.LEVEL).Finalize(), (float) this.LEVEL, -0.25f, "#FF0000", addOpisanie: true);
    textFormatter.AddSomethingByLevel("Base", (float) (-this.LEVEL * 2), -2f, "#FF0000", "income_source_names");
    return textFormatter.NewFinalizeInColor();
  }
}
