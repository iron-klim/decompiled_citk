using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(117)]
public class Decision117 : AbstractDecision
{
  private int number = 104;

  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => false;

  public override void DoDecision(GameState gameState)
  {
    EventManager.inst.ProccessEventImmediately(gameState, this.number, true);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddActiveEvent($"events{this.number}Title");
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = "Запустить указанное событие";
    decisionDrawInfo.description = "";
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = "";
    decisionDrawInfo.conditionsMet = true;
    decisionDrawInfo.decisionType = DecisionType.ArmyDecision;
    return decisionDrawInfo;
  }
}
