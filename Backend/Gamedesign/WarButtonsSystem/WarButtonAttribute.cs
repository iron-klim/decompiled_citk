using System;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class WarButtonAttribute : Attribute
{
  public WarButtonsTypes Id;

  public WarButtonAttribute(WarButtonsTypes Id) => this.Id = Id;
}
