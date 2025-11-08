using System;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class DecisionAttribute : Attribute
{
  public int Id;

  public DecisionAttribute(int Id) => this.Id = Id;
}
