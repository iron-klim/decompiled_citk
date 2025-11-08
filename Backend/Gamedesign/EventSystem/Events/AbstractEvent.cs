using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils.UnitsOfWork;
using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events;

public abstract class AbstractEvent
{
  public virtual bool CanBeAddedOnlyManually => false;

  public int Id
  {
    get
    {
      return ((EventAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (EventAttribute))).Id;
    }
  }

  public abstract Backend.Gamedesign.EventSystem.DataStructures.EventInfo EventInfo { get; }

  public abstract bool CheckConditions(GameState gameState);

  public abstract UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo);

  public abstract string FinishEvent(GameState gameState, int choice);

  protected bool IfThisEventWasEverDone(GameState gameState)
  {
    return gameState.eventsDone.ContainsKey(this.Id);
  }

  protected void MarkEventAsDone(GameState gameState, int choice, int variantOfChoice = 0)
  {
    gameState.eventsDone.Add(this.Id, new EventCompletionState(choice, variantOfChoice, DateTime.MaxValue, gameState.date));
  }

  protected void MarkEventAsDone(
    GameState gameState,
    int choice,
    DateTime expirationDate,
    int variantOfChoice = 0)
  {
    gameState.eventsDone.Add(this.Id, new EventCompletionState(choice, variantOfChoice, expirationDate, gameState.date));
  }
}
