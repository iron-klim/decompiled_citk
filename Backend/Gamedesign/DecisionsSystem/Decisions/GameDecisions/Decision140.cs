using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(140)]
public class Decision140 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    return gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact;
  }

  public override DecisionClass Class => DecisionClass.Accepted;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 300, true);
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
      decisionType = DecisionType.DiplomaticDecision,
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
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, true, Country.MilitaryAllianceType.WarsawPact);
    conditionFormatter2.HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter2.AddMilitaryAllianceCount(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE, Country.MilitaryAllianceType.WarsawPact);
    conditionFormatter1.AddCheckAllMinisterCondition(gameState);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    textFormatter1.AddActiveEvent("events300Title");
  }
}
