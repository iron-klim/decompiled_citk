using System;

#nullable disable
namespace Backend.Gamedesign.EventSystem;

[AttributeUsage(AttributeTargets.Class)]
public class EventAttribute : Attribute
{
  public int Id;

  public EventAttribute(int Id) => this.Id = Id;
}
