using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.PseudoModifsSystem.Modificators;

public abstract class AbstractPseudoModificator
{
  public int Id
  {
    get
    {
      return ((PseudoModificatorAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (PseudoModificatorAttribute))).Id;
    }
  }

  protected bool IsActive(GameState gameState)
  {
    return gameState.activePseudoModificators.ContainsKey(this.Id) && gameState.activePseudoModificators[this.Id] > gameState.date;
  }

  public abstract PseudoModifDrawInfo GetDrawInfo(GameRules gameRules);

  public abstract void Tick(GameState gameState, GameRules gameRules);

  public virtual void OnActivated(GameState gameState, GameRules gameRules)
  {
  }

  public virtual void OnDeactivated(GameState gameState, GameRules gameRules)
  {
  }
}
