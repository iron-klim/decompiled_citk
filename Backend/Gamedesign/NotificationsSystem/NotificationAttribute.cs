using System;

#nullable disable
namespace Backend.Gamedesign.NotificationsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class NotificationAttribute : Attribute
{
  public int Id;

  public NotificationAttribute(int Id) => this.Id = Id;
}
