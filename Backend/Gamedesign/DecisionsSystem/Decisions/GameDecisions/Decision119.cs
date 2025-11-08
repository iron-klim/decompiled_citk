using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(119)]
public class Decision119 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Event;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, 109, true);
    gameState.PoliticalPower -= 250f;
    gameState.eventsDone.Remove(109);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.date.Year < 1987 && !gameState.eventsDone.ContainsKey(109))
      conditionsFormatter.AddCheckDateCondition(gameState, 1, 1987, true);
    if (gameState.eventsDone.ContainsKey(109))
      conditionsFormatter.AddCheckDateCondition(gameState, 1, gameState.eventsDone[109].expirationDate.Year - 2, true);
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    string name = string.Format(LanguageManager.inst["events", "events109Title"], (object) HighCouncilUtils.IntToRoman(1), (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1);
    textFormatter.AddActiveEvent(name, true).AddPoliticalPower(-250f);
    decisionDrawInfo.result = $"{LanguageManager.inst["decision_desc", "decisionOnce"]}\n{textFormatter.FinalizeInColor()}";
    decisionDrawInfo.decisionType = DecisionType.PartyDecision;
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    return decisionDrawInfo;
  }
}
