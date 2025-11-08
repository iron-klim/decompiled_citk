using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(66)]
public class Decision66 : AbstractDecision
{
  private int GetMoney(GameState gameState) => this.IsActive(gameState) ? 15 : 50;

  public override bool SupportsTransition => false;

  public override int TransitionDurationDays => 0;

  public override int SortingOrder => 67;

  public override DecisionClass Class => DecisionClass.Activated;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Nuclear, 7));
  }

  public override int? AssociatedModificatorId => new int?(34);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.Reserve -= this.GetMoney(gameState);
    if (!this.IsActive(gameState))
      gameState.activeModificators.Add(this.AssociatedModificatorId.Value, new ModificatorState()
      {
        level = 1
      });
    else
      gameState.activeModificators.Remove(this.AssociatedModificatorId.Value);
    CountryUtils.MakeBoundaryForCountry(gameState);
    this.ActivateDecision(gameState, this.Class, 6);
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
      title = EventUtils.FormatDecisionTitle(this.Id, this.Class, this.IsActive(gameState), gameState.activeModificators.ContainsKey(this.AssociatedModificatorId.Value) ? $"decision{this.Id}var1" : $"decision{this.Id}var0"),
      description = EventUtils.FormatDecisionDescription(this.Id, gameState.activeModificators.ContainsKey(this.AssociatedModificatorId.Value) ? $"decision{this.Id}var1" : $"decision{this.Id}var0"),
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
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = conditionFormatter;
    GameState gameState1 = gameState;
    (ScienceTree, int)? associatedTechnology = this.AssociatedTechnology;
    int tree = (int) associatedTechnology.Value.Item1;
    associatedTechnology = this.AssociatedTechnology;
    int num = associatedTechnology.Value.Item2;
    conditionsFormatter.AddTechCondition(gameState1, (ScienceTree) tree, num, true);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, this.Id - 1, true);
    conditionFormatter.AddReserveCondition(gameState, this.GetMoney(gameState), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (this.IsActive(gameState))
      return;
    conditionFormatter.AddPoliticLoyaltyCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[5];
    GameState gameState1 = gameState;
    int? associatedModificatorId = this.AssociatedModificatorId;
    int num1 = associatedModificatorId.Value;
    Dictionary<int, ModificatorState> activeModificators = gameState.activeModificators;
    associatedModificatorId = this.AssociatedModificatorId;
    int key = associatedModificatorId.Value;
    int num2 = activeModificators.ContainsKey(key) ? 0 : 1;
    string modificatorString = this.GetModificatorString(gameState);
    textFormatter3.AddActiveModifiesDecision(gameState1, num1, num2 != 0, addEffects: modificatorString);
    double num3 = (double) -this.GetMoney(gameState);
    textFormatter1.AddReserveAction((float) num3);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddAmericanEconomyLevel(gameState, -3f, change_color: true);
    textFormatter.AddIncomeSource(gameState, -3f);
    textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif27var0"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) -5), "#FF0000");
    string str = $"<color=#FF0000>{LanguageManager.inst["decision_desc", "decisionAttention"]}</color> {string.Format(LanguageManager.inst["modif_desc", "modif34var1"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true))}";
    return textFormatter.NewFinalizeInColor();
  }
}
