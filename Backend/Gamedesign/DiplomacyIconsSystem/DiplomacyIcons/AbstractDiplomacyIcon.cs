using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons;

public abstract class AbstractDiplomacyIcon
{
  public int Id
  {
    get
    {
      return ((DiplomacyIconAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (DiplomacyIconAttribute))).Id;
    }
  }

  public virtual int GetExpenses(GameState gameState, Countries country) => 0;

  public abstract bool CheckDisplayConditions(GameState gameState, Countries country);

  public abstract DiplomacyIconDrawInfo GetIconDrawInfo(GameState gameState, Countries country);

  public abstract void Tick(GameState gameState, Countries country);
}
