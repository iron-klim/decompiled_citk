using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(74)]
public class Decision74 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(20);

  public override DecisionClass Class => DecisionClass.Activated;

  public override void DoDecision(GameState gameState)
  {
    if (!gameState.activeModificators.ContainsKey(20))
    {
      gameState.activeModificators.Add(20, new ModificatorState());
      gameState.activeModificators[20].level = 2;
    }
    else if (gameState.activeModificators[20].level == 1)
      gameState.activeModificators[20].level = 3;
    else if (gameState.activeModificators[20].level == 3)
      gameState.activeModificators[20].level = 1;
    else
      gameState.activeModificators.Remove(20);
    gameState.Reserve -= 5;
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(!this.IsActive(gameState) ? 0 : 1)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(!this.IsActive(gameState) ? 0 : 1)}"];
    if (!gameState.activeModificators.ContainsKey(20))
    {
      textFormatter.AddActiveModifies(gameState, 20, true, change_color: true);
      textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"]);
      textFormatter.AddRadicalsPower((float) -(!gameState.activeModificators.ContainsKey(20) ? 3 : 3 * gameState.activeModificators[20].level), change_color: true);
      textFormatter.AddLiberalizationLevel((float) -(!gameState.activeModificators.ContainsKey(20) ? 3 : 3 * gameState.activeModificators[20].level), change_color: true);
      textFormatter.AddText(LanguageManager.inst["decision_desc", "decision73var2"]);
      textFormatter.AddPoliticalPower(3f, true, true);
      textFormatter.AddIntelligentsiaLoyalty(3f, true, true);
      textFormatter.AddMilitaryStaffLoyalty(3f, true, true);
      textFormatter.AddSpecialServicesLoyalty(3f, true, true);
      textFormatter.AddFreedomLevel(-1f);
    }
    else if (gameState.activeModificators[20].level == 1)
    {
      textFormatter.AddChangeModifies(gameState, 20, 3, change_color: true);
      textFormatter.AddText(LanguageManager.inst["decision_desc", "decision73var2"]);
      textFormatter.AddPoliticalPower(3f, true, true);
      textFormatter.AddIntelligentsiaLoyalty(3f, true, true);
      textFormatter.AddMilitaryStaffLoyalty(3f, true, true);
      textFormatter.AddSpecialServicesLoyalty(3f, true, true);
      textFormatter.AddFreedomLevel(-1f);
    }
    else if (gameState.activeModificators[20].level == 3)
    {
      textFormatter.AddChangeModifies(gameState, 20, 1, change_color: true);
      textFormatter.AddText(LanguageManager.inst["decision_desc", "decision73var3"]);
      textFormatter.AddPoliticalPower(3f, true, true);
      textFormatter.AddIntelligentsiaLoyalty(3f, true, true);
      textFormatter.AddMilitaryStaffLoyalty(3f, true, true);
      textFormatter.AddSpecialServicesLoyalty(3f, true, true);
      textFormatter.AddFreedomLevel(-1f);
    }
    else
      textFormatter.AddActiveModifies(gameState, 20, false, change_color: true);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddDecisionAcceptedCondition(gameState, 13, true);
    conditionsFormatter.AddReserveCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddText(LanguageManager.inst["decision_desc", "decisionOnce"]);
    textFormatter.AddReserveAction(-5f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    return decisionDrawInfo;
  }
}
