using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements;

public abstract class EndingAchievment
{
  public int Type
  {
    get
    {
      return ((AchievmentAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (AchievmentAttribute))).type;
    }
  }

  public abstract bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules);
}
