using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(123)]
public class Decision123 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    if (!gameState.acceptedDecisions.Contains(122) || !gameState.activeModificators.ContainsKey(39) || gameState.activeModificators[39].level != 1 || (double) gameState.activeModificators[39].progressToNextLevel <= 0.0)
      return false;
    return gameState.activeModificators.ContainsKey(89) || gameState.acceptedDecisions.Contains(112 /*0x70*/);
  }

  public override int? AssociatedModificatorId => new int?(39);

  public override void DoDecision(GameState gameState)
  {
    gameState.activeModificators.Remove(39);
    gameState.acceptedDecisions.Remove(122);
    gameState.Reserve -= 50;
    gameState.PoliticalPower -= 150f;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, p.Key) > Factions.Moderate)))
      keyValuePair.Value.RelationsToPlayer += 25f;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, p.Key) < Factions.Reformist && PoliticUtils.GetFactionFromPolitician(gameState, p.Key) != Factions.NeoTrotskyist)))
      keyValuePair.Value.RelationsToPlayer -= 30f;
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddActiveModifies(gameState, 39, false).AddReserveAction(-50f).AddPoliticalPower(-150f).AddThreeFactionLoyalNum(gameState, 25f, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, change_color: true).AddFourFactionLoyalNum(gameState, -30f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.Moderate);
    decisionDrawInfo.result = textFormatter.FinalizeInColor();
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
