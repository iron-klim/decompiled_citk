using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(17)]
public class Decision17 : AbstractDecision
{
  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Computers, 6));
  }

  public override int? AssociatedModificatorId => new int?(25);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.Reserve -= this.GetMoney(gameState);
  }

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    ++gameState.activeModificators[25].level;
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
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    conditionFormatter1.AddTechCondition(gameState, ScienceTree.Computers, 6, true);
    conditionFormatter1.AddDecisionAcceptedCondition(gameState, 16 /*0x10*/, true);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, Countries.USSR, true, Country.EconomyAllianceType.COMECON);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, Countries.USSR, true, Country.EconomyAllianceType.EU);
    conditionFormatter1.AddReserveCondition(gameState, this.GetMoney(gameState), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddDecisionTransit(gameState, this.Id);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[5];
    double num = (double) -this.GetMoney(gameState);
    textFormatter1.AddReserveAction((float) num);
    textFormatter2.AddLevelModifies(gameState, 25, 2, addEffects: this.GetModificatorString(gameState));
  }

  private int GetMoney(GameState gameState)
  {
    return gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.None ? 25 : gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance)) * 5;
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddAllSciencePointsPerCent(15f);
    textFormatter.AddLiberalizationLevel(0.5f);
    textFormatter.AddCountryLiberalization(gameState, 0.5f, Countries.USSR, true);
    return textFormatter.NewFinalizeInColor();
  }
}
