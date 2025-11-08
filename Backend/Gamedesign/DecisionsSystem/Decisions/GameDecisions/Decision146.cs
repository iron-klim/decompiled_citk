using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(146)]
public class Decision146 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(61))
      --gameState.activeModificators[61].level;
    if (gameState.activeModificators.ContainsKey(57))
    {
      --gameState.activeModificators[57].level;
      gameState.activeModificators[57].progressToNextLevel -= 100f;
      gameState.activeModificators[57].lastProgressToNextLevel -= 100f;
    }
    if (!gameState.activeModificators.ContainsKey(12))
    {
      ModificatorState modificatorState = new ModificatorState()
      {
        level = 1
      };
      gameState.activeModificators.Add(12, modificatorState);
    }
    gameState.RadicalsPower -= 20f;
    gameState.IntelligentsiaLoyalty += 20f;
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
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters),
      decisionType = DecisionType.PoliticalDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    conditionFormatters[0].GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, 2, true).AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    textFormatters[0].AddLevelModifies(gameState, 61, -1).AddLevelModifies(gameState, 57, -1).AddActiveModifies(gameState, 12, true).AddRadicalsPower(-20f).AddIntelligentsiaLoyalty(20f);
  }
}
