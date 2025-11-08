using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem.Notifications;

public abstract class AbstractNotification
{
  public int Id
  {
    get
    {
      return ((NotificationAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (NotificationAttribute))).Id;
    }
  }

  public abstract bool IsBlocking(GameState gameState, GameRules gameRules);

  public abstract bool ShouldBeDisplayed(GameState gameState, GameRules gameRules);

  public abstract NotificationDrawInfo GetTitleDescriptionTargetScene(
    GameState gameState,
    GameRules gameRules);
}
