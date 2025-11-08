using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions;

public abstract class AbstractDecision
{
  public int Id
  {
    get
    {
      return ((DecisionAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (DecisionAttribute))).Id;
    }
  }

  public virtual bool SupportsTransition => false;

  public virtual int TransitionDurationDays => 0;

  public virtual DecisionClass Class => DecisionClass.Accepted;

  public virtual int? AssociatedModificatorId => new int?();

  public virtual (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?();
  }

  public abstract bool CheckDisplayConditions(GameState gameState);

  public abstract DecisionDrawInfo GetDecisionDrawInfo(GameState gameState);

  public virtual void DoDecision(GameState gameState)
  {
  }

  public virtual void DoDecisionAfterTransitionEnded(GameState gameState)
  {
  }

  protected void ActivateDecision(
    GameState gameState,
    DecisionClass decisionClass,
    int months = 0,
    int level = 0)
  {
    switch (decisionClass)
    {
      case DecisionClass.Accepted:
        this.HandleAcceptedDecision(gameState);
        break;
      case DecisionClass.Activated:
        this.HandleActivatedDecision(gameState, level);
        break;
      case DecisionClass.Periodic:
        this.HandlePeriodicDecision(gameState, months, level);
        break;
    }
  }

  private void HandleAcceptedDecision(GameState gameState)
  {
    gameState.activeDecisions.Remove(this.Id);
    gameState.acceptedDecisions.Add(this.Id);
  }

  private void HandleActivatedDecision(GameState gameState, int level)
  {
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState))
    {
      decisionState.enabled = !decisionState.enabled;
      decisionState.level = level;
    }
    else
      gameState.activeDecisions.Add(this.Id, new DecisionState()
      {
        level = level,
        enabled = false
      });
  }

  private void HandlePeriodicDecision(GameState gameState, int months, int level)
  {
    DateTime dateTime = gameState.date.AddMonths(months);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState))
    {
      decisionState.enabled = true;
      decisionState.cooldown = new DateTime?(dateTime);
    }
    else
      gameState.activeDecisions.Add(this.Id, new DecisionState()
      {
        level = level,
        enabled = true,
        cooldown = new DateTime?(dateTime)
      });
  }

  protected bool IsActive(GameState gameState)
  {
    DecisionState decisionState;
    return gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.enabled;
  }

  protected bool IsAccepted(GameState gameState) => gameState.acceptedDecisions.Contains(this.Id);

  protected bool IsInTransition(GameState gameState)
  {
    return gameState.decisionTransitions.ContainsKey(this.Id) && gameState.decisionTransitions[this.Id] > gameState.date;
  }

  public virtual int SortingOrder => 100;
}
