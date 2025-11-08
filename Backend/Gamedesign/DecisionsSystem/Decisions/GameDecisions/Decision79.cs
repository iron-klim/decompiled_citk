using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(79)]
public class Decision79 : AbstractDecision
{
  private readonly int MONEY = 50;
  private readonly int MOONCOLONY = 100;

  public override bool SupportsTransition => false;

  public override int TransitionDurationDays => 0;

  public override int SortingOrder => 39;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.SpaceProgram, 8));
  }

  public override int? AssociatedModificatorId => new int?(66);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    ++gameState.activeDecisions[79].level;
    if (gameState.activeDecisions[79].level >= 9)
    {
      gameState.activeDecisions.Remove(this.Id);
      gameState.acceptedDecisions.Add(this.Id);
    }
    else
      gameState.activeDecisions[this.Id].cooldown = new DateTime?(gameState.date.AddMonths(2));
    gameState.activeModificators[66].level += 100;
    gameState.Reserve -= this.MONEY;
    gameState.PoliticalPower += 10f;
    gameState.AmericanPopularHappiness -= 3f;
    gameState.countries[Countries.USA].RelationshipWithPlayer += 5f;
    gameState.countries[Countries.China].RelationshipWithPlayer += 5f;
    CountryUtils.ChangeZoneRelations(gameState, 3f);
    CountryUtils.MakeBoundaryForCountry(gameState);
  }

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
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
      decisionType = DecisionType.SpaceDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    conditionFormatter.AddDecisionAcceptedCondition(gameState, 36, true);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, this.Id - 1, true);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = conditionFormatter;
    GameState gameState1 = gameState;
    (ScienceTree, int)? associatedTechnology = this.AssociatedTechnology;
    int tree = (int) associatedTechnology.Value.Item1;
    associatedTechnology = this.AssociatedTechnology;
    int num = associatedTechnology.Value.Item2;
    conditionsFormatter.AddTechCondition(gameState1, (ScienceTree) tree, num, true);
    conditionFormatter.AddReserveCondition(gameState, this.MONEY, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    DecisionState decisionState;
    if (!gameState.activeDecisions.TryGetValue(this.Id, out decisionState) || !decisionState.cooldown.HasValue)
      return;
    conditionFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[5];
    textFormatter1.AddReserveAction((float) -this.MONEY);
    textFormatter1.AddDecisionTimer(gameState, 2);
    textFormatter1.AddMoonColonyMembers(this.MOONCOLONY);
    textFormatter1.AddRelationsWithAllPolitics(5f);
    textFormatter1.AddPoliticalPower(10f);
    textFormatter1.AddAmericanPopularHappiness(gameState, -3f);
    textFormatter1.AddCountryRelations(gameState, 5f, Countries.USA, change_name: true);
    textFormatter1.AddCountryRelations(gameState, 5f, Countries.China, change_name: true);
  }
}
