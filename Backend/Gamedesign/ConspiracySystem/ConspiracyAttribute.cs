using System;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem;

[AttributeUsage(AttributeTargets.Class)]
public class ConspiracyAttribute : Attribute
{
  public ConspiracyType type;

  public ConspiracyAttribute(ConspiracyType type) => this.type = type;
}
